# Read-only metadata checks. Never load the game or call native IL2CPP functions.
param([string]$GameDirectory,[string]$ModPath)
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot '../scripts/LocalGame.ps1')
$game=Find-WickedGame $GameDirectory
if (!$ModPath) { $ModPath=Join-Path $PSScriptRoot '../src/WickedTools/bin/Release/net6.0/WickedTools.dll' }
[void][Reflection.Assembly]::LoadFrom((Join-Path $game 'MelonLoader/net6/Mono.Cecil.dll'))
$base=Join-Path $game 'MelonLoader/Il2CppAssemblies'
$client=[Mono.Cecil.ModuleDefinition]::ReadModule((Join-Path $base 'Il2Cpp__forsaken.dll'))
$steam=[Mono.Cecil.ModuleDefinition]::ReadModule((Join-Path $base 'Il2Cppcom.rlabrecque.steamworks.net.dll'))
$mod=[Mono.Cecil.ModuleDefinition]::ReadModule((Resolve-Path -LiteralPath $ModPath).Path)
try {
    function Test-NativeMethod($type,[string[]]$names) {
        foreach ($name in $names) {
            $methods=@($type.Methods | Where-Object Name -CEQ $name)
            if ($methods.Count -ne 1 -or 'il2cpp_runtime_invoke' -notin $methods[0].Body.Instructions.Operand.Name) {
                throw "Missing native wrapper $($type.Name).$name"
            }
            Write-Output "OK $($type.Name).$name"
        }
    }
    Test-NativeMethod ($client.GetType('Il2CppMoon.Forsaken.RevisedInput')) @(
        'GetGamepadBuffered','GetCategoryActiveState','SetCategoryActiveState','GetActionContainers',
        'GetCurrentVisualInputMode','DisableGameplayKeyboardAndMouse')
    Test-NativeMethod ($client.GetType('Il2CppMoon.Forsaken.RevisedGamepadInputBase')) @('GetAxisDirect')
    Test-NativeMethod ($client.GetType('Il2CppMoon.Forsaken.RevisedInputControl')) @('get_RevisedControllerUnbuffered')
    Test-NativeMethod ($steam.GetType('Il2CppSteamworks.SteamUtils')) @(
        'ShowFloatingGamepadTextInput','DismissFloatingGamepadTextInput','IsSteamRunningOnSteamDeck','IsOverlayEnabled')
    $types=$mod.GetTypes().FullName
    if ('WickedTools.GameIntegration.PadInput' -notin $types -or 'WickedTools.Core.Controller' -notin $types) {
        throw 'Missing controller code'
    }
    $reader=$mod.GetType('WickedTools.GameIntegration.XInputPad')
    $state=$reader.Methods | Where-Object Name -CEQ 'XInputGetState'
    if (!$state.IsPInvokeImpl -or $state.PInvokeInfo.Module.Name -ne 'xinput1_4.dll') {
        throw 'Missing native XInput reader'
    }
    if (($types -match '(Mock|LabCheck|WtLab|Preview$|CaptureChecks|^UnityEngine\.)') -or
        ($mod.AssemblyReferences.Name -match 'Forms|System.Drawing|Preview|XInput') -or
        ($mod.GetType('WickedTools.UI.ItemWindow').Methods.Name -match 'SelfTest|RunLabChecks|CheckHeroLab|RunEditorChecks')) {
        throw 'Unexpected test-only dependencies or types'
    }
    Write-Output 'OK production assembly isolation'
} finally { $client.Dispose(); $steam.Dispose(); $mod.Dispose() }
