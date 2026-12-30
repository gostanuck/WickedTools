using System.Text.RegularExpressions;

namespace WickedTools.Core;

// These are search groups, not a claim that the game awards a set bonus.
// Match at least two different equipment slots from the complete catalog.
internal static class ArmorSets
{
    private static readonly HashSet<string> Parts=new(StringComparer.OrdinalIgnoreCase)
    {
        "Шлем","Шлемак","Капюшон","Капор","Шляпа","Маска","Шапка","Корона","Каска","Клобук","Забрало",
        "Нагрудник","Латы","Броня","Доспех","Доспехи","Кираса","Роба","Туника","Мантия","Плащ","Кольчуга",
        "Жилет","Куртка","Облачение","Одеяние","Рубаха","Кафтан","Камзол","Панцирь",
        "Рукавицы","Перчатки","Наручи","Поручи","Рукавички","Рукава","Краги","Рукавица","Обмотки",
        "Поножи","Рейтузы","Штаны","Шоссы","Брюки","Сапоги","Ботинки","Бриджи","Набедренники",
        "gear","items","item","data","set","equipment","equip","hero","wearable","head","headgear","helmet",
        "helm","hat","hood","mask","cowl","crown","cap","body","torso","armor","armour","chest","chestplate",
        "breastplate","vest","robe","mail","coat","cuirass","cloak","tunic","hands","hand","arms","gloves",
        "gauntlets","mitts","bracers","wraps","legs","leg","pants","trousers","greaves","leggings","boots",
        "breeches","tassets","of","the","s","a","male","female","asset"
    };

    private static (string Key,string Label) Family(string value,bool local)
    {
        value=Regex.Replace(value,@"(?<=\p{Ll})(?=\p{Lu})"," ");
        var words=Regex.Split(value,@"[^\p{L}\p{N}]+").Where(w=>w.Length>0 && !Parts.Contains(w)).ToArray();
        string name=string.Join(" ",words);
        if (name.Length<3 || !name.Any(char.IsLetter)) return ("","");
        var key=name.ToLowerInvariant();
        if (local) key=Regex.Replace(key,@"(ский|ская|ские|ское|ый|ая|ые|ое|ий|яя|ие|ее)\b","");
        return (key,name);
    }

    internal static Dictionary<long,string> Index(IEnumerable<ItemRow> catalog)
    {
        var result=new Dictionary<long,string>();
        var armor=catalog.Where(r=>r.Type is "HeadGear" or "BodyArmor" or "Pants" or "Gloves")
            .DistinctBy(x=>x.Id).Select(row=>
            {
                string path=row.Path.Replace('\\','/').Split('|')[0];
                return (Row:row,Local:Family(row.Name,true),File:Family(Path.GetFileNameWithoutExtension(path),false),
                    Parent:Family(path.Split('/').Reverse().Skip(1).FirstOrDefault()??"",false));
            }).ToArray();
        foreach (var g in armor.SelectMany(x=>new[] { ("L"+x.Local.Key,x.Local,x.Row),("F"+x.File.Key,x.File,x.Row),
                     ("D"+x.Parent.Key,x.Parent,x.Row) })
                 .Where(x=>x.Item2.Key!="").GroupBy(x=>x.Item1)
                 .Where(g=>g.Count()>=2 && g.Select(x=>x.Row.Type).Distinct().Count()==g.Count())
                 .OrderByDescending(g=>g.Count()).ThenBy(g=>g.Key[0]=='L' ? 0 : g.Key[0]=='F' ? 1 : 2))
        {
            if (g.Any(x=>result.ContainsKey(x.Row.Id))) continue;
            var first=g.OrderByDescending(x=>x.Row.Type=="BodyArmor").First();
            string label=g.Key[0]=='L' ? first.Item2.Label : first.Row.Name;
            foreach (var piece in g) result[piece.Row.Id]=label;
        }
        return result;
    }
}
