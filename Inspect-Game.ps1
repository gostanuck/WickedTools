[CmdletBinding()]
param(
    [string] $GameDirectory,
    [string] $DotNet
)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'scripts/LocalGame.ps1')
$root = Find-WickedGame $GameDirectory
$manifest = Get-WickedManifest $root
$unity = Join-Path $root 'UnityPlayer.dll'
$metadata = Join-Path $root $script:WickedMetadata
$native = Join-Path $root 'GameAssembly.dll'
$identityFile = Join-Path $root 'NoRestForTheWicked_Data/app.info'

Write-Output "Game directory: $root"
if ($manifest) {
    Write-Output "Steam build ID: $($manifest.BuildId)"
    if ($manifest.BetaKey) { Write-Output "Steam beta branch: $($manifest.BetaKey)" }
} else {
    Write-Output 'Steam manifest unavailable for this directory.'
}
if (Test-Path -LiteralPath $unity -PathType Leaf) {
    Write-Output "Unity Player: $((Get-Item -LiteralPath $unity).VersionInfo.ProductVersion)"
}
if (Test-Path -LiteralPath $identityFile -PathType Leaf) {
    Write-Output "Unity identity: $((Get-Content -LiteralPath $identityFile) -join ' / ')"
}
if ((Test-Path -LiteralPath $native -PathType Leaf) -and (Test-Path -LiteralPath $metadata -PathType Leaf)) {
    $reader = [IO.BinaryReader]::new([IO.File]::OpenRead($metadata))
    try {
        if ($reader.BaseStream.Length -ge 8 -and $reader.ReadUInt32() -eq [uint32]4205910959) {
            Write-Output "Backend: IL2CPP, metadata v$($reader.ReadUInt32())"
        } else {
            Write-Output 'Backend: IL2CPP files present, metadata header unrecognized'
        }
    } finally {
        $reader.Dispose()
    }
} elseif (Test-Path -LiteralPath (Join-Path $root 'NoRestForTheWicked_Data/Managed/Assembly-CSharp.dll')) {
    Write-Output 'Backend: Mono'
} else {
    Write-Output 'Backend: could not identify the expected Unity files'
}

$loaderRoot = Join-Path $root 'MelonLoader'
$loaders = @(Get-WickedLoader $loaderRoot)
if ($loaders.Count -eq 0) { Write-Output 'MelonLoader IL2CPP runtime: absent' }
foreach ($loader in $loaders) {
    Write-Output "Loader runtime: $($loader.TargetFramework)"
    foreach ($name in @('MelonLoader.dll', 'Il2CppInterop.Runtime.dll', '0Harmony.dll')) {
        $dll = Join-Path $loader.Directory $name
        if (Test-Path -LiteralPath $dll -PathType Leaf) {
            $version = (Get-Item -LiteralPath $dll).VersionInfo.ProductVersion
            Write-Output "$name $version"
        } else {
            Write-Output "$name absent"
        }
    }
}
$interop = Join-Path $loaderRoot 'Il2CppAssemblies'
if (Test-Path -LiteralPath $interop -PathType Container) {
    $count = @(Get-ChildItem -LiteralPath $interop -File -Filter '*.dll').Count
    Write-Output "Generated DLLs: $count"
}
foreach ($name in @('UnityEngine.CoreModule.dll', 'UnityEngine.UI.dll', 'UnityEngine.UIModule.dll', 'UnityEngine.InputLegacyModule.dll', 'UnityEngine.TextRenderingModule.dll', 'Il2Cppmscorlib.dll', 'Il2Cpp__forsaken.dll', 'Il2Cppmoon.quantum.forsaken.dll', 'Il2CppQuantum.Engine.dll', 'Il2CppQuantum.Deterministic.dll')) {
    Write-Output "$name present: $(Test-Path -LiteralPath (Join-Path $interop $name) -PathType Leaf)"
}
if (-not $DotNet) {
    $localSdk = Join-Path $PSScriptRoot '.wicked-local/dotnet6/dotnet.exe'
    $DotNet = if (($loaders.TargetFramework -contains 'net6.0') -and (Test-Path -LiteralPath $localSdk)) { $localSdk } else { 'dotnet' }
}
if (Get-Command $DotNet -ErrorAction SilentlyContinue) {
    $sdks = @(& $DotNet --list-sdks)
    if ($sdks.Count) { $sdks | ForEach-Object { Write-Output ".NET SDK: $_" } }
    else { Write-Output '.NET SDK: absent from the selected dotnet installation' }
} else {
    Write-Output '.NET SDK: dotnet executable unavailable'
}
