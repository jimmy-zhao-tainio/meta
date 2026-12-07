param(
    [switch] $ReadyToRun,
    [switch] $SelfContained,
    [switch] $SingleFile,
    [string[]] $PackageDirectory = @()
)

$ErrorActionPreference = 'Stop'
$repoRoot = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\..')).ProviderPath
. (Join-Path $PSScriptRoot 'ReleasePackaging.ps1')

$publishRoot = Join-Path $PSScriptRoot 'bin\publish'
$packageFlavor = if ($SelfContained) {
    if ($SingleFile) { 'self-contained-singlefile' } else { 'self-contained-shared' }
} else {
    if ($SingleFile) { 'framework-dependent-singlefile' } else { 'framework-dependent-shared' }
}
$outDir = Join-Path $publishRoot "win-x64-$packageFlavor"
$payloadDir = Join-Path $outDir 'payload\meta\bin'
$packageDate = Get-Date -Format 'yyyy-MM-dd'
$zipPath = Join-Path $publishRoot "meta-offline-win-x64-$packageDate-$packageFlavor.zip"
$installerProject = Join-Path $PSScriptRoot 'Meta.Installer.csproj'
$cliProjects = @(
    'Meta\Cli\Meta.Cli.csproj'
    'MetaCli\Cli\MetaCli.Cli.csproj'
    'MetaMesh\Cli\MetaMesh.Cli.csproj'
    'MetaWeave\Cli\MetaWeave.Cli.csproj'
    'MetaDocs\Cli\MetaDocs.Cli.csproj'
)
$meta = Get-ReleaseProduct 'meta' $repoRoot

if ($ReadyToRun -or $SelfContained -or $SingleFile) {
    $restoreRoot = [IO.Path]::GetTempPath()
    $restoreDirectory = Join-Path $restoreRoot ('metapkg-' + [guid]::NewGuid().ToString('N').Substring(0,12))
    [void][IO.Directory]::CreateDirectory($restoreDirectory)
    $previousWorkloadCheck = $env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE
    $previousRevocationMode = $env:NUGET_CERT_REVOCATION_MODE
    try {
        $env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE = 'true'
        $env:NUGET_CERT_REVOCATION_MODE = 'offline'
        $publishArgs = @(New-ReleaseRestoreArguments $restoreDirectory $PackageDirectory)
        $publishArgs += @(
            '-c', 'Release', '-r', 'win-x64', '--self-contained', $SelfContained.ToString().ToLowerInvariant(),
            '-p:UseAppHost=true', "-p:PublishReadyToRun=$($ReadyToRun.ToString().ToLowerInvariant())",
            "-p:IncludeNativeLibrariesForSelfExtract=$(($SingleFile -or $SelfContained).ToString().ToLowerInvariant())",
            '-p:UpdateInstallMetaPublishDir=false', '-p:UpdateMetaPublishDir=false',
            '-p:UpdateMetaDocsPublishDir=false', '-p:UpdateMetaWeavePublishDir=false'
        )

        Remove-DirectoryUnderRoot -Path $outDir -Root $publishRoot
        New-Item -ItemType Directory -Path $payloadDir -Force | Out-Null
        dotnet publish $installerProject -p:PublishSingleFile=true -o $outDir @publishArgs
        if ($LASTEXITCODE) { exit $LASTEXITCODE }
        foreach ($project in $cliProjects) {
            dotnet publish (Join-Path $repoRoot $project) "-p:PublishSingleFile=$($SingleFile.ToString().ToLowerInvariant())" -o $payloadDir @publishArgs
            if ($LASTEXITCODE) { exit $LASTEXITCODE }
        }
        Get-ChildItem -LiteralPath $outDir -Recurse -Filter '*.pdb' -File | Remove-Item -Force
    } finally {
        $env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE = $previousWorkloadCheck
        $env:NUGET_CERT_REVOCATION_MODE = $previousRevocationMode
        Remove-DirectoryUnderRoot -Path $restoreDirectory -Root $restoreRoot
    }
} else {
    $installerOutput = Get-ReleaseBuildOutput $installerProject
    $cliOutputs = foreach ($project in $cliProjects) {
        Get-ReleaseBuildOutput (Join-Path $repoRoot $project)
    }
    Remove-DirectoryUnderRoot -Path $outDir -Root $publishRoot
    Copy-ReleaseFiles -SourceDirectory $installerOutput -DestinationDirectory $outDir -BuildOutput
    foreach ($output in $cliOutputs) {
        Copy-ReleaseFiles -SourceDirectory $output -DestinationDirectory $payloadDir -BuildOutput
    }
}

foreach ($model in @('MetaCli', 'MetaDocs', 'MetaMesh', 'MetaWeave')) {
    Copy-ReleaseFiles -SourceDirectory (Join-Path $repoRoot "$model\Workspace") -DestinationDirectory (Join-Path $payloadDir $model)
}
Write-ReleaseManifest -Path (Join-Path $payloadDir 'meta.release.xml') -Flavor $packageFlavor -Products @($meta)

New-ReleaseZip -SourceDirectory $outDir -DestinationPath $zipPath
Write-Host "Zipped release: $zipPath"
if (!$SelfContained) {
    Write-Host 'Requires .NET 8 x64 Runtime on the target machine.'
}
