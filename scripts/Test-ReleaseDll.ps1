[CmdletBinding()]
param([Parameter(Mandatory)][string] $Path)

$ErrorActionPreference = 'Stop'
$src = Join-Path $PSScriptRoot '../src/WickedTools'
$project = [xml](Get-Content -LiteralPath (Join-Path $src 'WickedTools.csproj') -Raw)
$version = [string]($project.SelectSingleNode('/Project/PropertyGroup/Version').InnerText)
$label = [string]($project.SelectSingleNode('/Project/PropertyGroup/InformationalVersion').InnerText)
$entry = Get-Content -LiteralPath (Join-Path $src 'WickedToolsMod.cs') -Raw
if ($entry -notmatch ('const string ReleaseVersion\s*=\s*"' + [regex]::Escape($version) + '"')) {
    throw 'MelonLoader and project versions disagree.'
}
$translations = Get-Content -LiteralPath (Join-Path $src 'Core/Translations.cs') -Raw -Encoding UTF8
if ($translations -cnotmatch ('ReleaseName\s*=>\s*"' + [regex]::Escape($label) + '"')) {
    throw 'Menu and product version labels disagree.'
}

# Read the assembly identity and bytes without loading the mod or its game dependencies.
$identity = [Reflection.AssemblyName]::GetAssemblyName($Path)
$productVersion = [Diagnostics.FileVersionInfo]::GetVersionInfo($Path).ProductVersion
if ($identity.Name -ne 'WickedTools' -or $identity.Version.ToString(3) -ne $version.Split('-')[0] -or
    -not $label -or $productVersion -cne $label) {
    throw "Expected WickedTools $label ($version), found $identity (product version: $productVersion)"
}
$bytes = [IO.File]::ReadAllBytes($Path)
$metadata = [Text.Encoding]::ASCII.GetString($bytes)
# These are packaging checks. They cannot verify in-game behavior.
$features = [ordered]@{
    Exaltation    = 'ReadExaltation','DrawExaltation','ValidExalt','get_SublimeEmber','CanEnchantmentBeExalted','GetItemExaltStacks'
    ExaltedGear   = 'OnItemExalted','RefreshEquippedBonuses','RefreshModifiersForEquipment','NeedsModifierRefresh','get_CanEditEffects','get_ExaltLocked'
    ExaltRemoval  = 'get_CanRemoveExalt','ValidExaltSlot','ExecutionOrder','get_RedistributeExalt'
    Runes         = 'InstallRune','Rearrange','get_SwapRunes','ConfirmedExtraction'
    WeaponRunes   = 'DrawWeaponRunes','ApplyWeapon','SetWeaponRune','WeaponRuneDetails','RearrangeWeapon','EditBuiltIn','ConfirmedBuiltIn'
    Warnings      = 'WarningCircle','WarningIcon','WarningLabel'
    Notifications = 'StartNotice','UpdateNotice','DrawNotice','ShakeOffset'
    Descriptions  = 'EffectSidebar','DrawReadOnlyEffects','EffectDetails'
    Header        = 'DrawHeader','HeaderIcons','SettingsIcon','CloseIcon','DrawSettings','TryLoadLogo','WickedTools.Logo','get_ReleaseName'
    Progress      = 'LowerProgress','get_LowerOneLevel','get_ResetLevelXp','get_ResetProgress'
    UniqueItems   = 'FixedEffects','SelectItemEffects','get_UsesFixedEffects'
    Attributes    = 'CanRedistribute','PrepareAllocation','get_FreeRespec'
    Background    = 'MenuBlur','BeforeUI','get_BlurBackground'
    Upgrades      = 'DrawUpgrades','ReadUpgrades','IchorId','LearnAll','UpdateRecipes'
    Preview       = 'DrawAttributePreview','DrawLoad','DrawScaling','ReadScaling'
    RuneDetails   = 'RuneDetails','RuneCosts','get_UnlockRuneSlot'
    Controller    = 'XInputPad','RestoreCategories','ReadPad'
    Give          = 'EditorGrantItem','RequestGrant','get_Give'
    Projects      = 'DrawProjects','BuildingProjects','BuilderVendorProjectsData','SupplyProjects','SupplyNext','ProjectGrant'
    Seneschal     = 'DrawSeneschal','CrucibleService','GetCrucibleCurrencyForPlayer','AwardPermanentCrucibleCurrency','get_MaxCrucibleCurrency'
    ProjectProgress = 'ReadProgress','GetStateForActivity','get_ProjectsInProgress','get_ContributedAmount','Shortfall','get_NeedsUpgrade'
    ProjectStorage = 'GetItemMatchingCountOnlyPlayerStorage','ReadStorage','get_InStorage','AllComplete','TabVisible'
    Currency      = 'WalletDetails','WalletService','AddGold','TryCredit','CoinIcon'
}
foreach ($group in $features.Keys) {
    foreach ($symbol in $features[$group]) {
        if (-not $metadata.Contains($symbol + [char]0)) {
            throw "Missing DLL marker for $group - $symbol"
        }
    }
}

# Compare all 280 x 210 alpha bytes, including zeroes, without a lossy text conversion.
$logo = [IO.File]::ReadAllBytes((Join-Path $src 'UI/Logo.alpha'))
$binary = [Text.Encoding]::GetEncoding(28591)
if ($logo.Length -ne 58800 -or ($logo -notcontains 255) -or ($logo -notcontains 0) -or
    -not $binary.GetString($bytes).Contains($binary.GetString($logo))) {
    throw 'WickedTools.Logo is missing, blank, or does not match UI/Logo.alpha.'
}
Write-Host "Verified Wicked Tools $label - $($features.Count) feature groups and embedded logo."
