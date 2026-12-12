function Get-MetaReleaseCliProjects {
    'Meta\Cli\Meta.Cli.csproj'
    'MetaCli\Cli\MetaCli.Cli.csproj'
    'MetaMesh\Cli\MetaMesh.Cli.csproj'
    'MetaWeave\Cli\MetaWeave.Cli.csproj'
    'MetaDocs\Cli\MetaDocs.Cli.csproj'
}

function Copy-MetaReleaseWorkspaces {
    param([string] $MetaRoot, [string] $DestinationDirectory)

    foreach ($model in @('MetaCli', 'MetaDocs', 'MetaMesh', 'MetaWeave')) {
        Copy-ReleaseFiles -SourceDirectory (Join-Path $MetaRoot "$model\Workspace") -DestinationDirectory (Join-Path $DestinationDirectory $model)
    }
}

function Remove-DirectoryUnderRoot {
    param([string] $Path, [string] $Root)

    $fullPath = [IO.Path]::GetFullPath($Path)
    $rootPrefix = [IO.Path]::GetFullPath($Root).TrimEnd('\', '/') + [IO.Path]::DirectorySeparatorChar
    if (!$fullPath.StartsWith($rootPrefix, [StringComparison]::OrdinalIgnoreCase)) {
        throw "Refusing to remove '$fullPath' outside '$Root'."
    }
    if (Test-Path -LiteralPath $fullPath) {
        Remove-Item -LiteralPath $fullPath -Recurse -Force
    }
}

function Get-ReleaseBuildOutput {
    param([string] $ProjectPath)

    $project = [xml](Get-Content -LiteralPath $ProjectPath -Raw)
    $name = $project.SelectSingleNode('/Project/PropertyGroup/AssemblyName').InnerText
    $framework = $project.SelectSingleNode('/Project/PropertyGroup/TargetFramework').InnerText
    $output = Join-Path (Split-Path -Parent $ProjectPath) "bin\Release\$framework"
    foreach ($extension in @('.exe', '.dll', '.deps.json', '.runtimeconfig.json')) {
        $file = Join-Path $output "$name$extension"
        if (!(Test-Path -LiteralPath $file -PathType Leaf)) {
            throw "Missing Release build file '$file'. Run scripts/build-offline.ps1 before packaging."
        }
    }
    $output
}

function Copy-ReleaseFiles {
    param([string] $SourceDirectory, [string] $DestinationDirectory, [switch] $BuildOutput)

    $sourceRoot = (Resolve-Path -LiteralPath $SourceDirectory).ProviderPath.TrimEnd('\', '/')
    $entries = Get-ChildItem -LiteralPath $sourceRoot
    if ($BuildOutput) {
        # Older publish commands can leave a RID-specific output beside the regular build files.
        $entries = $entries | Where-Object Name -NotIn @('win-x64', 'publish')
    }
    $files = foreach ($entry in $entries) {
        if ($entry.PSIsContainer) {
            Get-ChildItem -LiteralPath $entry.FullName -Recurse -File
        } else {
            $entry
        }
    }
    foreach ($file in $files | Where-Object Extension -NE '.pdb') {
        $relativePath = $file.FullName.Substring($sourceRoot.Length + 1)
        $target = Join-Path $DestinationDirectory $relativePath
        if (Test-Path -LiteralPath $target -PathType Leaf) {
            if ((Get-FileHash -LiteralPath $file.FullName).Hash -ne (Get-FileHash -LiteralPath $target).Hash) {
                throw "Release payload conflict: '$relativePath' from '$sourceRoot' differs from the file already staged."
            }
            continue
        }

        [void][IO.Directory]::CreateDirectory((Split-Path -Parent $target))
        [IO.File]::Copy($file.FullName, $target)
    }
}

function New-ReleaseZip {
    param([string] $SourceDirectory, [string] $DestinationPath)

    Add-Type -AssemblyName System.IO.Compression
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $partial = "$DestinationPath.partial"
    try {
        [IO.File]::Delete($partial)
        [IO.Compression.ZipFile]::CreateFromDirectory(
            $SourceDirectory, $partial, [IO.Compression.CompressionLevel]::Fastest, $false)
        Move-Item -LiteralPath $partial -Destination $DestinationPath -Force
    } finally {
        [IO.File]::Delete($partial)
    }
}

function New-ReleaseRestoreArguments {
    param([string] $Directory, [string[]] $PackageDirectory)

    $sources = @($PackageDirectory | ForEach-Object {
        if (!(Test-Path -LiteralPath $_ -PathType Container)) { throw "Missing local NuGet feed '$_'." }
        (Resolve-Path -LiteralPath $_).ProviderPath
    })
    if (!$sources -and ${env:ProgramFiles(x86)}) {
        $vs = Join-Path ${env:ProgramFiles(x86)} 'Microsoft SDKs\NuGetPackages'
        if (Test-Path -LiteralPath $vs -PathType Container) { $sources += $vs }
    }
    if (!$sources) { $sources = @($Directory) }

    $config = [xml]'<configuration><packageSources><clear /></packageSources><fallbackPackageFolders><clear /></fallbackPackageFolders></configuration>'
    for ($index = 0; $index -lt $sources.Count; $index++) {
        $source = $config.CreateElement('add')
        $source.SetAttribute('key', "offline-$index")
        $source.SetAttribute('value', $sources[$index])
        [void]$config.configuration.packageSources.AppendChild($source)
    }
    $path = Join-Path $Directory 'NuGet.Config'
    $config.Save($path)
    Write-Host "Restoring from the NuGet cache and local folders: $($sources -join ', ')"
    '--artifacts-path', (Join-Path $Directory 'build'),
    "-p:RestoreConfigFile=$path", '-p:RestoreNoHttpCache=true', '-p:NuGetAudit=false',
        '-p:MetaUseSdkRoslyn=true', '-p:ProduceReferenceAssembly=false', '-m:1', '-nr:false'
}

function Get-ReleaseProduct {
    param([string] $Name, [string] $Root)

    $commit = & git -C $Root rev-parse --verify HEAD
    if ($LASTEXITCODE) { throw "Could not read the $Name source commit." }
    $properties = [xml](Get-Content -LiteralPath (Join-Path $Root 'Directory.Build.props') -Raw)
    [pscustomobject]@{
        Name = $Name
        Commit = $commit
        Version = $properties.SelectSingleNode('/Project/PropertyGroup/MetaSuiteVersion').InnerText
        Foundation = $properties.SelectSingleNode('/Project/PropertyGroup/MetaFoundationPackageVersion').InnerText
    }
}

function Write-ReleaseManifest {
    param([string] $Path, [string] $Flavor, [object[]] $Products)

    $manifest = [xml]'<MetaRelease runtime="win-x64" />'
    $manifest.DocumentElement.SetAttribute('flavor', $Flavor)
    foreach ($product in $Products) {
        $entry = $manifest.CreateElement('Product')
        $entry.SetAttribute('name', $product.Name)
        $entry.SetAttribute('version', $product.Version)
        $entry.SetAttribute('commit', $product.Commit)
        $entry.SetAttribute('foundationVersion', $product.Foundation)
        [void]$manifest.DocumentElement.AppendChild($entry)
    }
    $manifest.Save($Path)
}
