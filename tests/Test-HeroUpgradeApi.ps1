# Inspect managed bindings without loading Unity or starting the game.
param([string]$GameDirectory, [string]$ModPath)
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot '../scripts/LocalGame.ps1')
$game=Find-WickedGame $GameDirectory
if (!$ModPath) { $ModPath=Join-Path $PSScriptRoot '../src/WickedTools/bin/Release/net6.0/WickedTools.dll' }
[void][Reflection.Assembly]::LoadFrom((Join-Path $game 'MelonLoader/net6/Mono.Cecil.dll'))
$q=[Mono.Cecil.ModuleDefinition]::ReadModule((Join-Path $game 'MelonLoader/Il2CppAssemblies/Il2Cppmoon.quantum.forsaken.dll'))
$mod=[Mono.Cecil.ModuleDefinition]::ReadModule((Resolve-Path -LiteralPath $ModPath).Path)
try {
    foreach ($test in @(
        'InventoryComponent InventoryCategoryLimits _InventoryCategoryLimits_e__FixedBuffer 0',
        'InventoryComponent ItemCount Int32 24','InventoryComponent MaxStackOverride Int32 28',
        'HungerComponent UnlockedHungerCapacity FP 24',
        'EquipmentComponent CurrentRightHandItemIndex Int32 8','EquipmentComponent CurrentLeftHandItemIndex Int32 4',
        'EquipmentComponent UnlockedMainhandSlots Int32 16','EquipmentComponent UnlockedOffhandSlots Int32 20',
        'EquipmentComponent UnlockedRingSlots Int32 24','EquipmentComponent UnlockedToolSlots Int32 28',
        'ItemComponent Level Int32 4','ItemComponent CreationLevel Int32 0','ItemComponent Seed Int32 8',
        'HeroRuneSlot IsStaticSlot QBoolean 0','HeroRuneSlot SlotOverwritten QBoolean 4',
        'HeroRuneSlot Unlocked QBoolean 8','HeroRuneSlot Rune RuneDataRef 12',
        'LevelComponent m_level Int32 0','LevelComponent m_levelOffset Int32 4',
        'LevelComponent m_experience FP 8','LevelComponent m_restedBonusExperience FP 16',
        'AttributeComponent m_unspentPoints Int32 32','AttributeComponent _m_attributes_ __m_attributes__e__FixedBuffer 0'
    )) {
        $type,$name,$kind,$offset=$test.Split(' ')
        $layout=$q.GetType("Il2CppQuantum.$type")
        $field=$layout.Fields | Where-Object Name -CEQ $name
        if (!$layout.IsExplicitLayout -or !$field -or $field.FieldType.Name -cne $kind -or $field.Offset -ne [int]$offset) {
            throw "Unexpected layout $test"
        }
        "OK $type.$name"
    }
    foreach ($test in @(
        'CommandProcessingSystem ExecuteGrantPlagueIchorRewardPlayerCommand Frame,Int32,GrantPlagueIchorRewardPlayerCommand',
        'HeroInventoryComponent LearnRecipe Frame,AssetRefRecipeItemData',
        'HeroInventoryComponent HasLearnedRecipe Frame,AssetRefRecipeItemData',
        'InventoryAPI GetCraftableItemsFromRecipe Frame,RecipeItemData',
        'InventoryAPI GetLimitedInventoryCount Frame,EntityRef,InventoryCategory',
        'InventoryAPI GetInventoryEntity Frame,EntityRef',
        'InventoryAPI GetNonEquippedItemCount Frame,EntityRef,InventoryCategory',
        'Frame/FrameEvents OnInventoryUpdate EntityRef',
        'EquipmentComponent GetItemEntityInSlot Frame,EquipmentSlot,Boolean',
        'HungerSystem UpdateHungerCapacity Frame,EntityRef',
        'AssetRefBalanceConfigData Get IAssetResolutionContext',
        'RunesAPI/Utility LockSlot Frame,EntityRef,Int32',
        'HungerAPI CanIncreaseHungerCapacity Frame,EntityRef',
        'RunesAPI/Utility AllSlotsUnlocked Frame,EntityRef',
        'AttributeComponent SetBaseCache AttributeType,Int32',
        'AttributeComponent ClearUnspentPoints','AttributeComponent AddUnspentPoints Int32',
        'Frame/FrameSignals OnAttributesSpent EntityRef',
        'Frame/FrameSignals OnLevelChanged EntityRef,Int32,Int32',
        'RunesAPI GetRune Frame,AssetRefHeroItemData',
        'RunesAPI/Utility GetRuneSlots Frame,EntityRef',
        'RunesAPI/Utility CanUnlockSlot Frame,EntityRef,Int32',
        'RunesAPI/Utility UnlockSlot Frame,EntityRef,Int32',
        'RunesAPI/Utility HasRune Frame,EntityRef,Int32',
        'RunesAPI/Utility GetRune Frame,EntityRef,Int32',
        'RunesAPI/Utility CanExtractRune Frame,EntityRef,Int32',
        'RunesAPI/Utility ExtractRune Frame,EntityRef,Int32',
        'RunesAPI/Utility TryFindRune Frame,EntityRef,RuneDataRef,Int32&',
        'RunesAPI/Utility IsRuneCompatible Frame,RuneData',
        'RunesAPI/Utility CanInsertRune Frame,EntityRef,Int32,RuneDataRef',
        'RunesAPI/Utility ClearSlot Frame,EntityRef,Int32',
        'RunesAPI/Utility SwapRunes Frame,EntityRef,Int32,Int32',
        'AssetRefActionData Get IAssetResolutionContext',
        'ActionData GetTotalCost Frame,EntityRef',
        'RunesAPI/Utility SetRune Frame,EntityRef,Int32,RuneDataRef',
        'RuneDataRef Get Frame','ItemStatsComponent Clean',
        'ItemsAPI SetLevel Frame,EntityRef,Int32',
        'ItemStatsSystem ExtractUpgradedItemStats Frame,ItemComponent*,ItemStatsComponent*,ItemEnchantmentComponent*,Boolean',
        'ItemStatsSystem ExtractTypeSpecificStats IAssetResolutionContext,ItemComponent*,ItemStatsComponent*,Boolean',
        'ItemStatsSystem ExtractAttributeScalingStats Frame,ItemComponent*,ItemStatsComponent*,AttributeComponent*,Boolean',
        'ItemStatsSystem ExtractPassiveItemStatModifiers Frame,ItemComponent*,ItemStatsComponent*,ItemEnchantmentComponent*,Boolean',
        'ItemStatsSystem UpdateItemStats Frame,EntityRef,ItemComponent*,ItemStatsComponent*,ItemEnchantmentComponent*'
    )) {
        $type,$name,$signature=$test.Split(' ')
        $found=@($q.GetType("Il2CppQuantum.$type").Methods | Where-Object {
            $_.Name -ceq $name -and ($_.Parameters.ParameterType.Name -join ',') -ceq [string]$signature -and
            'il2cpp_runtime_invoke' -in $_.Body.Instructions.Operand.Name
        })
        if ($found.Count -ne 1) { throw "Unexpected IL2CPP binding $test" }
        "OK $type.$name"
    }
    $methods=$mod.GetTypes().Methods
    if ($methods.Name -match 'TestHeroLab|CheckHeroLab|RunEquipmentChecks|RunEditorChecks|RunLabChecks') {
        throw 'Lab commands present in release'
    }
    'OK No lab commands'
    foreach ($method in 'PreviewUpgrade','CalculateWeapon','Redistribute','InstallRune','TryInstall','UtilityRunes',
        'ReadBags','BagLimits','RemoveUpgrade','UpgradeButtons','ConfirmsRemoval') {
        if ($method -cnotin $methods.Name) { throw "Missing $method" }
        "OK Release $method"
    }
} finally {
    $mod.Dispose()
    $q.Dispose()
}
