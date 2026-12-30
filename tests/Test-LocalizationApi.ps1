# Read the installed IL2CPP wrappers with Cecil. This never starts or attaches to the game.
param([string]$GameDirectory, [string]$ModPath)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '../scripts/LocalGame.ps1')
$game = Find-WickedGame $GameDirectory
if (!$ModPath) { $ModPath = Join-Path $PSScriptRoot '../src/WickedTools/bin/Release/net6.0/WickedTools.dll' }
[void][Reflection.Assembly]::LoadFrom((Join-Path $game 'MelonLoader/net6/Mono.Cecil.dll'))
$base = Join-Path $game 'MelonLoader/Il2CppAssemblies'
$api = [Mono.Cecil.ModuleDefinition]::ReadModule((Join-Path $base 'Il2Cpp__forsaken.dll'))
$font = [Mono.Cecil.ModuleDefinition]::ReadModule((Join-Path $base 'UnityEngine.TextRenderingModule.dll'))
$mod = [Mono.Cecil.ModuleDefinition]::ReadModule((Resolve-Path -LiteralPath $ModPath).Path)
try {
    $prefix = 'Il2CppMoon.Forsaken.'
    $gameLanguages = $api.GetType($prefix+'Language').Fields | Where-Object IsLiteral | ForEach-Object Name
    $modLanguages = $mod.GetType('WickedTools.Core.UiLanguage').Fields | Where-Object IsLiteral | ForEach-Object Name
    if (!$gameLanguages -or (Compare-Object $gameLanguages $modLanguages -CaseSensitive)) { throw 'Language set mismatch' }
    Write-Output "OK all $($gameLanguages.Count) game languages"
    $setting = $api.GetType($prefix+'SettingsData').Properties | Where-Object Name -CEQ Language
    if ($setting.PropertyType.GenericArguments[0].FullName -cne ($prefix+'Language') -or
        'il2cpp_field_get_offset' -notin $setting.GetMethod.Body.Instructions.Operand.Name) {
        throw 'Language setting wrapper unavailable'
    }
    Write-Output 'OK SettingsData.Language'
    $methods = @(
        $api.GetType($prefix+'Core').Methods | Where-Object Name -CEQ get_SettingsData
        $api.GetType($prefix+'PlayerSetting`1').Methods | Where-Object Name -CEQ GetValue
        $font.GetType('UnityEngine.Font').Methods | Where-Object {
            $_.Name -ceq 'CreateDynamicFontFromOSFont' -and $_.Parameters[0].ParameterType.Name -ceq 'Il2CppStringArray'
        }
    )
    if ($methods.Count -ne 3) { throw 'Missing localization API' }
    foreach ($method in $methods) {
        if ('il2cpp_runtime_invoke' -notin $method.Body.Instructions.Operand.Name) { throw "Missing native call $method" }
        Write-Output "OK $($method.DeclaringType.Name).$($method.Name)"
    }
} finally {
    $mod.Dispose()
    $font.Dispose()
    $api.Dispose()
}
