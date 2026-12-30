[CmdletBinding()]
param(
    [string] $GameDirectory,
    [string] $DotNet,
    [ValidateSet('net6.0', 'net8.0', 'net10.0')]
    [string] $TargetFramework,
    [Alias('ForDistribution')][switch] $ForNexus,
    [switch] $UpdateInstalledCopy
)

$ErrorActionPreference = 'Stop'
if ($UpdateInstalledCopy -and $ForNexus) { throw 'Use the local update and Nexus packaging separately.' }
if ($UpdateInstalledCopy) { Write-Host '[1/4] Locating the game and checking Mods...' }
. (Join-Path $PSScriptRoot 'scripts/LocalGame.ps1')
$game = Find-WickedGame $GameDirectory
$identity = @(Get-Content -LiteralPath (Join-Path $game 'NoRestForTheWicked_Data/app.info'))
if ($identity.Count -lt 2 -or $identity[0].Trim() -cne 'Moon Studios' -or $identity[1].Trim() -cne 'NoRestForTheWicked') {
    throw 'Unexpected game identity in Unity app.info.'
}

function Assert-WickedUpdateTarget {
    if (Get-Process -Name 'NoRestForTheWicked' -ErrorAction SilentlyContinue) {
        throw 'Close the game before updating Wicked Tools.'
    }
    $folder = Get-Item -LiteralPath $mods
    if (-not $folder.PSIsContainer -or ($folder.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
        throw "Expected a regular Mods directory at $mods"
    }
    foreach ($file in Get-ChildItem -LiteralPath $mods -Filter '*.dll' -File -Force) {
        $isTarget = $file.Name -eq 'WickedTools.dll'
        if ($isTarget -and ($file.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
            throw "Refusing to replace a link: $($file.FullName)"
        }
        try { $name = [Reflection.AssemblyName]::GetAssemblyName($file.FullName).Name }
        catch {
            if ($isTarget) { throw "Cannot verify existing DLL: $($file.FullName)" }
            continue
        }
        if ($isTarget -and $name -ne 'WickedTools') { throw "Unexpected assembly at $target" }
        if (-not $isTarget -and $name -eq 'WickedTools') {
            throw "Another WickedTools assembly exists. Move it outside Mods first: $($file.FullName)"
        }
    }
}
if ($UpdateInstalledCopy) {
    $mods = Join-Path $game 'Mods'
    $target = Join-Path $mods 'WickedTools.dll'
    Write-Host "Update target: $target"
    Assert-WickedUpdateTarget
}

$loaderRoot = Join-Path $game 'MelonLoader'
$runtimes = @(Get-WickedLoader $loaderRoot | Where-Object {
    -not $TargetFramework -or $_.TargetFramework -eq $TargetFramework
})
if ($runtimes.Count -ne 1) { throw 'Expected one MelonLoader runtime. Check Inspect-Game.ps1 and -TargetFramework.' }
$framework = $runtimes[0].TargetFramework
$loader = $runtimes[0].Directory
if ($UpdateInstalledCopy) { Write-Host "[2/4] Building Release for $framework..." }
if (-not $DotNet) {
    $localSdk = Join-Path $PSScriptRoot '.wicked-local/dotnet6/dotnet.exe'
    $DotNet = if ($framework -eq 'net6.0' -and (Test-Path -LiteralPath $localSdk)) { $localSdk } else { 'dotnet' }
}
if (-not (Get-Command $DotNet -ErrorAction SilentlyContinue) -or -not (& $DotNet --list-sdks)) {
    throw 'A .NET SDK is required. Supply -DotNet with the path to dotnet.exe.'
}

$projectDir = Join-Path $PSScriptRoot 'src/WickedTools'
$project = Join-Path $projectDir 'WickedTools.csproj'
$previousCliHome = $env:DOTNET_CLI_HOME
try {
    if (-not $previousCliHome) { $env:DOTNET_CLI_HOME = Join-Path $PSScriptRoot '.wicked-local/cli' }
    $buildOptions = @('--no-incremental', '-p:HeroLab=false', '-p:EditorLab=false')
    if ($ForNexus -or $UpdateInstalledCopy) {
        # Keep the installed and distributed DLL identical, without a local PDB path.
        $buildOptions += @('-p:DebugType=None', '-p:DebugSymbols=false')
    }
    & $DotNet build $project -c Release @buildOptions -p:UseSharedCompilation=false "-p:GameDir=$game" "-p:LoaderDir=$loader" "-p:WickedTargetFramework=$framework"
} finally {
    $env:DOTNET_CLI_HOME = $previousCliHome
}
if ($LASTEXITCODE -ne 0) { throw "Compilation failed with exit code $LASTEXITCODE." }
$output = Join-Path $projectDir "bin/Release/$framework/WickedTools.dll"
if (-not (Test-Path -LiteralPath $output -PathType Leaf)) { throw 'Missing WickedTools.dll after build.' }
$dllHash = (Get-FileHash -LiteralPath $output -Algorithm SHA256).Hash
if ($UpdateInstalledCopy) { Write-Host '[3/4] Checking DLL version, features and logo...' }
& (Join-Path $PSScriptRoot 'scripts/Test-ReleaseDll.ps1') -Path $output
Write-Output "Release DLL: $output"
Write-Output "SHA256 Hash: '$dllHash'"
if ($UpdateInstalledCopy) {
    Write-Host '[4/4] Updating the installed DLL and checking its hash...'
    Assert-WickedUpdateTarget
    $temp = Join-Path $mods ("WickedTools-" + [guid]::NewGuid().ToString('N') + '.tmp')
    [IO.File]::Copy($output, $temp, $false)
    try {
        if ((Get-FileHash -LiteralPath $temp -Algorithm SHA256).Hash -ne $dllHash) {
            throw 'Staged DLL differs from the verified build.'
        }
        Assert-WickedUpdateTarget
        if (Test-Path -LiteralPath $target -PathType Leaf) {
            $backup = Join-Path $mods ('WickedTools-' + (Get-Date -Format 'yyyyMMdd-HHmmss-fff') + '.bak')
            if (Test-Path -LiteralPath $backup) { throw "Backup already exists: $backup" }
            [IO.File]::Replace($temp, $target, $backup)
            Write-Host "Previous DLL: $backup"
        } else {
            [IO.File]::Move($temp, $target)
        }
    } finally {
        if (Test-Path -LiteralPath $temp -PathType Leaf) { Remove-Item -LiteralPath $temp }
    }
    if ((Get-FileHash -LiteralPath $target -Algorithm SHA256).Hash -ne $dllHash) {
        throw "Installed DLL verification failed. Check $target before playing."
    }
    Write-Host "Installed and verified: $target" -ForegroundColor Green
}
