$script:WickedAppId = '1371980'
$script:WickedExe = 'NoRestForTheWicked.exe'
$script:WickedMetadata = 'NoRestForTheWicked_Data/il2cpp_data/Metadata/global-metadata.dat'

function Get-VdfValue([string] $Text, [string] $Key) {
    $match = [regex]::Match($Text, ('(?im)^\s*"' + [regex]::Escape($Key) + '"\s+"([^"\r\n]*)"'))
    if ($match.Success) { $match.Groups[1].Value }
}

function Find-WickedGame([string] $GameDirectory) {
    if ($GameDirectory) {
        $directory = (Resolve-Path -LiteralPath $GameDirectory).Path
        if (-not (Test-Path -LiteralPath (Join-Path $directory $script:WickedExe) -PathType Leaf)) {
            throw "Game executable missing in $directory"
        }
        return $directory
    }

    $steamRoots = @(
        (Get-ItemProperty 'HKCU:\Software\Valve\Steam' -Name SteamPath -ErrorAction SilentlyContinue).SteamPath
        (Get-ItemProperty 'HKLM:\SOFTWARE\WOW6432Node\Valve\Steam' -Name InstallPath -ErrorAction SilentlyContinue).InstallPath
        (Get-ItemProperty 'HKLM:\SOFTWARE\Valve\Steam' -Name InstallPath -ErrorAction SilentlyContinue).InstallPath
    )
    if ([Environment]::GetEnvironmentVariable('ProgramFiles(x86)')) {
        $steamRoots += Join-Path ([Environment]::GetEnvironmentVariable('ProgramFiles(x86)')) 'Steam'
    }

    foreach ($steam in ($steamRoots | Where-Object { $_ } | Select-Object -Unique)) {
        $libraries = @($steam)
        $vdf = Join-Path $steam 'steamapps/libraryfolders.vdf'
        if (Test-Path -LiteralPath $vdf -PathType Leaf) {
            $libraries += [regex]::Matches((Get-Content -LiteralPath $vdf -Raw), '(?im)^\s*"(?:path|\d+)"\s+"([^"\r\n]+)"') |
                ForEach-Object { $_.Groups[1].Value.Replace('\\', '\') } |
                Where-Object { [IO.Path]::IsPathRooted($_) }
        }

        foreach ($library in ($libraries | Select-Object -Unique)) {
            $apps = Join-Path $library 'steamapps'
            $manifest = Join-Path $apps "appmanifest_$script:WickedAppId.acf"
            if (-not (Test-Path -LiteralPath $manifest -PathType Leaf)) { continue }
            $text = Get-Content -LiteralPath $manifest -Raw
            if ((Get-VdfValue $text 'appid') -ne $script:WickedAppId) { continue }
            $install = Get-VdfValue $text 'installdir'
            if ($install -notmatch '^[^\\/:]+$' -or $install -in @('.', '..')) { continue }
            $directory = Join-Path (Join-Path $apps 'common') $install
            if (Test-Path -LiteralPath (Join-Path $directory $script:WickedExe) -PathType Leaf) {
                return (Resolve-Path -LiteralPath $directory).Path
            }
        }
    }
    throw 'Steam App 1371980 was not found. Supply -GameDirectory for a manually located installation.'
}

function Get-WickedManifest([string] $GameDirectory) {
    $parent = Split-Path -Parent $GameDirectory
    if (-not $parent -or -not (Split-Path -Parent $parent)) { return }
    $file = Join-Path (Split-Path -Parent $parent) "appmanifest_$script:WickedAppId.acf"
    if (Test-Path -LiteralPath $file -PathType Leaf) {
        $text = Get-Content -LiteralPath $file -Raw
        if ((Get-VdfValue $text 'appid') -eq $script:WickedAppId -and
            (Get-VdfValue $text 'installdir') -eq (Split-Path -Leaf $GameDirectory)) {
            [pscustomobject]@{
                BuildId = Get-VdfValue $text 'buildid'
                BetaKey = Get-VdfValue $text 'BetaKey'
            }
        }
    }
}

function Get-WickedLoader([string] $LoaderRoot) {
    foreach ($folder in @('net6', 'net8', 'net10')) {
        $directory = Join-Path $LoaderRoot $folder
        $assembly = Join-Path $directory 'MelonLoader.dll'
        $config = Join-Path $directory 'MelonLoader.runtimeconfig.json'
        if (-not (Test-Path -LiteralPath $assembly -PathType Leaf)) { continue }
        $framework = if (Test-Path -LiteralPath $config -PathType Leaf) {
            (Get-Content -LiteralPath $config -Raw | ConvertFrom-Json).runtimeOptions.tfm
        } else {
            $folder + '.0'
        }
        [pscustomobject]@{ Directory = $directory; Assembly = $assembly; TargetFramework = $framework }
    }
}
