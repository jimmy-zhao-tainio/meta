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
