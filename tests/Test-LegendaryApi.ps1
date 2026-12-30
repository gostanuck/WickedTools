# Verify the installed game bindings without launching the game.
param([string]$GameDirectory)
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot '../scripts/LocalGame.ps1')
$game=Find-WickedGame $GameDirectory
[void][Reflection.Assembly]::LoadFrom((Join-Path $game 'MelonLoader/net6/Mono.Cecil.dll'))
$base=Join-Path $game 'MelonLoader/Il2CppAssemblies'
$quantum=[Mono.Cecil.ModuleDefinition]::ReadModule((Join-Path $base 'Il2Cppmoon.quantum.forsaken.dll'))
$client=[Mono.Cecil.ModuleDefinition]::ReadModule((Join-Path $base 'Il2Cpp__forsaken.dll'))
try {
    $effects=$quantum.GetType('Il2CppQuantum.ItemEnchantmentComponent')
    $effect=$quantum.GetType('Il2CppQuantum.Enchantment')
    if (!$effects.IsExplicitLayout -or !$effect.IsExplicitLayout) { throw 'Missing component layout' }
    foreach ($field in @(
        @($effects,'m_trait','Il2CppQuantum.Enchantment',152),
        @($effect,'Asset','Il2CppQuantum.AssetRefEnchantmentData',8),
        @($effect,'ExaltStacks','System.Int16',0),
        @($effect,'Quality','System.UInt64',16)
    )) {
        $actual=$field[0].Fields | Where-Object Name -CEQ $field[1]
        if (!$actual -or $actual.FieldType.FullName -cne $field[2] -or $actual.Offset -ne $field[3]) {
            throw "Unexpected field layout $($field[1])"
        }
        Write-Output "OK $($field[0].Name).$($field[1])"
    }
    $types=$quantum.GetType('Il2CppQuantum.EnchantmentType').Fields.Name
    if ('Golden' -cnotin $types -or 'Trait' -cnotin $types) { throw 'Missing effect categories' }
    Write-Output 'OK Golden and Trait'
    foreach ($stat in 'Damage','Weight','PoiseDamage','StaggerDamage','AttackStaminaCost','FocusGainOnHit','CriticalChance','CriticalDamage') {
        if ($stat -cnotin $quantum.GetType('Il2CppQuantum.ItemStatType').Fields.Name) { throw "Missing stat $stat" }
        Write-Output "OK $stat"
    }
    foreach ($spec in @(
        @($quantum,'Il2CppQuantum.EnchantmentsAPI','TryGetTrait',3),
        @($quantum,'Il2CppQuantum.EnchantmentsAPI','IsEnchantmentTypeMatchingItem',3),
        @($quantum,'Il2CppQuantum.EnchantmentsAPI','GetQualityInterval',1),
        @($quantum,'Il2CppQuantum.EnchantmentsAPI','CalculateBoostedQuality',1),
        @($quantum,'Il2CppQuantum.ItemStatsComponent','AddBase',2),
        @($quantum,'Il2CppQuantum.ItemStatsComponent','GetStat',2),
        @($quantum,'Il2CppQuantum.AssetRefModifierData','Get',1),
        @($quantum,'Il2CppQuantum.ItemStatModifier','GetStatModificationProbe',3),
        @($quantum,'Il2CppQuantum.StatModifier','GetStatModificationProbe',2),
        @($client,'Il2CppMoon.Forsaken.ItemStatModificationExtension','GetStatModificationValuePreview',2),
        @($client,'Il2CppMoon.Forsaken.StatPreviewExtenstion','GetStatModificationValuePreview',4),
        @($client,'Il2CppMoon.Forsaken.InventoryHelper','GetDamageSchoolString',1),
        @($client,'Il2CppMoon.Forsaken.DescriptionDataProviderExtensions','ResolveDescription',5),
        @($client,'Il2CppMoon.Forsaken.DescriptionDataProviderExtensions','ResolveDescription',6),
        @($client,'Il2Cpp.EnchantmentDataAsset','Moon_Forsaken_IDescriptionDataProvider_GetData',1)
    )) {
        $binding=$spec[0].GetType($spec[1]).Methods | Where-Object {
            $_.Name -ceq $spec[2] -and $_.Parameters.Count -eq $spec[3] -and
            'il2cpp_runtime_invoke' -in $_.Body.Instructions.Operand.Name
        }
        if (!$binding) { throw "Missing native binding $($spec[1]).$($spec[2])" }
        Write-Output "OK $($spec[2]) $($spec[3])"
    }
} finally {
    $quantum.Dispose()
    $client.Dispose()
}
