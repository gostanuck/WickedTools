# Read the two managed assemblies as metadata. Never load Unity or start a session.
param([string]$GameDirectory, [string]$ModPath)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '../scripts/LocalGame.ps1')
$game = Find-WickedGame $GameDirectory
if (!$ModPath) { $ModPath = Join-Path $PSScriptRoot '../src/WickedTools/bin/Release/net6.0/WickedTools.dll' }
[void][Reflection.Assembly]::LoadFrom((Join-Path $game 'MelonLoader/net6/Mono.Cecil.dll'))
$api = [Mono.Cecil.ModuleDefinition]::ReadModule((Join-Path $game 'MelonLoader/Il2CppAssemblies/Il2Cppmoon.quantum.forsaken.dll'))
$mod = [Mono.Cecil.ModuleDefinition]::ReadModule((Resolve-Path -LiteralPath $ModPath).Path)
try {
    $hooks = $mod.GetType('WickedTools.GameIntegration.Gameplay')
    function Test-WickedMethod([string]$TypeName, [string]$Name, [string]$Params, [string]$Handler, [switch]$Instance) {
        $type = $api.GetType("Il2CppQuantum.$TypeName")
        $matchesApi = @($type.Methods | Where-Object {
            $_.Name -ceq $Name -and $_.IsStatic -ne $Instance.IsPresent -and
                ($_.Parameters.ParameterType.Name -join ',') -ceq $Params
        })
        if ($matchesApi.Count -ne 1) { throw "Unexpected signature $TypeName.$Name" }
        $method = $matchesApi[0]
        if (!($method.Body.Instructions | Where-Object { $_.Operand.Name -eq 'il2cpp_runtime_invoke' })) {
            throw "No runtime invocation in $TypeName.$Name"
        }
        if ($Handler) {
            $handlerMethods = @($hooks.Methods | Where-Object { $_.Name -ceq $Handler -and $_.IsStatic })
            if ($handlerMethods.Count -ne 1) { throw "Missing or ambiguous handler $Handler" }
            foreach ($p in $handlerMethods[0].Parameters) {
                $expected = if ($p.Name -eq '__result') { $method.ReturnType }
                    elseif ($p.Name -match '^__(\d+)$') { $method.Parameters[[int]$Matches[1]].ParameterType }
                    else { throw "Unexpected argument $Handler $($p.Name)" }
                $actual = $p.ParameterType
                if ($actual.IsByReference -and !$expected.IsByReference) { $actual = $actual.ElementType }
                if ($actual.FullName -cne $expected.FullName) { throw "Signature mismatch $Handler $($p.Name)" }
            }
        }
        Write-Output "OK $TypeName.$Name $Handler"
    }
    Test-WickedMethod ItemTypeExtensions IsArmor 'ItemType'
    Test-WickedMethod ItemTypeExtensions IsUpgradable 'ItemType&'
    Test-WickedMethod ItemTypeExtensions CanHaveGems 'ItemType&'
    Test-WickedMethod ItemsAPI SetLevel 'Frame,EntityRef,Int32'
    Test-WickedMethod 'StatsSystem/Utils' ClampItemUpgradeLevel 'Frame,Int32'
    Test-WickedMethod EnchantmentsAPI GetGemSlotCount 'Frame,EntityRef'
    Test-WickedMethod EnchantmentsAPI TryGetGemAtIndex 'Frame,EntityRef,Int32,GemEnchantment&'
    Test-WickedMethod EnchantmentsAPI CanAddGem 'Frame,EntityRef,AssetRefHeroItemData'
    Test-WickedMethod EnchantmentsAPI TrySetGemSlot 'Frame,EntityRef,AssetRefEnchantGemItemData,Int32'
    Test-WickedMethod EnchantmentsAPI TryClearGemSlot 'Frame,EntityRef,Int32,GemEnchantment&'
    Test-WickedMethod ItemStatsSystem UpdateItemStats 'Frame,EntityRef,ItemComponent*,ItemStatsComponent*,ItemEnchantmentComponent*'
    Test-WickedMethod LevelSystem AddXP 'Frame,EntityRef,FP,ExpSource,Boolean' OnXp
    Test-WickedMethod DurabilityAPI TryApplyDamage 'Frame,EntityRef,Int32,DurabilityLossReason,Int32&' OnWear
    Test-WickedMethod DamageResolverSystem ResolveDamage 'Frame,Damage&,DamageResponse&' OnDamage
    Test-WickedMethod 'PayloadsSystem/HealthPayloadSystem' ResolveRequest 'Frame,PayloadRequestMeta&,HealthPayloadRequest&' OnHealing -Instance
    Test-WickedMethod 'StatsSystem/Hero' GetStaminaCost 'Frame,EntityRef,FP,ActionCostType' OnCost
    Test-WickedMethod StaminaSystem GetActionStaminaRecoveryMultiplier 'Frame,EntityRef' OnRecovery
    Test-WickedMethod EconomyAPI GetCraftingIngredients 'Frame,HeroItemData,EntityRef' OnRecipe
    Test-WickedMethod InventoryAPI NotifyItemAdded 'Frame,EntityRef,EntityRef,EntityRef,EntityRef,Int32,NewInventoryItemSource,Boolean' OnHarvest
    Test-WickedMethod VendorAPI DiscardItem 'Frame,EntityRef,EntityRef,Int32'
    Test-WickedMethod CommodityAPI CanBeDiscarded 'Frame,EntityRef'
    Test-WickedMethod CommodityAPI IsKeyItem 'Frame,EntityRef'
    Test-WickedMethod LevelSystem GetExperienceToLevelUp 'Frame,Int32,Int32'
    Test-WickedMethod LevelSystem RemoveXP 'Frame,EntityRef,FP'
    Test-WickedMethod LevelSystem SpendAttributes 'Frame,EntityRef,AttributeMap`1'
    Test-WickedMethod AttributeComponent TrySpentPointsOnAttributes 'AttributeMap`1' -Instance
    # Local redistribution must work with no currency and no unspent points.
    foreach ($reference in $mod.GetMemberReferences()) {
        if (($reference.DeclaringType.FullName -eq 'Il2CppQuantum.EconomyAPI' -and
             $reference.Name -in 'GetRespecCost','CanPlayerAffordRespec') -or
            ($reference.DeclaringType.FullName -eq 'Il2CppQuantum.LevelSystem' -and
             $reference.Name -eq 'RespecAttributes')) {
            throw "Paid attribute redistribution in $ModPath ($($reference.Name))"
        }
    }
    Write-Output 'OK No paid attribute redistribution'
    Test-WickedMethod 'StatsSystem/Balance' GetHeroAttributesPerLevel 'Frame'
    Test-WickedMethod 'StatsSystem/Hero' FullyRestoreAllHeroStats 'Frame,EntityRef,Boolean'
    Test-WickedMethod 'StatsSystem/Items' GetRequirementsAtDropLevel 'IAssetResolutionContext,EquippableItemData'
    Test-WickedMethod 'StatsSystem/Items' GetRequirements 'IAssetResolutionContext,ItemComponent*'
    Test-WickedMethod EnchantmentsAPI AddEnchantment 'Frame,EntityRef,AssetRefEnchantmentData'
    Test-WickedMethod EnchantmentsAPI CanAddEnchantment 'Frame,EntityRef,AssetRefEnchantmentData'
    Test-WickedMethod EnchantmentsAPI ReplaceEnchantment 'Frame,EntityRef,AssetRefEnchantmentData,Int32,Boolean'
    Test-WickedMethod EnchantmentsAPI RemoveEnchantment 'Frame,EntityRef,Int32'
    Test-WickedMethod EnchantmentsAPI TryGetTrait 'Frame,EntityRef,Enchantment&'
    Test-WickedMethod EnchantmentsAPI ItemHasEnchantmentGroup 'Frame,EntityRef,EnchantmentGroupType,Int32'
    Test-WickedMethod EnchantmentsAPI IsEnchantmentTypeMatchingItem 'IAssetResolutionContext,AssetRefHeroItemData,AssetRefEnchantmentData'
    Test-WickedMethod EnchantmentsAPI IsEnchantmentBelongsToItemRarity 'IAssetResolutionContext,AssetRefEnchantmentData,ItemRarity'
    Test-WickedMethod EnchantmentsAPI GetQualityInterval 'UInt64'
    Test-WickedMethod EnchantmentsAPI CalculateBoostedQuality 'UInt64'
    Test-WickedMethod EnchantmentsAPI TryGetGemEnchantment 'Frame,ItemComponent*,AssetRefEnchantGemItemData,AssetRefEnchantmentData&'
    Test-WickedMethod EnchantGemItemData GetEnchantForItemType 'SecondaryItemType' -Instance
    Test-WickedMethod EnchantGemItemData HasEnchantData '' -Instance
    Test-WickedMethod AssetRefModifierData Get 'IAssetResolutionContext' -Instance
    Test-WickedMethod ScalingDataUtility GetScalingData 'Enchantment,IAssetResolutionContext'
    Test-WickedMethod ScalingDataUtility GetScalingData 'EnchantmentData,IAssetResolutionContext'
    $ui = [Mono.Cecil.ModuleDefinition]::ReadModule((Join-Path $game 'MelonLoader/Il2CppAssemblies/Il2Cpp__forsaken.dll'))
    try {
        $inputApi=[Mono.Cecil.ModuleDefinition]::ReadModule((Join-Path $game 'MelonLoader/Il2CppAssemblies/UnityEngine.InputLegacyModule.dll'))
        $coreApi=[Mono.Cecil.ModuleDefinition]::ReadModule((Join-Path $game 'MelonLoader/Il2CppAssemblies/UnityEngine.CoreModule.dll'))
        try {
            foreach ($methodName in 'GetKey','GetKeyDown') {
                $found=@($inputApi.GetType('UnityEngine.Input').Methods | Where-Object {
                    $_.Name -ceq $methodName -and $_.IsStatic -and $_.ReturnType.Name -eq 'Boolean' -and
                    ($_.Parameters.ParameterType.Name -join ',') -eq 'KeyCode'
                })
                if ($found.Count -ne 1 -or !$found[0].HasBody -or
                    ($found[0].Body.Instructions | Where-Object { $_.OpCode.Name -eq 'ldstr' -and $_.Operand -match 'unstripp' })) {
                    throw "Unexpected Input.$methodName"
                }
                Write-Output "OK Input.$methodName"
            }
            $keyNames=$coreApi.GetType('UnityEngine.KeyCode').Fields.Name
            $names=@('LeftControl','RightControl','LeftAlt','RightAlt','LeftShift','RightShift','Escape')+
                @(1..12 | ForEach-Object { "F$_" }) + @(65..90 | ForEach-Object { [string][char]$_ }) +
                @(0..9 | ForEach-Object { "Alpha$_"; "Keypad$_" })
            $bindings=$mod.GetType('WickedTools.Core.KeyBindings')
            $initializer=$bindings.Methods | Where-Object Name -eq '.cctor'
            $names+=@($initializer.Body.Instructions | Where-Object { $_.OpCode.Name -eq 'ldstr' -and $_.Operand } | ForEach-Object Operand)
            $names=@($names | Sort-Object -Unique -CaseSensitive)
            if ($names.Count -lt 90) { throw 'Missing shortcut names' }
            foreach ($name in $names) { if ($keyNames -cnotcontains $name) { throw "Unsupported key $name" } }
            Write-Output "OK UnityEngine.KeyCode ($($names.Count) names)"
        }
        finally { $inputApi.Dispose(); $coreApi.Dispose() }
        $target = $ui.GetType('Il2CppMoon.Forsaken.DescriptionDataProviderExtensions')
        $overload = @($target.Methods | Where-Object { $_.Name -eq 'ResolveDescription' -and
            ($_.Parameters.ParameterType.Name -join ',') -eq 'IDescriptionDataProvider,IAssetResolutionContext,ScalingMeta,Boolean,DescriptionValueProcessor,Nullable`1' })
        if ($overload.Count -ne 1 -or $overload[0].ReturnType.Name -ne 'String') { throw 'Missing description resolver' }
        Write-Output 'OK DescriptionDataProviderExtensions.ResolveDescription'
        $gemText=$ui.GetType('Il2CppMoon.Forsaken.EnchantmentDescriptionExtension')
        foreach ($effectType in 'EnchantmentData','Enchantment') {
            $overload=@($gemText.Methods | Where-Object {
                $_.Name -eq 'GetDescription' -and $_.IsStatic -and
                ($_.Parameters.ParameterType.Name -join ',') -eq "$effectType,Frame,EntityRef,Boolean"
            })
            if ($overload.Count -ne 1 -or $overload[0].ReturnType.Name -ne 'EnchantmentDescriptionPiece' -or
                !($overload[0].Body.Instructions | Where-Object { $_.Operand.Name -eq 'il2cpp_runtime_invoke' })) {
                throw "Missing item-specific gem description for $effectType"
            }
            Write-Output "OK EnchantmentDescriptionExtension.GetDescription ($effectType)"
        }
        $icon = $ui.GetType('Il2Cpp.EnchantmentDataAsset').Properties | Where-Object Name -eq 'Icon'
        if ($icon.PropertyType.FullName -ne 'UnityEngine.Sprite' -or !$icon.GetMethod) { throw 'Missing enchantment sprite' }
        Write-Output 'OK EnchantmentDataAsset.Icon'
        if ($mod.AssemblyReferences.Name -contains 'UnityEngine.ScreenCaptureModule') {
            throw 'The menu background must not depend on screen capture.'
        }
        $view = $ui.GetType('Il2Cpp.MoonRenderPipelineView')
        $draw = @($view.Methods | Where-Object { $_.Name -ceq 'DrawUI' -and !$_.IsStatic -and !$_.Parameters.Count })
        $blur = $mod.GetType('WickedTools.GameIntegration.MenuBlur')
        $prefix = @($blur.Methods | Where-Object { $_.Name -ceq 'BeforeUI' -and $_.IsStatic })
        if ($draw.Count -ne 1 -or $prefix.Count -ne 1 -or
            ($prefix[0].Parameters.ParameterType.FullName -join ',') -cne $view.FullName -or
            !($draw[0].Body.Instructions | Where-Object { $_.Operand.Name -eq 'il2cpp_runtime_invoke' })) {
            throw 'Invalid menu blur hook for MoonRenderPipelineView.DrawUI'
        }
        Write-Output 'OK Live menu blur hook'
        foreach ($entry in @(
            @{Dll='UI'; Type='UI.Text'; Method='GetGenerationSettings'; Args='Vector2'},
            @{Dll='UI'; Type='UI.Text'; Method='get_cachedTextGenerator'; Args=''},
            @{Dll='UI'; Type='UI.Text'; Method='get_pixelsPerUnit'; Args=''},
            @{Dll='TextRenderingModule'; Type='TextGenerator'; Method='Populate'; Args='String,TextGenerationSettings'},
            @{Dll='TextRenderingModule'; Type='TextGenerator'; Method='GetVertices'; Args='List`1'},
            @{Dll='CoreModule'; Type='Rendering.CommandBuffer'; Method='GetTemporaryRT'; Args='Int32,Int32,Int32,Int32,FilterMode,RenderTextureFormat'},
            @{Dll='CoreModule'; Type='Rendering.CommandBuffer'; Method='Blit'; Args='RenderTargetIdentifier,RenderTargetIdentifier'},
            @{Dll='CoreModule'; Type='Rendering.CommandBuffer'; Method='ReleaseTemporaryRT'; Args='Int32'}
        )) {
            $lib=[Mono.Cecil.ModuleDefinition]::ReadModule((Join-Path $game "MelonLoader/Il2CppAssemblies/UnityEngine.$($entry.Dll).dll"))
            try {
                $match=@($lib.GetType("UnityEngine.$($entry.Type)").Methods | Where-Object {
                    $_.Name -ceq $entry.Method -and ($_.Parameters.ParameterType.Name -join ',') -ceq $entry.Args
                })
                if ($match.Count -ne 1 -or !$match[0].HasBody -or
                    ($match[0].Body.Instructions | Where-Object { $_.OpCode.Name -eq 'ldstr' -and $_.Operand -match 'unstripp' })) {
                    throw "Invalid Unity wrapper $($entry.Method)"
                }
                Write-Output "OK $($entry.Type).$($entry.Method)"
            }
            finally { $lib.Dispose() }
        }
    }
    finally { $ui.Dispose() }
}
finally {
    $mod.Dispose()
    $api.Dispose()
}
