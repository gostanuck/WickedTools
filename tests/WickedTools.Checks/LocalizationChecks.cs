using System.Reflection;
using WickedTools.Core;
using WickedTools.UI;

internal static class LocalizationChecks
{
    internal static void Run(Action<bool,string> check)
    {
        var expected = new Dictionary<UiLanguage,string>
        {
            [UiLanguage.English] = "Settings", [UiLanguage.Russian] = "Настройки",
            [UiLanguage.French] = "Paramètres", [UiLanguage.Italian] = "Impostazioni",
            [UiLanguage.German] = "Einstellungen", [UiLanguage.Spanish] = "Ajustes",
            [UiLanguage.BrazilianPortuguese] = "Configurações", [UiLanguage.Polish] = "Ustawienia",
            [UiLanguage.Japanese] = "設定", [UiLanguage.Korean] = "설정",
            [UiLanguage.SimplifiedChinese] = "设置", [UiLanguage.TraditionalChinese] = "設定"
        };
        var messages = typeof(L).GetProperties(BindingFlags.Static | BindingFlags.NonPublic)
            .Where(p => p.PropertyType == typeof(string)).ToArray();
        check(expected.Count == Enum.GetValues<UiLanguage>().Length, "All game languages");
        var helmet = new ItemRow(99, "T", "sample", "Gear", "HeadGear", "Gold", 1,
            Count:1, Slot:"ArmourHelmet", Equipped:true);
        var other = helmet with { Slot="ArmourBody" };
        var bag = new Browser();
        bag.Load(new[] { other,helmet });
        bag.SelectCategory("Armor", "HeadGear");
        bag.Pick(FilterKind.Rarity,"Gold");
        bag.Select(Array.IndexOf(bag.Rows, helmet));
        var keys = new Preferences(Bindings:KeyBindings.Default with { Menu="Ctrl+Space" });
        var saved = keys.Export();
        L.SelectLanguage("Russian");
        foreach (var (language,settings) in expected)
        {
            string name = language.ToString();
            check(L.SelectLanguage(name) && L.CurrentLanguage == language && L.Settings == settings, "Switch to " + name);
            check(L.ReleaseName == "beta v0.0.1", "Public release label in " + name);
            check(!L.SelectLanguage(name) && !L.SelectLanguage(null) && L.Settings == settings, "Stable or absent setting");
            foreach (var message in messages)
            {
                string? value = (string?)message.GetValue(null);
                check(!string.IsNullOrWhiteSpace(value) && !value.Contains('\uFFFD') &&
                      (language == UiLanguage.Russian || !value.Any(c => c >= 'А' && c <= 'я')),
                      name + " " + message.Name);
            }
            bag.Query = "old";
            check(bag.Choices(FilterKind.Set).Length == 0, "No inventory set filter in " + name);
            bag.LanguageChanged();
            bag.Load(new[] { other,helmet });
            check(bag.Selected == helmet && bag.Category=="Armor" && bag.Type=="HeadGear" &&
                  bag.Expanded=="Armor" && bag.Rarity=="Gold" && bag.Set==null && bag.Query=="", "Preserve inventory selection");
            check(bag.Tree.Single().Header.Title == L.Armor && bag.Tree.Single().Children.Single().Title == L.Headgear,
                "Rebuild group and child labels");
            check(bag.Choices(FilterKind.Rarity).Single(x=>x.Key=="Gold").Title == L.Unique, "Rarity dropdown");
            check(bag.Choices(FilterKind.Scope)[1].Title == L.Equipped, "Scope dropdown");
            check(helmet.SlotTitle == L.Head && helmet.Slot=="ArmourHelmet" &&
                  (helmet with {Slot="RightHand3"}).SlotTitle == L.RightHand+" 3", "Equipment slots");
            check(helmet.SlotDetail == L.Head && (helmet with {Slot="Unknown"}).SlotDetail == null &&
                  (helmet with {Slot="Unknown"}).SlotTitle == L.Equipped, "Saved equipment beside the editor badge");
            bag.Query = $"{L.Armor} {L.Headgear} {L.Unique}";
            bag.Filter(helmet);
            check(bag.Rows.Length==2 && bag.Selected==helmet, "Search localized type, category and rarity");
            check(L.AttributeName(2)==L.Strength && L.AttributeName(7)==L.Focus, "Attribute order");
            const string asset="plagueResistanceIncreased";
            string title=language==UiLanguage.Russian ? "Очищенный" : "Purified";
            string changes=TraitDescription.Join(new[] { TraitDescription.DamageTaken(L.PlagueTaken,-6554d/65536), L.Weight+" +5" });
            var trait=EffectText.ForTrait(asset,title,changes,true,"");
            check(trait.Name==title && trait.AssetName==asset && trait.Explanation==L.PlagueTaken+" -10%   ·   "+L.Weight+" +5",
                "Trait card separates localized name, resistance and weight");
            check(trait.Summary.Contains(title) && trait.Summary.Contains(changes) && !trait.Summary.Contains(asset),
                "Inventory trait summary preserves both effects");
            check(trait.Matches("plagueresistance") && trait.Matches(title) && trait.Matches(L.Weight) &&
                  trait.Matches("-10%") && !trait.Matches("iceResistance"),"Search by trait name, modifier and original ID");
            check(EffectText.ForTrait(asset,asset,changes,true,"").Explanation==changes &&
                  EffectText.ForTrait(asset,title,"",true,"").Explanation==L.NoDescription,"Incomplete trait descriptions");
            var enchantment=new EffectText("Bonus",true,"asset");
            check(enchantment.Summary=="Bonus" && enchantment.Explanation=="Bonus","Ordinary enchantment text");
            check(KeyBindings.Label(keys.ActiveKeys.Menu)=="Ctrl+"+L.Space && keys.Export()==saved, "Key labels only");
            check(SpawnRules.Plan("0",12).Error == L.EnterInteger+" 12.", "Localized validation");
        }
        var catalog = new Browser(BrowserKind.Catalog);
        var sword = new ItemRow(201,"Меч","x","Gear","OneHandedWeapon","White",1);
        var axe = new ItemRow(202,"Топор","y","Gear","OneHandedWeapon","White",1);
        L.SelectLanguage("Russian");
        catalog.Load(new[] { sword,axe });
        catalog.Select(Array.IndexOf(catalog.Rows, sword));
        L.SelectLanguage("English");
        catalog.LanguageChanged();
        catalog.Load(Array.Empty<ItemRow>());
        catalog.Load(new[] { axe with {Name="Axe"}, sword with {Name="Sword"} });
        check(catalog.Selected?.Name=="Sword" && catalog.Rows[0].Name=="Axe","Keep catalog ID across async reload and reordering");
        L.SelectLanguage("Russian");
        check(L.SelectLanguage("Unknown") && L.Settings=="Settings", "Unknown language falls back to English");
        L.SelectLanguage("Japanese");
        check(L.SelectLanguage("99") && L.CurrentLanguage==UiLanguage.English, "Reject numeric language ID");
        L.SelectLanguage("Russian");
        check(L.SpawnItem=="Выдать предмет" && L.GameRules=="Правила игры" &&
              BrowseLabels.Grade("Gold")=="Уникальная", "Return to Russian");
    }
}
