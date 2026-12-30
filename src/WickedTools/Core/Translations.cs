namespace WickedTools.Core;

// Text is resolved when used. The compiler checks the number of languages for each entry.
// English, Russian, French, Italian, German, Spanish, Brazilian Portuguese, Polish,
// Japanese, Korean, Simplified Chinese, Traditional Chinese.
internal static partial class L
{

    // Inventory categories, types and rarities
    internal static string Gems => Pick(
        "Gems", "Камни", "Gemmes", "Gemme", "Edelsteine", "Gemas",
        "Gemas", "Klejnoty", "宝石", "보석", "宝石", "寶石");
    internal static string Weapons => Pick(
        "Weapons", "Оружие", "Armes", "Armi", "Waffen", "Armas",
        "Armas", "Broń", "武器", "무기", "武器", "武器");
    internal static string Armor => Pick(
        "Armor", "Броня", "Armure", "Armatura", "Rüstung", "Armadura",
        "Armadura", "Pancerz", "防具", "방어구", "护甲", "護甲");
    internal static string Jewelry => Pick(
        "Jewelry", "Украшения", "Bijoux", "Gioielli", "Schmuck", "Joyas",
        "Joias", "Biżuteria", "装飾品", "장신구", "饰品", "飾品");
    internal static string Runes => Pick(
        "Runes", "Руны", "Runes", "Rune", "Runen", "Runas",
        "Runas", "Runy", "ルーン", "룬", "符文", "符文");
    internal static string Tools => Pick(
        "Tools", "Инструменты", "Outils", "Attrezzi", "Werkzeuge", "Herramientas",
        "Ferramentas", "Narzędzia", "道具", "도구", "工具", "工具");
    internal static string Recipes => Pick(
        "Recipes", "Рецепты", "Recettes", "Ricette", "Rezepte", "Recetas",
        "Receitas", "Przepisy", "レシピ", "제작법", "配方", "配方");
    internal static string Food => Pick(
        "Food", "Еда", "Nourriture", "Cibo", "Nahrung", "Comida",
        "Comida", "Żywność", "食料", "음식", "食物", "食物");
    internal static string Ammo => Pick(
        "Ammo", "Боеприпасы", "Munitions", "Munizioni", "Munition", "Munición",
        "Munição", "Amunicja", "弾薬", "탄약", "弹药", "彈藥");
    internal static string Consumables => Pick(
        "Consumables", "Расходники", "Consommables", "Consumabili", "Verbrauch", "Consumibles",
        "Consumíveis", "Zużywalne", "消耗品", "소모품", "消耗品", "消耗品");
    internal static string Housing => Pick(
        "Housing", "Обустройство", "Habitat", "Casa", "Einrichtung", "Hogar",
        "Casa", "Wyposażenie", "住居", "주거", "家居", "家居");
    internal static string Resources => Pick(
        "Resources", "Ресурсы", "Ressources", "Risorse", "Ressourcen", "Recursos",
        "Recursos", "Zasoby", "資源", "자원", "资源", "資源");
    internal static string Gear => Pick(
        "Gear", "Экипировка", "Équipement", "Equipaggiamento", "Ausrüstung", "Equipo",
        "Equipamento", "Ekwipunek", "装備", "장비", "装备", "裝備");
    internal static string Items => Pick(
        "Items", "Предметы", "Objets", "Oggetti", "Gegenstände", "Objetos",
        "Itens", "Przedmioty", "アイテム", "아이템", "物品", "物品");
    internal static string Misc => Pick(
        "Misc", "Прочее", "Divers", "Varie", "Sonstiges", "Varios",
        "Diversos", "Różne", "その他", "기타", "杂项", "雜項");
    internal static string OneHanded => Pick(
        "One-handed", "Одноручное", "À une main", "A una mano", "Einhändig", "A una mano",
        "Uma mão", "Jednoręczne", "片手武器", "한손 무기", "单手武器", "單手武器");
    internal static string TwoHanded => Pick(
        "Two-handed", "Двуручное", "À deux mains", "A due mani", "Zweihändig", "A dos manos",
        "Duas mãos", "Dwuręczne", "両手武器", "양손 무기", "双手武器", "雙手武器");
    internal static string Ranged => Pick(
        "Ranged", "Дальний бой", "À distance", "A distanza", "Fernkampf", "A distancia",
        "À distância", "Dystansowe", "遠距離", "원거리", "远程武器", "遠程武器");
    internal static string Arcane => Pick(
        "Arcane", "Магическое", "Magiques", "Magiche", "Magisch", "Mágicas",
        "Mágicas", "Magiczne", "魔法武器", "마법 무기", "魔法武器", "魔法武器");
    internal static string Shields => Pick(
        "Shields", "Щиты", "Boucliers", "Scudi", "Schilde", "Escudos",
        "Escudos", "Tarcze", "盾", "방패", "盾牌", "盾牌");
    internal static string Offhand => Pick(
        "Off-hand", "Вторая рука", "Main gauche", "Mano secondaria", "Nebenhand", "Mano secundaria",
        "Mão secundária", "Druga ręka", "副武器", "보조 무기", "副手", "副手");
    internal static string Orbs => Pick(
        "Orbs", "Сферы", "Orbes", "Sfere", "Kugeln", "Orbes",
        "Orbes", "Kule", "オーブ", "구슬", "法球", "法球");
    internal static string Quivers => Pick(
        "Quivers", "Колчаны", "Carquois", "Faretre", "Köcher", "Carcajes",
        "Aljavas", "Kołczany", "矢筒", "화살통", "箭袋", "箭袋");
    internal static string ChestArmor => Pick(
        "Chest armor", "Нагрудники", "Plastrons", "Corazze", "Brustschutz", "Corazas",
        "Peitorais", "Napierśniki", "胴防具", "상의", "胸甲", "胸甲");
    internal static string Headgear => Pick(
        "Headgear", "Головные уборы", "Casques", "Elmi", "Kopfschutz", "Cascos",
        "Elmos", "Hełmy", "頭防具", "투구", "头盔", "頭盔");
    internal static string Leggings => Pick(
        "Leggings", "Поножи", "Jambières", "Gambali", "Beinschutz", "Grebas",
        "Grevas", "Nagolenniki", "脚防具", "각반", "护腿", "護腿");
    internal static string Gloves => Pick(
        "Gloves", "Перчатки", "Gants", "Guanti", "Handschuhe", "Guantes",
        "Luvas", "Rękawice", "手袋", "장갑", "手套", "手套");
    internal static string Rings => Pick(
        "Rings", "Кольца", "Anneaux", "Anelli", "Ringe", "Anillos",
        "Anéis", "Pierścienie", "指輪", "반지", "戒指", "戒指");
    internal static string Amulets => Pick(
        "Amulets", "Амулеты", "Amulettes", "Amuleti", "Amulette", "Amuletos",
        "Amuletos", "Amulety", "護符", "부적", "护符", "護符");
    internal static string Quests => Pick(
        "Quests", "Задания", "Quêtes", "Missioni", "Quests", "Misiones",
        "Missões", "Zadania", "クエスト", "퀘스트", "任务", "任務");
    internal static string Keys => Pick(
        "Keys", "Ключи", "Clés", "Chiavi", "Schlüssel", "Llaves",
        "Chaves", "Klucze", "鍵", "열쇠", "钥匙", "鑰匙");
    internal static string Currency => Pick(
        "Currency", "Валюта", "Monnaie", "Valuta", "Währung", "Moneda",
        "Moeda", "Waluta", "通貨", "화폐", "货币", "貨幣");
    internal static string GoldCoin => Pick(
        "Gold coin", "Золотая монета", "Pièce d’or", "Moneta d’oro", "Goldmünze", "Moneda de oro",
        "Moeda de ouro", "Złota moneta", "金貨", "금화", "金币", "金幣");
    internal static string SilverCoin => Pick(
        "Silver coin", "Серебряная монета", "Pièce d’argent", "Moneta d’argento", "Silbermünze", "Moneda de plata",
        "Moeda de prata", "Srebrna moneta", "銀貨", "은화", "银币", "銀幣");
    internal static string BronzeCoin => Pick(
        "Bronze coin", "Бронзовая монета", "Pièce de bronze", "Moneta di bronzo", "Bronzemünze", "Moneda de bronce",
        "Moeda de bronze", "Brązowa moneta", "銅貨", "동화", "铜币", "銅幣");
    internal static string CoinFormat => Pick(
        "{0}g   {1}s   {2}b", "{0} з.   {1} с.   {2} б.", "{0} or   {1} arg.   {2} br.", "{0} oro   {1} arg.   {2} br.",
        "{0} G   {1} S   {2} B", "{0} oro   {1} pl.   {2} br.", "{0} ouro   {1} pr.   {2} br.", "{0} zł.   {1} sr.   {2} br.",
        "金 {0}   銀 {1}   銅 {2}", "금 {0}   은 {1}   동 {2}", "{0}金   {1}银   {2}铜", "{0}金   {1}銀   {2}銅");
    internal static string Balance => Pick(
        "Balance", "На счету", "Solde", "Saldo", "Guthaben", "Saldo",
        "Saldo", "Saldo", "所持金", "보유 금액", "余额", "餘額");
    internal static string BalanceLimit => Pick(
        "Balance limit reached.", "Достигнут лимит счёта.", "Solde maximal atteint.", "Saldo massimo raggiunto.",
        "Guthabenlimit erreicht.", "Saldo máximo alcanzado.", "Saldo máximo atingido.", "Osiągnięto limit salda.",
        "所持金の上限に達しました。", "잔액 한도에 도달했습니다.", "余额已达上限。", "餘額已達上限。");
    internal static string CreditBalance => Pick(
        "Add to balance", "Пополнить счёт", "Créditer le solde", "Aggiungi al saldo", "Guthaben erhöhen", "Añadir al saldo",
        "Adicionar ao saldo", "Zasil konto", "所持金に追加", "잔액에 추가", "增加余额", "增加餘額");
    internal static string UseCurrency => Pick(
        "Use the Currency category.", "Выберите категорию «Валюта».", "Utilisez la catégorie Monnaie.", "Usa la categoria Valuta.",
        "Wähle die Kategorie Währung.", "Usa la categoría Moneda.", "Use a categoria Moeda.", "Wybierz kategorię Waluta.",
        "通貨カテゴリを選択してください。", "화폐 카테고리를 선택하세요.", "请选择货币分类。", "請選擇貨幣分類。");
    internal static string Seeds => Pick(
        "Seeds", "Семена", "Graines", "Semi", "Saatgut", "Semillas",
        "Sementes", "Nasiona", "種", "씨앗", "种子", "種子");
    internal static string Arrows => Pick(
        "Arrows", "Стрелы", "Flèches", "Frecce", "Pfeile", "Flechas",
        "Flechas", "Strzały", "矢", "화살", "箭矢", "箭矢");
    internal static string Bolts => Pick(
        "Bolts", "Болты", "Carreaux", "Dardi", "Bolzen", "Virotes",
        "Virotes", "Bełty", "ボルト", "쇠뇌살", "弩箭", "弩箭");
    internal static string Healing => Pick(
        "Healing", "Лечение", "Soins", "Cure", "Heilung", "Curación",
        "Cura", "Leczenie", "回復", "치유", "治疗", "治療");
    internal static string Attack => Pick(
        "Attack", "Атака", "Attaque", "Attacco", "Angriff", "Ataque",
        "Ataque", "Atak", "攻撃", "공격", "攻击", "攻擊");
    internal static string Potions => Pick(
        "Potions", "Зелья", "Potions", "Pozioni", "Tränke", "Pociones",
        "Poções", "Mikstury", "ポーション", "물약", "药水", "藥水");
    internal static string Defense => Pick(
        "Defense", "Защита", "Défense", "Difesa", "Abwehr", "Defensa",
        "Defesa", "Obrona", "防御", "방어", "防御", "防御");
    internal static string Traps => Pick(
        "Traps", "Ловушки", "Pièges", "Trappole", "Fallen", "Trampas",
        "Armadilhas", "Pułapki", "罠", "함정", "陷阱", "陷阱");
    internal static string Totems => Pick(
        "Totems", "Тотемы", "Totems", "Totem", "Totems", "Tótems",
        "Totens", "Totemy", "トーテム", "토템", "图腾", "圖騰");
    internal static string WeaponOils => Pick(
        "Weapon oils", "Масла для оружия", "Huiles d’arme", "Oli per armi", "Waffenöle", "Aceites de armas",
        "Óleos de arma", "Oleje do broni", "武器用の油", "무기 기름", "武器油", "武器油");
    internal static string Bombs => Pick(
        "Bombs", "Бомбы", "Bombes", "Bombe", "Bomben", "Bombas",
        "Bombas", "Bomby", "爆弾", "폭탄", "炸弹", "炸彈");
    internal static string Rations => Pick(
        "Rations", "Пайки", "Rations", "Razioni", "Rationen", "Raciones",
        "Rações", "Racje", "携帯食", "전투 식량", "口粮", "口糧");
    internal static string SimpleMeals => Pick(
        "Simple meals", "Простые блюда", "Plats simples", "Piatti semplici", "Einfache Kost", "Platos simples",
        "Pratos simples", "Proste dania", "簡単な料理", "간단한 식사", "简餐", "簡餐");
    internal static string FineMeals => Pick(
        "Fine meals", "Изысканные блюда", "Plats raffinés", "Piatti raffinati", "Feine Speisen", "Platos finos",
        "Pratos finos", "Wykwintne dania", "高級料理", "고급 식사", "精致菜肴", "精致菜肴");
    internal static string Feasts => Pick(
        "Feasts", "Пиры", "Festins", "Banchetti", "Festmahle", "Banquetes",
        "Banquetes", "Uczty", "ごちそう", "만찬", "盛宴", "盛宴");
    internal static string Ingredients => Pick(
        "Ingredients", "Ингредиенты", "Ingrédients", "Ingredienti", "Zutaten", "Ingredientes",
        "Ingredientes", "Składniki", "材料", "재료", "原料", "原料");
    internal static string Seafood => Pick(
        "Fish and seafood", "Рыба и морепродукты", "Produits de la mer", "Pesce e frutti di mare", "Fisch und Meeresfrüchte", "Pescado y marisco",
        "Peixes e mariscos", "Ryby i owoce morza", "魚介類", "해산물", "鱼类和海鲜", "魚類和海鮮");
    internal static string MeatAndEggs => Pick(
        "Meat and eggs", "Мясо и яйца", "Viande et œufs", "Carne e uova", "Fleisch und Eier", "Carne y huevos",
        "Carne e ovos", "Mięso i jaja", "肉と卵", "고기와 달걀", "肉类和蛋类", "肉類和蛋類");
    internal static string Vegetables => Pick(
        "Vegetables", "Овощи", "Légumes", "Verdure", "Gemüse", "Verduras",
        "Legumes", "Warzywa", "野菜", "채소", "蔬菜", "蔬菜");
    internal static string Fruit => Pick(
        "Fruit and berries", "Фрукты и ягоды", "Fruits et baies", "Frutta e bacche", "Obst und Beeren", "Frutas y bayas",
        "Frutas e bagas", "Owoce i jagody", "果物とベリー", "과일과 베리", "水果和浆果", "水果和漿果");
    internal static string Herbs => Pick(
        "Herbs", "Травы", "Herbes", "Erbe", "Kräuter", "Hierbas",
        "Ervas", "Zioła", "薬草", "약초", "草药", "草藥");
    internal static string Roots => Pick(
        "Roots", "Корни", "Racines", "Radici", "Wurzeln", "Raíces",
        "Raízes", "Korzenie", "根", "뿌리", "根茎", "根莖");
    internal static string Wood => Pick(
        "Wood", "Древесина", "Bois", "Legno", "Holz", "Madera",
        "Madeira", "Drewno", "木材", "목재", "木材", "木材");
    internal static string Ore => Pick(
        "Ore", "Руда", "Minerai", "Minerale", "Erz", "Mineral",
        "Minério", "Ruda", "鉱石", "광석", "矿石", "礦石");
    internal static string Rocks => Pick(
        "Rocks", "Горные породы", "Roches", "Rocce", "Gestein", "Rocas",
        "Rochas", "Skały", "岩石", "암석", "岩石", "岩石");
    internal static string Hides => Pick(
        "Hides", "Шкуры", "Peaux", "Pelli", "Häute", "Pieles",
        "Peles", "Skóry", "原皮", "생가죽", "兽皮", "獸皮");
    internal static string CreatureParts => Pick(
        "Creature parts", "Части существ", "Parties de créatures", "Parti di creature", "Kreaturenteile", "Partes de criaturas",
        "Partes de criaturas", "Części stworzeń", "生物の部位", "생물 부위", "生物部位", "生物部位");
    internal static string Threads => Pick(
        "Threads", "Нити", "Fils", "Fili", "Fäden", "Hilos",
        "Fios", "Nici", "糸", "실", "线", "線");
    internal static string Ingots => Pick(
        "Ingots and alloys", "Слитки и сплавы", "Lingots et alliages", "Lingotti e leghe", "Barren und Legierungen", "Lingotes y aleaciones",
        "Lingotes e ligas", "Sztabki i stopy", "インゴットと合金", "주괴와 합금", "金属锭和合金", "金屬錠和合金");
    internal static string Fabrics => Pick(
        "Fabrics", "Ткани", "Tissus", "Tessuti", "Stoffe", "Tejidos",
        "Tecidos", "Tkaniny", "布地", "직물", "织物", "織物");
    internal static string Leather => Pick(
        "Leather", "Кожа", "Cuir", "Cuoio", "Leder", "Cuero",
        "Couro", "Skóra", "なめし革", "가죽", "皮革", "皮革");
    internal static string Planks => Pick(
        "Planks", "Доски", "Planches", "Assi", "Bretter", "Tablones",
        "Tábuas", "Deski", "板材", "판자", "木板", "木板");
    internal static string Fertilizer => Pick(
        "Fertilizer", "Удобрения", "Engrais", "Fertilizzante", "Dünger", "Fertilizante",
        "Fertilizante", "Nawóz", "肥料", "비료", "肥料", "肥料");
    internal static string Bricks => Pick(
        "Bricks", "Кирпичи", "Briques", "Mattoni", "Ziegel", "Ladrillos",
        "Tijolos", "Cegły", "レンガ", "벽돌", "砖块", "磚塊");
    internal static string Materials => Pick(
        "Materials", "Материалы", "Matériaux", "Materiali", "Materialien", "Materiales",
        "Materiais", "Materiały", "素材", "소재", "材料", "材料");
    internal static string RareMaterials => Pick(
        "Rare materials", "Редкие материалы", "Matériaux rares", "Materiali rari", "Seltene Stoffe", "Materiales raros",
        "Materiais raros", "Rzadkie materiały", "希少素材", "희귀 소재", "稀有材料", "稀有材料");
    internal static string Enchanting => Pick(
        "Enchanting", "Для чар", "Enchantement", "Incantamento", "Verzauberung", "Encantamiento",
        "Encantamento", "Zaklinanie", "付与素材", "마법 부여 재료", "附魔材料", "附魔材料");
    internal static string Components => Pick(
        "Components", "Компоненты", "Composants", "Componenti", "Bauteile", "Componentes",
        "Componentes", "Komponenty", "部品", "부품", "组件", "元件");
    internal static string Alloys => Pick(
        "Alloys", "Сплавы", "Alliages", "Leghe", "Legierungen", "Aleaciones",
        "Ligas", "Stopy", "合金", "합금", "合金", "合金");
    internal static string Cooking => Pick(
        "Cooking", "Кулинария", "Cuisine", "Cucina", "Kochen", "Cocina",
        "Culinária", "Gotowanie", "料理", "요리", "烹饪", "烹飪");
    internal static string Blueprints => Pick(
        "Blueprints", "Чертежи", "Plans", "Progetti", "Baupläne", "Planos",
        "Projetos", "Schematy", "設計図", "설계도", "图纸", "圖紙");
    internal static string Furniture => Pick(
        "Furniture", "Мебель", "Meubles", "Mobili", "Möbel", "Muebles",
        "Móveis", "Meble", "家具", "가구", "家具", "家具");
    internal static string Refining => Pick(
        "Refining", "Переработка", "Raffinage", "Raffinazione", "Veredelung", "Refinado",
        "Refino", "Rafinacja", "精製", "정제", "精炼", "精煉");
    internal static string Workbenches => Pick(
        "Workbenches", "Верстаки", "Établis", "Banchi da lavoro", "Werkbänke", "Bancos de trabajo",
        "Bancadas", "Stoły robocze", "作業台", "작업대", "工作台", "工作臺");
    internal static string Storage => Pick(
        "Storage", "Хранилища", "Stockage", "Depositi", "Lager", "Almacén",
        "Armazenamento", "Magazyny", "収納", "보관함", "储物", "儲物");
    internal static string FoodBags => Pick(
        "Food bags", "Сумки для еды", "Sacs à vivres", "Sacche per cibo", "Proviantbeutel", "Bolsas de comida",
        "Bolsas de comida", "Torby na żywność", "食料袋", "음식 가방", "食物袋", "食物袋");
    internal static string Utility => Pick(
        "Utility", "Вспомогательные", "Utilitaires", "Utilità", "Hilfsrunen", "Utilidad",
        "Utilidade", "Użytkowe", "補助", "보조", "辅助", "輔助");
    internal static string Embers => Pick(
        "Embers", "Искры", "Braises", "Braci", "Glut", "Ascuas",
        "Brasas", "Żar", "残り火", "불씨", "余烬", "余燼");
    internal static string FallenEmbers => Pick(
        "Fallen embers", "Небесные искры", "Braises déchues", "Braci cadute", "Gefallene Glut", "Ascuas caídas",
        "Brasas caídas", "Upadły żar", "堕ちた残り火", "떨어진 불씨", "陨落余烬", "隕落余燼");
    internal static string Notes => Pick(
        "Notes", "Записи", "Notes", "Note", "Notizen", "Notas",
        "Notas", "Notatki", "記録", "기록", "笔记", "筆記");
    internal static string Other => Pick(
        "Other", "Другие", "Autres", "Altro", "Andere", "Otros",
        "Outros", "Inne", "その他", "기타", "其他", "其他");
    internal static string Realm => Pick(
        "Realm", "Мир", "Royaume", "Reame", "Reich", "Reino",
        "Reino", "Kraina", "世界", "세계", "领域", "領域");
    internal static string Common => Pick(
        "Common", "Обычная", "Ordinaire", "Comune", "Gewöhnlich", "Común",
        "Comum", "Zwykłe", "通常", "일반", "普通", "普通");
    internal static string Magical => Pick(
        "Magical", "Магическая", "Magique", "Magico", "Magisch", "Mágico",
        "Mágico", "Magiczne", "魔法", "마법", "魔法", "魔法");
    internal static string Cursed => Pick(
        "Cursed", "Проклятая", "Maudit", "Maledetto", "Verflucht", "Maldito",
        "Amaldiçoado", "Przeklęte", "呪い", "저주", "诅咒", "詛咒");
    internal static string Unique => Pick(
        "Unique", "Уникальная", "Unique", "Unico", "Einzigartig", "Único",
        "Único", "Unikatowe", "ユニーク", "고유", "独特", "獨特");
    internal static string Unspecified => Pick(
        "Unspecified", "Не задана", "Non définie", "Non definita", "Ohne Angabe", "Sin definir",
        "Indefinida", "Nieokreślona", "未設定", "미지정", "未指定", "未指定");

    // Validation and compatibility
    internal static string ReopenItem => Pick(
        "Item changed. Reopen it.", "Предмет изменился. Откройте его заново.", "Objet modifié. Rouvrez-le.", "Oggetto cambiato. Riaprilo.", "Gegenstand geändert. Erneut öffnen.", "El objeto cambió. Ábrelo de nuevo.",
        "O item mudou. Abra-o novamente.", "Przedmiot zmieniony. Otwórz ponownie.", "変更されました。開き直してください。", "아이템이 변경됨. 다시 여세요.", "物品已变更，请重新打开。", "物品已變更，請重新打開。");
    internal static string CannotEdit => Pick(
        "Cannot edit this item.", "Этот предмет недоступен для изменения.", "Objet non modifiable.", "Oggetto non modificabile.", "Nicht bearbeitbar.", "Objeto no editable.",
        "Item não editável.", "Nie można edytować.", "編集できません。", "편집 불가", "无法编辑此物品。", "無法編輯此物品。");
    internal static string ProtectedProperties => Pick(
        "Unique rarity is fixed.", "Редкость уникальной вещи изменить нельзя.", "La rareté unique est fixe.", "La rarità unica è fissa.", "Die einzigartige Seltenheit ist fest.", "La rareza única es fija.",
        "A raridade única é fixa.", "Unikatowa rzadkość jest stała.", "固有アイテムのレア度は固定です。", "고유 아이템의 희귀도는 고정됩니다.", "独特物品的稀有度固定。", "獨特物品的稀有度固定。");
    internal static string InvalidSlot => Pick(
        "Invalid value or slot.", "Недоступное значение или ячейка. Проверьте ограничения предмета.", "Valeur ou emplacement invalide.", "Valore o slot non valido.", "Ungültiger Wert oder Platz.", "Valor o ranura no válidos.",
        "Valor ou espaço inválido.", "Błędna wartość lub miejsce.", "値またはスロットが無効です。", "잘못된 값 또는 슬롯", "数值或栏位无效。", "數值或欄位無效。");
    internal static string Unbound => Pick(
        "Unbound", "Не назначено", "Non assigné", "Non assegnato", "Unbelegt", "Sin asignar",
        "Sem tecla", "Brak", "未割当", "미지정", "未绑定", "未綁定");
    internal static string Space => Pick(
        "Space", "Пробел", "Espace", "Spazio", "Leertaste", "Espacio",
        "Espaço", "Spacja", "スペース", "스페이스", "空格", "空格");
    internal static string Mouse4 => Pick(
        "Mouse 4", "Мышь 4", "Souris 4", "Mouse 4", "Maus 4", "Ratón 4",
        "Mouse 4", "Mysz 4", "マウス4", "마우스 4", "鼠标4", "滑鼠4");
    internal static string Mouse5 => Pick(
        "Mouse 5", "Мышь 5", "Souris 5", "Mouse 5", "Maus 5", "Ratón 5",
        "Mouse 5", "Mysz 5", "マウス5", "마우스 5", "鼠标5", "滑鼠5");
    internal static string SharedItem => Pick(
        "Shared realm item.", "Этот предмет относится к общему инвентарю мира.", "Objet partagé du royaume.", "Oggetto del reame condiviso.", "Gemeinsamer Reichsgegenstand.", "Objeto compartido del reino.",
        "Item compartilhado do reino.", "Wspólny przedmiot krainy.", "世界の共有アイテムです。", "세계 공유 아이템", "领域共享物品。", "領域共享物品。");
    internal static string NotPersonal => Pick(
        "Not a personal item.", "Игра не относит этот предмет к личному инвентарю.", "Hors inventaire personnel.", "Fuori dall’inventario personale.", "Kein persönlicher Gegenstand.", "No es un objeto personal.",
        "Não é um item pessoal.", "To nie jest osobisty przedmiot.", "個人用ではありません。", "개인 아이템 아님", "非个人物品。", "非個人物品。");
    internal static string LockedItem => Pick(
        "Locked item. Cannot drop or destroy.", "Нельзя выдать предмет, который невозможно выбросить или уничтожить.", "Objet protégé. Impossible à jeter ou détruire.", "Oggetto protetto. Non eliminabile.", "Geschützt. Ablegen und Zerstören gesperrt.", "Protegido. No se puede tirar ni destruir.",
        "Protegido. Não pode largar ou destruir.", "Chroniony. Nie można wyrzucić ani zniszczyć.", "破棄できないため入手不可。", "버리거나 파괴할 수 없어 지급 불가", "无法丢弃或销毁，不能生成。", "無法丟棄或銷毀，不能生成。");
    internal static string UnknownLimit => Pick(
        "Unknown quantity limit.", "Игра не сообщила допустимое количество.", "Limite inconnue.", "Limite ignoto.", "Limit unbekannt.", "Límite desconocido.",
        "Limite desconhecido.", "Nieznany limit.", "上限不明。", "한도 알 수 없음", "数量上限未知。", "數量上限未知。");
    internal static string EnterInteger => Pick(
        "Enter a whole number from 1 to", "Введите целое число от 1 до", "Entrez un entier de 1 à", "Inserisci un intero da 1 a", "Ganze Zahl von 1 bis", "Introduce un entero de 1 a",
        "Digite um inteiro de 1 a", "Podaj liczbę całkowitą od 1 do", "整数を入力 1 ～", "정수 입력 1 ~", "请输入整数 1 至", "請輸入整數 1 至");
    internal static string StackChanged => Pick(
        "Stack or session changed. Refresh.", "Стек или сессия изменились. Обновите список.", "Pile ou session modifiée. Actualisez.", "Pila o sessione cambiata. Aggiorna.", "Stapel oder Sitzung geändert. Aktualisieren.", "Pila o sesión cambiada. Actualiza.",
        "Pilha ou sessão mudou. Atualize.", "Stos lub sesja zmienione. Odśwież.", "スタックかセッションが変わりました。更新してください。", "묶음 또는 세션 변경됨. 새로 고치세요.", "堆叠或会话已变更，请刷新。", "堆疊或會話已變更，請重新整理。");
    internal static string SecondStack => Pick(
        "Choose a compatible second stack.", "Нужен второй совместимый стек. Обновите список.", "Choisissez une autre pile compatible.", "Scegli un’altra pila compatibile.", "Passenden zweiten Stapel wählen.", "Elige otra pila compatible.",
        "Escolha outra pilha compatível.", "Wybierz drugi zgodny stos.", "統合可能な別のスタックを選択。", "호환되는 두 번째 묶음 선택", "请选择另一组可合并的物品。", "請選擇另一組可合并的物品。");
    internal static string NoRoom => Pick(
        "Not enough room. Free", "Не помещается. Свободно", "Place insuffisante. Libre", "Spazio insufficiente. Liberi", "Zu wenig Platz. Frei", "Sin espacio. Libre",
        "Sem espaço. Livre", "Brak miejsca. Wolne", "容量不足。空き", "공간 부족. 빈칸", "空间不足，空余", "空間不足，空余");
    internal static string Of => Pick(
        "/", "из", "/", "/", "/", "/",
        "/", "/", "/", "/", "/", "/");
    internal static string Unchanged => Pick(
        "Quantity unchanged.", "Количество не изменилось.", "Quantité inchangée.", "Quantità invariata.", "Menge unverändert.", "Cantidad sin cambios.",
        "Quantidade inalterada.", "Ilość bez zmian.", "数量に変更なし。", "수량 변경 없음", "数量未变。", "數量未變。");
    internal static string SteamMissing => Pick(
        "Steam library not found.", "Не удалось определить библиотеку Steam.", "Bibliothèque Steam introuvable.", "Libreria Steam non trovata.", "Steam-Bibliothek nicht gefunden.", "Biblioteca de Steam no encontrada.",
        "Biblioteca Steam não encontrada.", "Nie znaleziono biblioteki Steam.", "Steamライブラリが見つかりません。", "Steam 라이브러리를 찾을 수 없음", "找不到 Steam 库。", "找不到 Steam 庫。");
    internal static string RequiresBuild => Pick(
        "Requires public Steam build", "Для чтения данных нужна публичная сборка Steam", "Version publique Steam requise", "Richiesta versione pubblica Steam", "Öffentliche Steam-Version erforderlich", "Se requiere la versión pública de Steam",
        "Requer versão pública Steam", "Wymagana publiczna wersja Steam", "必要なSteam公開版", "필요한 Steam 공개 빌드", "需要 Steam 公开版本", "需要 Steam 公開版本");
    internal static string MetadataChanged => Pick(
        "Metadata changed. Reading disabled.", "Метаданные игры изменились. Чтение отключено.", "Métadonnées modifiées. Lecture désactivée.", "Metadati cambiati. Lettura disattivata.", "Metadaten geändert. Lesen deaktiviert.", "Metadatos cambiados. Lectura desactivada.",
        "Metadados alterados. Leitura desativada.", "Metadane zmienione. Odczyt wyłączony.", "メタデータ変更のため読み込み停止。", "메타데이터 변경으로 읽기 중지", "元数据已变更，读取已禁用。", "元資料已變更，讀取已禁用。");

    // Character and session data
    internal static string Poise => Pick(
        "Poise", "Устойчивость", "Équilibre", "Equilibrio", "Haltung", "Aplomo",
        "Equilíbrio", "Równowaga", "強靭度", "강인도", "韧性", "韌性");
    internal static string GearWeight => Pick(
        "Gear weight", "Вес снаряжения", "Poids équipé", "Peso equipaggiato", "Ausrüstungsgewicht", "Peso del equipo",
        "Peso equipado", "Waga sprzętu", "装備重量", "장비 무게", "装备重量", "裝備重量");
    internal static string LoadCapacity => Pick(
        "Load capacity", "Грузоподъёмность", "Charge maximale", "Carico massimo", "Tragkraft", "Carga máxima",
        "Carga máxima", "Udźwig", "最大装備重量", "최대 하중", "负重上限", "負重上限");
    internal static string StaminaRegen => Pick(
        "Stamina regen", "Регенерация сил", "Régén. d’endurance", "Recupero vigore", "Ausdauerregeneration", "Regen. de aguante",
        "Regen. de vigor", "Regeneracja kondycji", "スタミナ回復", "스태미나 회복", "耐力恢复", "耐力恢復");
    internal static string FocusGain => Pick(
        "Focus gain", "Получение фокуса", "Gain de concentration", "Guadagno focus", "Fokusgewinn", "Ganancia de enfoque",
        "Ganho de foco", "Przyrost skupienia", "集中力獲得", "집중력 획득", "专注获取", "專注獲取");
    internal static string CharacterChanged => Pick(
        "Character changed. Press Cancel.", "Данные героя изменились. Нажмите «Отменить».", "Personnage modifié. Cliquez sur Annuler.", "Personaggio cambiato. Premi Annulla.", "Charakter geändert. Abbrechen drücken.", "Personaje cambiado. Pulsa Cancelar.",
        "Personagem mudou. Clique em Cancelar.", "Postać zmieniona. Kliknij Anuluj.", "キャラクターが変化。キャンセルしてください。", "캐릭터 변경됨. 취소를 누르세요.", "角色已变更，请点击取消。", "角色已變更，請點選取消。");
    internal static string CharacterUnavailable => Pick(
        "Character editing unavailable.", "Изменения героя недоступны.", "Édition du personnage indisponible.", "Modifica personaggio non disponibile.", "Charakterbearbeitung gesperrt.", "Edición de personaje no disponible.",
        "Edição de personagem indisponível.", "Edycja postaci niedostępna.", "キャラクター編集不可。", "캐릭터 편집 불가", "无法编辑角色。", "無法編輯角色。");
    internal static string XpDenied => Pick(
        "Game refused XP.", "Игра не разрешает начислить опыт.", "XP refusée.", "PE rifiutati.", "EP abgelehnt.", "EXP rechazada.",
        "XP recusada.", "Odrzucono PD.", "経験値付与を拒否。", "경험치 지급 거부됨", "游戏拒绝发放经验。", "遊戲拒絕發放經驗。");
    internal static string CannotRestore => Pick(
        "Already full or unable to restore.", "Восстановление недоступно или шкалы уже заполнены.", "Jauges pleines ou récupération impossible.", "Barre piene o ripristino non disponibile.", "Bereits voll oder Wiederherstellung gesperrt.", "Barras llenas o recuperación no disponible.",
        "Barras cheias ou recuperação indisponível.", "Paski pełne lub odnowa niedostępna.", "最大値または回復不可。", "이미 가득 찼거나 회복 불가", "已满或无法恢复。", "已滿或無法恢復。");
    internal static string Applied => Pick(
        "Applied.", "Применено.", "Appliqué.", "Applicato.", "Angewendet.", "Aplicado.",
        "Aplicado.", "Zastosowano.", "適用しました。", "적용됨", "已应用。", "已應用。");
    internal static string DifferentResult => Pick(
        "Result differs from preview.", "Итог отличается от прогноза.", "Résultat différent de l’aperçu.", "Risultato diverso dall’anteprima.", "Ergebnis weicht von Vorschau ab.", "El resultado difiere de la vista previa.",
        "Resultado diferente da prévia.", "Wynik różni się od podglądu.", "結果が予測と異なります。", "미리보기와 결과가 다름", "结果与预览不同。", "結果與預覽不同。");
    internal static string Level => Pick(
        "Level", "Уровень", "Niveau", "Livello", "Stufe", "Nivel",
        "Nível", "Poziom", "レベル", "레벨", "等级", "等級");
    internal static string Xp => Pick(
        "XP", "Опыт", "XP", "PE", "EP", "EXP",
        "XP", "PD", "経験値", "경험치", "经验", "經驗");
    internal static string Points => Pick(
        "Points", "Очки", "Points", "Punti", "Punkte", "Puntos",
        "Pontos", "Punkty", "ポイント", "포인트", "点数", "點數");
    internal static string RespecDone => Pick(
        "Respec complete. Available", "Очки перераспределены. Свободно", "Réattribué. Disponibles", "Ridistribuiti. Disponibili", "Neu verteilt. Frei", "Redistribuidos. Libres",
        "Redistribuídos. Livres", "Rozdzielono. Wolne", "再配分完了。残り", "재분배 완료. 남음", "重置完成，剩余", "重置完成，剩余");
    internal static string CheckRespec => Pick(
        "Respec unconfirmed. Check stats.", "Перераспределение не подтверждено. Проверьте значения.", "Réattribution incertaine. Vérifiez les stats.", "Ridistribuzione incerta. Controlla i valori.", "Neuverteilung unbestätigt. Werte prüfen.", "Redistribución sin confirmar. Revisa los atributos.",
        "Redistribuição não confirmada. Confira os valores.", "Brak potwierdzenia. Sprawdź cechy.", "再配分未確認。能力値を確認。", "재분배 미확인. 능력치 확인 필요", "重置未确认，请检查属性。", "重置未確認，請檢查屬性。");
    internal static string Restored => Pick(
        "Bars restored.", "Ресурсы героя восстановлены.", "Jauges remplies.", "Barre ripristinate.", "Leisten aufgefüllt.", "Barras restauradas.",
        "Barras restauradas.", "Paski odnowione.", "ゲージ回復完了。", "회복 완료", "已恢复。", "已恢復。");
    internal static string PartialRestore => Pick(
        "Partial recovery. Check bars.", "Игра восстановила не все ресурсы. Проверьте шкалы.", "Récupération partielle. Vérifiez les jauges.", "Recupero parziale. Controlla le barre.", "Teilweise erholt. Leisten prüfen.", "Recuperación parcial. Revisa las barras.",
        "Recuperação parcial. Confira as barras.", "Niepełna odnowa. Sprawdź paski.", "一部のみ回復。ゲージを確認。", "일부만 회복됨. 수치 확인 필요", "仅部分恢复，请检查状态。", "僅部分恢復，請檢查狀態。");
    internal static string Unconfirmed => Pick(
        "Unconfirmed. Retry disabled until restart.", "Результат не подтверждён. Повтор отключён до перезапуска.", "Non confirmé. Réessai bloqué avant redémarrage.", "Esito incerto. Riprova dopo il riavvio.", "Unbestätigt. Erst nach Neustart erneut möglich.", "Sin confirmar. Reinicia para reintentar.",
        "Sem confirmação. Reinicie para tentar de novo.", "Nie potwierdzono. Ponów po restarcie.", "未確認。再起動まで再試行不可。", "미확인. 재시작 전 재시도 불가", "结果未确认，重启前禁止重试。", "結果未確認，重啟前禁止重試。");
    internal static string HeroCheckFailed => Pick(
        "Character check failed.", "Проверка героя не пройдена.", "Échec du contrôle du personnage.", "Verifica personaggio fallita.", "Charakterprüfung fehlgeschlagen.", "Error al verificar personaje.",
        "Falha ao verificar personagem.", "Błąd sprawdzania postaci.", "キャラクター確認失敗。", "캐릭터 확인 실패", "角色检查失败。", "角色檢查失敗。");
    internal static string Health => Pick(
        "Health", "Здоровье", "Santé", "Salute", "Gesundheit", "Salud",
        "Vida", "Zdrowie", "体力", "체력", "生命", "生命");
    internal static string Stamina => Pick(
        "Stamina", "Выносливость", "Endurance", "Vigore", "Ausdauer", "Aguante",
        "Vigor", "Kondycja", "スタミナ", "스태미나", "耐力", "耐力");
    internal static string Focus => Pick(
        "Focus", "Фокус", "Concentration", "Focus", "Fokus", "Enfoque",
        "Foco", "Skupienie", "集中力", "집중력", "专注", "專注");
    internal static string Loading => Pick(
        "Loading…", "Загрузка…", "Chargement…", "Caricamento…", "Laden…", "Cargando…",
        "Carregando…", "Ładowanie…", "読み込み中…", "불러오는 중…", "加载中…", "載入中…");
    internal static string LoadingNames => Pick(
        "Loading names", "Загрузка названий", "Chargement des noms", "Caricamento nomi", "Namen laden", "Cargando nombres",
        "Carregando nomes", "Wczytywanie nazw", "名前を読み込み中", "이름 불러오는 중", "加载名称", "載入名稱");
    internal static string RemainingCount => Pick(
        "remaining", "осталось", "restants", "rimanenti", "übrig", "restantes",
        "restantes", "pozostało", "残り", "남음", "剩余", "剩余");

    // Inventory operations
    internal static string CheckRealm => Pick(
        "Cannot delete. Check realm and hero.", "Удаление недоступно. Проверьте мир и персонажа.", "Suppression impossible. Vérifiez royaume et héros.", "Eliminazione impossibile. Controlla reame ed eroe.", "Löschen gesperrt. Reich und Held prüfen.", "No se puede borrar. Revisa reino y héroe.",
        "Não foi possível excluir. Confira reino e herói.", "Nie można usunąć. Sprawdź krainę i bohatera.", "削除不可。世界とキャラクターを確認。", "삭제 불가. 세계와 영웅 확인", "无法删除，请检查领域和角色。", "無法刪除，請檢查領域和角色。");
    internal static string ItemsChanged => Pick(
        "Items changed. Nothing deleted.", "Предметы изменились. Ничего не удалено.", "Objets modifiés. Rien de supprimé.", "Oggetti cambiati. Nulla eliminato.", "Gegenstände geändert. Nichts gelöscht.", "Objetos cambiados. Nada eliminado.",
        "Itens alterados. Nada excluído.", "Przedmioty zmienione. Nic nie usunięto.", "変更を検知。削除なし。", "아이템 변경됨. 삭제 없음", "物品已变更，未删除。", "物品已變更，未刪除。");
    internal static string Removed => Pick(
        "Deleted", "Удалено позиций", "Supprimés", "Eliminati", "Gelöscht", "Eliminados",
        "Excluídos", "Usunięto", "削除済み", "삭제됨", "已删除", "已刪除");
    internal static string UnitsLower => Pick(
        "units", "единиц", "unités", "unità", "Einheiten", "unidades",
        "unidades", "sztuk", "個数", "수량", "数量", "數量");
    internal static string CheckSkipped => Pick(
        "Others skipped. Check inventory.", "Остальные пропущены, проверьте инвентарь.", "Autres ignorés. Vérifiez l’inventaire.", "Altri ignorati. Controlla l’inventario.", "Rest übersprungen. Inventar prüfen.", "Resto omitido. Revisa el inventario.",
        "Outros ignorados. Confira o inventário.", "Resztę pominięto. Sprawdź ekwipunek.", "残りはスキップ。所持品を確認。", "나머지 건너뜀. 가방 확인", "其余已跳过，请检查背包。", "其余已跳過，請檢查背包。");
    internal static string CheckRemoval => Pick(
        "Deletion unconfirmed. Check bag. Retry disabled.", "Итог удаления не подтверждён. Проверьте сумку. Повтор отключён.", "Suppression incertaine. Vérifiez le sac. Réessai bloqué.", "Eliminazione incerta. Controlla la borsa. Riprova bloccata.", "Löschen unbestätigt. Tasche prüfen. Wiederholen gesperrt.", "Borrado sin confirmar. Revisa la bolsa. Reintento bloqueado.",
        "Exclusão incerta. Confira a bolsa. Nova tentativa bloqueada.", "Usunięcie niepotwierdzone. Sprawdź torbę. Ponowienie zablokowane.", "削除未確認。バッグを確認。再試行不可。", "삭제 미확인. 가방 확인 필요. 재시도 불가", "删除未确认，请检查背包。禁止重试。", "刪除未確認，請檢查背包。禁止重試。");
    internal static string Free => Pick(
        "Free", "Свободно", "Libre", "Libero", "Frei", "Libre",
        "Livre", "Wolne", "空き", "비어 있음", "空闲", "空閑");
    internal static string LoadingGame => Pick(
        "Loading game…", "Загрузка игры…", "Chargement du jeu…", "Caricamento gioco…", "Spiel lädt…", "Cargando juego…",
        "Carregando jogo…", "Wczytywanie gry…", "ゲーム読み込み中…", "게임 로딩 중…", "正在加载游戏…", "正在載入遊戲…");
    internal static string WaitingItems => Pick(
        "Waiting for item data…", "Ожидание базы предметов…", "Attente des objets…", "Attesa dati oggetti…", "Warte auf Gegenstandsdaten…", "Esperando objetos…",
        "Aguardando itens…", "Oczekiwanie na dane przedmiotów…", "アイテムデータ待機中…", "아이템 정보 대기 중…", "等待物品数据…", "等待物品資料…");
    internal static string RefreshAfterEntry => Pick(
        "Loading. Refresh after joining.", "Идёт загрузка. Обновите список после входа.", "Chargement. Actualisez après connexion.", "Caricamento. Aggiorna dopo l’accesso.", "Laden. Nach Beitritt aktualisieren.", "Cargando. Actualiza al entrar.",
        "Carregando. Atualize após entrar.", "Ładowanie. Odśwież po wejściu.", "ロード中。入場後に更新。", "로딩 중. 입장 후 새로 고치세요.", "加载中，进入后请刷新。", "載入中，進入后請重新整理。");
    internal static string SelectCharacter => Pick(
        "Select a character in the main menu.", "Выберите персонажа в главном меню.", "Choisissez un personnage au menu principal.", "Scegli un personaggio nel menu principale.", "Charakter im Hauptmenü wählen.", "Elige personaje en el menú principal.",
        "Escolha um personagem no menu principal.", "Wybierz postać w menu głównym.", "メインメニューでキャラクターを選択。", "메인 메뉴에서 캐릭터 선택", "在主菜单选择角色。", "在主選單選擇角色。");
    internal static string OnlyCharacter => Pick(
        "Only character", "Единственный персонаж", "Seul personnage", "Unico personaggio", "Einziger Charakter", "Único personaje",
        "Único personagem", "Jedyna postać", "唯一のキャラクター", "유일한 캐릭터", "唯一角色", "唯一角色");
    internal static string SelectedCharacter => Pick(
        "Selected character", "Выбранный персонаж", "Personnage choisi", "Personaggio scelto", "Gewählter Charakter", "Personaje elegido",
        "Personagem escolhido", "Wybrana postać", "選択中のキャラクター", "선택한 캐릭터", "所选角色", "所選角色");
    internal static string SavedData => Pick(
        "save data", "сохранённые данные", "sauvegarde", "salvataggio", "Spielstand", "partida guardada",
        "dados salvos", "zapis", "セーブデータ", "저장 데이터", "存档", "存檔");
    internal static string NoLocalSave => Pick(
        "No local copy. Enter a realm and open inventory.", "Нет локальной копии. Откройте инвентарь после входа в мир.", "Pas de copie locale. Ouvrez l’inventaire en jeu.", "Nessuna copia locale. Apri l’inventario nel reame.", "Keine lokale Kopie. Inventar im Reich öffnen.", "Sin copia local. Abre el inventario en el reino.",
        "Sem cópia local. Abra o inventário no reino.", "Brak kopii lokalnej. Otwórz ekwipunek w krainie.", "ローカルデータなし。世界に入って所持品を開いてください。", "로컬 사본 없음. 세계 입장 후 가방 열기", "无本地副本，进入领域后打开背包。", "無本地副本，進入領域后打開背包。");
    internal static string DiskCopy => Pick(
        "local copy", "локальная копия с диска", "copie locale", "copia locale", "lokale Kopie", "copia local",
        "cópia local", "kopia lokalna", "ローカルコピー", "로컬 사본", "本地副本", "本地副本");
    internal static string SaveStatus => Pick(
        "Save status", "Состояние сохранения", "État de la sauvegarde", "Stato salvataggio", "Speicherstatus", "Estado del guardado",
        "Estado do save", "Stan zapisu", "セーブ状態", "저장 상태", "存档状态", "存檔狀態");
    internal static string RefreshLater => Pick(
        "Refresh later.", "Обновите список позже.", "Actualisez plus tard.", "Aggiorna più tardi.", "Später aktualisieren.", "Actualiza más tarde.",
        "Atualize depois.", "Odśwież później.", "後で更新。", "나중에 새로 고치세요.", "稍后刷新。", "稍后重新整理。");
    internal static string NoSnapshot => Pick(
        "Inventory data unavailable.", "У персонажа нет доступного снимка инвентаря.", "Inventaire indisponible.", "Inventario non disponibile.", "Inventardaten fehlen.", "Inventario no disponible.",
        "Inventário indisponível.", "Brak danych ekwipunku.", "所持品データなし。", "가방 정보 없음", "背包数据不可用。", "背包資料不可用。");
    internal static string WaitingPlayer => Pick(
        "Waiting for local player…", "Ожидание локального игрока…", "Attente du joueur local…", "Attesa giocatore locale…", "Warte auf lokalen Spieler…", "Esperando jugador local…",
        "Aguardando jogador local…", "Oczekiwanie na gracza lokalnego…", "ローカルプレイヤー待機中…", "로컬 플레이어 대기 중…", "等待本地玩家…", "等待本地玩家…");
    internal static string WaitingCharacter => Pick(
        "Waiting for character…", "Ожидание появления персонажа…", "Attente du personnage…", "Attesa personaggio…", "Warte auf Charakter…", "Esperando personaje…",
        "Aguardando personagem…", "Oczekiwanie na postać…", "キャラクター待機中…", "캐릭터 대기 중…", "等待角色…", "等待角色…");
    internal static string Equipped => Pick(
        "Equipped", "Экипировано", "Équipé", "Indossato", "Angelegt", "Equipado",
        "Equipado", "Założone", "装備中", "장착 중", "已装备", "已裝備");
    internal static string Local => Pick(
        "local", "локально", "local", "locale", "lokal", "local",
        "local", "lokalnie", "ローカル", "로컬", "本地", "本地");
    internal static string AvailableStacks => Pick(
        "editable stacks", "доступно стеков", "piles modifiables", "pile modificabili", "änderbare Stapel", "pilas editables",
        "pilhas editáveis", "edytowalne stosy", "編集可能なスタック", "편집 가능한 묶음", "可编辑堆叠", "可編輯堆疊");
    internal static string ReadOnlyLower => Pick(
        "Read only", "только чтение", "Lecture seule", "Sola lettura", "Schreibgeschützt", "Solo lectura",
        "Somente leitura", "Tylko odczyt", "読み取り専用", "읽기 전용", "只读", "只讀");
    internal static string PersonalInventory => Pick(
        "Personal inventory", "Личный инвентарь", "Inventaire personnel", "Inventario personale", "Persönliches Inventar", "Inventario personal",
        "Inventário pessoal", "Ekwipunek osobisty", "個人の所持品", "개인 가방", "个人背包", "個人背包");
    internal static string Frame => Pick(
        "frame", "кадр", "image", "fotogramma", "Frame", "fotograma",
        "quadro", "klatka", "フレーム", "프레임", "帧", "幀");
    internal static string WritesDisabled => Pick(
        "Writes blocked until restart. Check inventory and Latest.log.", "Запись отключена до перезапуска. Проверьте инвентарь и Latest.log.", "Écriture bloquée jusqu’au redémarrage. Vérifiez inventaire et Latest.log.", "Scrittura bloccata fino al riavvio. Controlla inventario e Latest.log.", "Schreiben bis Neustart gesperrt. Inventar und Latest.log prüfen.", "Escritura bloqueada hasta reiniciar. Revisa inventario y Latest.log.",
        "Gravação bloqueada até reiniciar. Confira inventário e Latest.log.", "Zapis zablokowany do restartu. Sprawdź ekwipunek i Latest.log.", "再起動まで書き込み停止。所持品とLatest.logを確認。", "재시작 전 쓰기 불가. 가방과 Latest.log 확인", "重启前禁止写入，请检查背包和 Latest.log。", "重啟前禁止寫入，請檢查背包和 Latest.log。");
    internal static string SessionChanged => Pick(
        "Session changed. Refresh.", "Сессия изменилась. Обновите список.", "Session modifiée. Actualisez.", "Sessione cambiata. Aggiorna.", "Sitzung geändert. Aktualisieren.", "Sesión cambiada. Actualiza.",
        "Sessão mudou. Atualize.", "Sesja zmieniona. Odśwież.", "セッション変更。更新してください。", "세션 변경됨. 새로 고치세요.", "会话已变更，请刷新。", "會話已變更，請重新整理。");
    internal static string PlayerChanged => Pick(
        "Character changed. Refresh.", "Персонаж изменился. Обновите список.", "Personnage modifié. Actualisez.", "Personaggio cambiato. Aggiorna.", "Charakter geändert. Aktualisieren.", "Personaje cambiado. Actualiza.",
        "Personagem mudou. Atualize.", "Postać zmieniona. Odśwież.", "キャラクター変更。更新してください。", "캐릭터 변경됨. 새로 고치세요.", "角色已变更，请刷新。", "角色已變更，請重新整理。");
    internal static string Incomplete => Pick(
        "Incomplete data. Refresh inventory.", "Неполный снимок. Обновите инвентарь.", "Données incomplètes. Actualisez l’inventaire.", "Dati incompleti. Aggiorna l’inventario.", "Daten unvollständig. Inventar aktualisieren.", "Datos incompletos. Actualiza el inventario.",
        "Dados incompletos. Atualize o inventário.", "Niepełne dane. Odśwież ekwipunek.", "データ不足。所持品を更新。", "데이터 부족. 가방 새로 고침 필요", "数据不完整，请刷新背包。", "資料不完整，請重新整理背包。");
    internal static string IncompatibleStacks => Pick(
        "Incompatible stacks.", "Игра считает эти стеки несовместимыми.", "Piles incompatibles.", "Pile incompatibili.", "Stapel inkompatibel.", "Pilas incompatibles.",
        "Pilhas incompatíveis.", "Niezgodne stosy.", "統合できません。", "호환되지 않는 묶음", "堆叠不兼容。", "堆疊不兼容。");
    internal static string StackCheckFailed => Pick(
        "Stack check failed. See Latest.log.", "Проверка стека не удалась. Подробности в Latest.log.", "Échec du contrôle de pile. Voir Latest.log.", "Verifica pila fallita. Vedi Latest.log.", "Stapelprüfung fehlgeschlagen. Siehe Latest.log.", "Error de pila. Consulta Latest.log.",
        "Falha na pilha. Veja Latest.log.", "Błąd stosu. Zobacz Latest.log.", "スタック確認失敗。Latest.logを参照。", "묶음 확인 실패. Latest.log 참조", "堆叠检查失败，详见 Latest.log。", "堆疊檢查失敗，詳見 Latest.log。");
    internal static string Rejected => Pick(
        "Rejected. Original counts verified.", "Игра отклонила операцию. Исходные количества проверены.", "Refusé. Quantités initiales vérifiées.", "Rifiutato. Quantità iniziali verificate.", "Abgelehnt. Ursprungsmengen geprüft.", "Rechazado. Cantidades originales verificadas.",
        "Recusado. Quantidades originais verificadas.", "Odrzucono. Sprawdzono pierwotne ilości.", "拒否されました。元の数量を確認済み。", "거부됨. 원래 수량 확인 완료", "操作被拒绝，原数量已核实。", "操作被拒絕，原數量已核實。");
    internal static string Merged => Pick(
        "Merged", "Объединено", "Fusionné", "Unito", "Vereint", "Combinado",
        "Combinado", "Połączono", "統合済み", "합침", "已合并", "已合并");
    internal static string Into => Pick(
        "into", "в", "dans", "in", "in", "en",
        "em", "w", "→", "→", "→", "→");
    internal static string Stack => Pick(
        "Stack", "Стек", "Pile", "Pila", "Stapel", "Pila",
        "Pilha", "Stos", "スタック", "묶음", "堆叠", "堆疊");
    internal static string Was => Pick(
        "before", "было", "avant", "prima", "vorher", "antes",
        "antes", "przed", "変更前", "이전", "原有", "原有");
    internal static string NowCount => Pick(
        ", now", ", стало", ", après", ", ora", ", jetzt", ", ahora",
        ", agora", ", teraz", " →", " →", " →", " →");
    internal static string WorldChanged => Pick(
        "Realm or hero changed. Refresh.", "Мир или герой изменились. Обновите данные.", "Royaume ou héros modifié. Actualisez.", "Reame o eroe cambiato. Aggiorna.", "Reich oder Held geändert. Aktualisieren.", "Reino o héroe cambiado. Actualiza.",
        "Reino ou herói mudou. Atualize.", "Zmieniono krainę lub bohatera. Odśwież.", "世界か英雄が変更。更新してください。", "세계 또는 영웅 변경. 새로 고침 필요", "领域或角色已变更，请刷新。", "領域或角色已變更，請重新整理。");
    internal static string PointsRejected => Pick(
        "Point allocation unconfirmed.", "Игра не подтвердила распределение очков.", "Répartition non confirmée.", "Punti non confermati.", "Verteilung unbestätigt.", "Reparto sin confirmar.",
        "Distribuição não confirmada.", "Podział niepotwierdzony.", "配分未確認。", "분배 미확인", "分配未确认。", "分配未確認。");
    internal static string PointsKept => Pick(
        "Rejected. Points retained.", "Игра не приняла распределение. Очки сохранены.", "Refusé. Points conservés.", "Rifiutato. Punti conservati.", "Abgelehnt. Punkte behalten.", "Rechazado. Puntos intactos.",
        "Recusado. Pontos mantidos.", "Odrzucono. Punkty zachowane.", "拒否。ポイントは維持。", "거부됨. 포인트 유지", "分配被拒绝，点数已保留。", "分配被拒絕，點數已保留。");
    internal static string Spent => Pick(
        "Points spent", "Распределено очков", "Points dépensés", "Punti spesi", "Punkte verteilt", "Puntos usados",
        "Pontos usados", "Wydane punkty", "消費ポイント", "사용 포인트", "已用点数", "已用點數");
    internal static string Remaining => Pick(
        "remaining", "Осталось", "restants", "rimanenti", "übrig", "restantes",
        "restantes", "pozostało", "残り", "남음", "剩余", "剩余");
    internal static string PartialSnapshot => Pick(
        "Incomplete data. Refresh inventory.", "Снимок неполный. Обновите инвентарь.", "Données incomplètes. Actualisez l’inventaire.", "Dati incompleti. Aggiorna l’inventario.", "Daten unvollständig. Inventar aktualisieren.", "Datos incompletos. Actualiza el inventario.",
        "Dados incompletos. Atualize o inventário.", "Niepełne dane. Odśwież ekwipunek.", "データ不足。所持品を更新。", "데이터 부족. 가방 새로 고침 필요", "数据不完整，请刷新背包。", "資料不完整，請重新整理背包。");
    internal static string DurabilityChanged => Pick(
        "Item or durability changed.", "Прочность или предмет изменились.", "Objet ou durabilité modifié.", "Oggetto o durata cambiati.", "Gegenstand oder Haltbarkeit geändert.", "Objeto o durabilidad cambiados.",
        "Item ou durabilidade mudou.", "Zmieniono przedmiot lub trwałość.", "アイテムか耐久度が変化。", "아이템 또는 내구도 변경됨", "物品或耐久已变更。", "物品或耐久已變更。");
    internal static string RepairDenied => Pick(
        "Cannot repair this item.", "Игра не разрешает ремонт этого предмета.", "Objet irréparable.", "Oggetto non riparabile.", "Nicht reparierbar.", "No se puede reparar.",
        "Não é possível reparar.", "Nie można naprawić.", "修理できません。", "수리 불가", "无法修理此物品。", "無法修理此物品。");
    internal static string RepairFailed => Pick(
        "Repair failed. Durability unchanged.", "Игра не выполнила ремонт. Прочность не изменилась.", "Réparation échouée. Durabilité inchangée.", "Riparazione fallita. Durata invariata.", "Reparatur fehlgeschlagen. Haltbarkeit unverändert.", "Reparación fallida. Durabilidad sin cambios.",
        "Falha no reparo. Durabilidade inalterada.", "Błąd naprawy. Trwałość bez zmian.", "修理失敗。耐久度は変化なし。", "수리 실패. 내구도 변화 없음", "修理失败，耐久未变。", "修理失敗，耐久未變。");
    internal static string Repaired => Pick(
        "Repaired", "Предмет отремонтирован", "Réparé", "Riparato", "Repariert", "Reparado",
        "Reparado", "Naprawiono", "修理済み", "수리 완료", "已修理", "已修理");
    internal static string StaleStacks => Pick(
        "Stacks changed. Cancel and retry.", "Стеки изменились. Отмените изменения и повторите.", "Piles modifiées. Annulez et réessayez.", "Pile cambiate. Annulla e riprova.", "Stapel geändert. Abbrechen und wiederholen.", "Pilas cambiadas. Cancela y reintenta.",
        "Pilhas alteradas. Cancele e tente de novo.", "Stosy zmienione. Anuluj i ponów.", "スタック変更。キャンセル後に再試行。", "묶음 변경됨. 취소 후 재시도", "堆叠已变更，请取消后重试。", "堆疊已變更，請取消后重試。");
    internal static string Confirmed => Pick(
        "Confirmed", "Подтверждено", "Confirmé", "Confermato", "Bestätigt", "Confirmado",
        "Confirmado", "Potwierdzono", "確認済み", "확인됨", "已确认", "已確認");
    internal static string EditedStacks => Pick(
        "Stacks edited", "Изменено стеков", "Piles modifiées", "Pile modificate", "Stapel geändert", "Pilas editadas",
        "Pilhas editadas", "Zmienione stosy", "変更したスタック", "변경된 묶음", "已编辑堆叠", "已編輯堆疊");
    internal static string Timeout => Pick(
        "Frame timeout.", "Истекло время ожидания кадра.", "Délai dépassé.", "Tempo scaduto.", "Zeitüberschreitung.", "Tiempo agotado.",
        "Tempo esgotado.", "Czas minął.", "タイムアウト。", "시간 초과", "等待超时。", "等待超時。");
    internal static string UnknownRequest => Pick(
        "Unknown request.", "Неизвестный запрос.", "Requête inconnue.", "Richiesta ignota.", "Unbekannte Anfrage.", "Solicitud desconocida.",
        "Pedido desconhecido.", "Nieznane żądanie.", "不明な要求。", "알 수 없는 요청", "未知请求。", "未知請求。");
    internal static string NoFrame => Pick(
        "No verified frame. Cancelled.", "Нет подтверждённого кадра. Запрос отменён.", "Image non vérifiée. Annulé.", "Fotogramma non verificato. Annullato.", "Kein bestätigter Frame. Abgebrochen.", "Sin fotograma verificado. Cancelado.",
        "Sem quadro verificado. Cancelado.", "Brak potwierdzonej klatki. Anulowano.", "確認済みフレームなし。中止。", "확인된 프레임 없음. 취소됨", "无已验证帧，操作已取消。", "無已驗證幀，操作已取消。");
    internal static string EditorDisabled => Pick(
        "Editor disabled. See Latest.log.", "Редактор отключён. Проверьте Latest.log.", "Éditeur désactivé. Voir Latest.log.", "Editor disattivato. Vedi Latest.log.", "Editor deaktiviert. Siehe Latest.log.", "Editor desactivado. Consulta Latest.log.",
        "Editor desativado. Veja Latest.log.", "Edytor wyłączony. Zobacz Latest.log.", "編集停止。Latest.logを参照。", "편집기 비활성화. Latest.log 참조", "编辑已禁用，详见 Latest.log。", "編輯已禁用，詳見 Latest.log。");

    // Equipment and effects
    internal static string LookingForItems => Pick(
        "Finding items", "Поиск предметов", "Recherche d’objets", "Ricerca oggetti", "Gegenstände suchen", "Buscando objetos",
        "Buscando itens", "Szukanie przedmiotów", "アイテム検索中", "아이템 검색 중", "搜索物品", "搜尋物品");
    internal static string Definitions => Pick(
        "Item definitions", "Определения предметов", "Définitions d’objets", "Definizioni oggetti", "Gegenstandsdaten", "Datos de objetos",
        "Dados dos itens", "Dane przedmiotów", "アイテム情報", "아이템 정보", "物品数据", "物品資料");
    internal static string Effect => Pick(
        "Effect", "Эффект", "Effet", "Effetto", "Effekt", "Efecto",
        "Efeito", "Efekt", "効果", "효과", "效果", "效果");
    internal static string Shield => Pick(
        "Shield", "Щит", "Bouclier", "Scudo", "Schild", "Escudo",
        "Escudo", "Tarcza", "盾", "방패", "盾牌", "盾牌");
    internal static string Chest => Pick(
        "Chest", "Нагрудник", "Torse", "Torso", "Brust", "Torso",
        "Torso", "Tułów", "胴", "몸통", "胸部", "胸部");
    internal static string Head => Pick(
        "Head", "Голова", "Tête", "Testa", "Kopf", "Cabeza",
        "Cabeça", "Głowa", "頭", "머리", "头部", "頭部");
    internal static string GemNoEffect => Pick(
        "This gem has no effect on this item.", "На этой вещи камень не даёт бонуса.", "Cette gemme n’a aucun effet sur cet objet.", "Questa gemma non ha effetto su questo oggetto.", "Dieser Edelstein hat auf diesem Gegenstand keine Wirkung.", "Esta gema no tiene efecto en este objeto.",
        "Esta gema não tem efeito neste item.", "Ten klejnot nie daje premii temu przedmiotowi.", "このアイテムでは宝石の効果がありません。", "이 아이템에는 보석 효과가 없습니다.", "此宝石对这件物品无效。", "此寶石對這件物品無效。");
    internal static string NoBonus => Pick(
        "No effect description available.", "Игра не вернула описание эффекта для этой вещи.", "Aucune description de l’effet.", "Descrizione effetto assente.", "Keine Effektbeschreibung.", "Sin descripción del efecto.",
        "Sem descrição do efeito.", "Brak opisu efektu.", "効果の説明なし。", "효과 설명 없음", "无效果说明。", "無效果說明。");
    internal static string Damage => Pick(
        "Damage", "Урон", "Dégâts", "Danni", "Schaden", "Daño",
        "Dano", "Obrażenia", "ダメージ", "피해", "伤害", "傷害");
    internal static string Block => Pick(
        "Block", "Блок", "Blocage", "Blocco", "Block", "Bloqueo",
        "Bloqueio", "Blok", "防御", "막기", "格挡", "格擋");
    internal static string Weight => Pick(
        "Weight", "Вес", "Poids", "Peso", "Gewicht", "Peso",
        "Peso", "Waga", "重量", "무게", "重量", "重量");
    internal static string PoiseDamage => Pick(
        "Poise damage", "Урон стойкости", "Dégâts d’équilibre", "Danni all’equilibrio", "Haltungsschaden", "Daño de aplomo",
        "Dano de equilíbrio", "Obrażenia równowagi", "強靭削り", "강인도 피해", "韧性伤害", "韌性傷害");
    internal static string Stagger => Pick(
        "Stagger", "Ошеломление", "Étourdissement", "Stordimento", "Taumeln", "Aturdimiento",
        "Atordoamento", "Oszołomienie", "よろめき", "경직", "硬直", "硬直");
    internal static string StaminaCost => Pick(
        "Stamina cost", "Расход сил", "Coût en endurance", "Costo vigore", "Ausdauerkosten", "Coste de aguante",
        "Custo de vigor", "Koszt kondycji", "スタミナ消費", "스태미나 소모", "耐力消耗", "耐力消耗");
    internal static string FocusOnHit => Pick(
        "Focus per hit", "Фокус за удар", "Concentration par coup", "Focus per colpo", "Fokus je Treffer", "Enfoque por golpe",
        "Foco por golpe", "Skupienie za cios", "命中時の集中力", "적중 시 집중력", "命中专注", "命中專注");
    internal static string CritChance => Pick(
        "Crit chance", "Шанс крит. удара", "Chance de critique", "Prob. critico", "Krit. Chance", "Prob. crítica",
        "Chance crítica", "Szansa na kryt.", "会心率", "치명타 확률", "暴击率", "暴擊率");
    internal static string CritDamage => Pick(
        "Crit damage", "Крит. урон", "Dégâts critiques", "Danni critici", "Krit. Schaden", "Daño crítico",
        "Dano crítico", "Obrażenia kryt.", "会心ダメージ", "치명타 피해", "暴击伤害", "暴擊傷害");
    internal static string Strength => Pick(
        "Strength", "Сила", "Force", "Forza", "Stärke", "Fuerza",
        "Força", "Siła", "筋力", "힘", "力量", "力量");
    internal static string Dexterity => Pick(
        "Dexterity", "Ловкость", "Dextérité", "Destrezza", "Geschick", "Destreza",
        "Destreza", "Zręczność", "技量", "민첩", "敏捷", "敏捷");
    internal static string Faith => Pick(
        "Faith", "Вера", "Foi", "Fede", "Glaube", "Fe",
        "Fé", "Wiara", "信仰", "신앙", "信仰", "信仰");
    internal static string Intelligence => Pick(
        "Intelligence", "Интеллект", "Intelligence", "Intelligenza", "Intelligenz", "Inteligencia",
        "Inteligência", "Inteligencja", "知力", "지능", "智力", "智力");
    internal static string EquipLoad => Pick(
        "Equip load", "Нагрузка", "Charge", "Carico", "Traglast", "Carga",
        "Carga", "Obciążenie", "装備負荷", "장비 하중", "负重", "負重");
    internal static string Trait => Pick(
        "Trait", "Особенность", "Trait", "Tratto", "Merkmal", "Rasgo",
        "Traço", "Cecha", "特性", "특성", "特性", "特性");
    internal static string Socket => Pick(
        "Socket", "Гнездо", "Châsse", "Incavo", "Sockel", "Ranura",
        "Encaixe", "Gniazdo", "ソケット", "홈", "镶孔", "鑲孔");

    // Editing and spawning
    internal static string EditorUnavailable => Pick(
        "Editor unavailable this session.", "Редактор недоступен в этой сессии.", "Éditeur indisponible pour cette session.", "Editor non disponibile in questa sessione.", "Editor in dieser Sitzung gesperrt.", "Editor no disponible en esta sesión.",
        "Editor indisponível nesta sessão.", "Edytor niedostępny w tej sesji.", "このセッションは編集不可。", "현재 세션 편집 불가", "本次会话无法编辑。", "本次會話無法編輯。");
    internal static string MissingItem => Pick(
        "Item missing from inventory.", "Предмет не найден в личном инвентаре.", "Objet absent de l’inventaire.", "Oggetto assente dall’inventario.", "Nicht im Inventar.", "No está en el inventario.",
        "Fora do inventário.", "Brak w ekwipunku.", "所持品にありません。", "가방에 없음", "背包中找不到物品。", "背包中找不到物品。");
    internal static string EditDenied => Pick(
        "Cannot edit this item.", "Нельзя изменить эту вещь.", "Objet non modifiable.", "Oggetto non modificabile.", "Nicht bearbeitbar.", "Objeto no editable.",
        "Item não editável.", "Nie można edytować.", "編集できません。", "편집 불가", "无法编辑此物品。", "無法編輯此物品。");
    internal static string UniqueUnchanged => Pick(
        "Unique edit failed. Original properties retained.", "Игра не подтвердила изменение уникальной вещи. Исходные свойства сохранены.", "Échec sur l’objet unique. Propriétés conservées.", "Modifica oggetto unico fallita. Proprietà conservate.", "Änderung fehlgeschlagen. Einzigartige Eigenschaften erhalten.", "Edición de objeto único fallida. Propiedades intactas.",
        "Falha ao editar item único. Propriedades mantidas.", "Błąd edycji unikatu. Zachowano właściwości.", "ユニーク品の編集失敗。元の性能を維持。", "고유 아이템 편집 실패. 원래 속성 유지", "独特物品编辑失败，原属性已保留。", "獨特物品編輯失敗，原屬性已保留。");
    internal static string OriginalKept => Pick(
        "Edit failed. Original properties retained.", "Изменение недоступно или не подтверждено. Исходные свойства сохранены.", "Échec. Propriétés conservées.", "Modifica fallita. Proprietà conservate.", "Fehlgeschlagen. Eigenschaften erhalten.", "Edición fallida. Propiedades intactas.",
        "Falha na edição. Propriedades mantidas.", "Błąd edycji. Zachowano właściwości.", "編集失敗。元の性能を維持。", "편집 실패. 원래 속성 유지", "编辑失败，原属性已保留。", "編輯失敗，原屬性已保留。");
    internal static string ChangesApplied => Pick(
        "Applied.", "Изменения применены.", "Appliqué.", "Applicato.", "Angewendet.", "Aplicado.",
        "Aplicado.", "Zastosowano.", "適用しました。", "적용됨", "已应用。", "已應用。");
    internal static string UntilRecalculation => Pick(
        "until recalculation.", "до пересчёта.", "jusqu’au recalcul.", "fino al ricalcolo.", "bis zur Neuberechnung.", "hasta el recálculo.",
        "até recalcular.", "do przeliczenia.", "再計算まで。", "재계산 전까지", "重新计算前有效。", "重新計算前有效。");
    internal static string Stat => Pick(
        "Stat", "Характеристика", "Statistique", "Statistica", "Wert", "Atributo",
        "Atributo", "Cecha", "能力値", "능력치", "属性", "屬性");
    internal static string UntilItemUpdate => Pick(
        "until recalculation.", "до пересчёта вещи.", "jusqu’au recalcul.", "fino al ricalcolo.", "bis zur Neuberechnung.", "hasta el recálculo.",
        "até recalcular.", "do przeliczenia.", "再計算まで。", "재계산 전까지", "重新计算前有效。", "重新計算前有效。");
    internal static string PropertiesRestored => Pick(
        "Previous properties restored.", "Предыдущие свойства восстановлены.", "Propriétés restaurées.", "Proprietà ripristinate.", "Eigenschaften wiederhergestellt.", "Propiedades restauradas.",
        "Propriedades restauradas.", "Przywrócono właściwości.", "元の性能を復元。", "기존 속성 복원됨", "已恢复原属性。", "已恢復原屬性。");
    internal static string ItemEdited => Pick(
        "Item edited. Undo available.", "Предмет изменён. Доступна отмена.", "Objet modifié. Annulation possible.", "Oggetto modificato. Annullabile.", "Bearbeitet. Rückgängig möglich.", "Editado. Se puede deshacer.",
        "Editado. É possível desfazer.", "Zmieniono. Można cofnąć.", "編集済み。元に戻せます。", "편집 완료. 실행 취소 가능", "已编辑，可以撤销。", "已編輯，可以復原。");
    internal static string CheckItem => Pick(
        "Editor disabled. Check item and Latest.log.", "Редактор отключён. Проверьте вещь и Latest.log.", "Éditeur désactivé. Vérifiez l’objet et Latest.log.", "Editor disattivato. Controlla oggetto e Latest.log.", "Editor gesperrt. Gegenstand und Latest.log prüfen.", "Editor desactivado. Revisa el objeto y Latest.log.",
        "Editor desativado. Confira o item e Latest.log.", "Edytor wyłączony. Sprawdź przedmiot i Latest.log.", "編集停止。アイテムとLatest.logを確認。", "편집 중지. 아이템과 Latest.log 확인", "编辑已禁用，请检查物品和 Latest.log。", "編輯已禁用，請檢查物品和 Latest.log。");
    internal static string SpawnSessionChanged => Pick(
        "Session changed. Refresh.", "Сессия изменилась. Обновите каталог.", "Session modifiée. Actualisez.", "Sessione cambiata. Aggiorna.", "Sitzung geändert. Aktualisieren.", "Sesión cambiada. Actualiza.",
        "Sessão mudou. Atualize.", "Sesja zmieniona. Odśwież.", "セッション変更。更新してください。", "세션 변경됨. 새로 고치세요.", "会话已变更，请刷新。", "會話已變更，請重新整理。");
    internal static string SpawnSolo => Pick(
        "Requires local single-player.", "Выдача доступна только в одиночном локальном мире.", "Partie solo locale requise.", "Serve una partita locale in solitaria.", "Lokaler Einzelspieler erforderlich.", "Requiere partida local individual.",
        "Requer jogo solo local.", "Wymagana lokalna gra solo.", "ローカルソロプレイ限定。", "로컬 싱글 플레이 전용", "仅限本地单人游戏。", "僅限本地單人遊戲。");
    internal static string SpawnPlayerChanged => Pick(
        "Character changed. Refresh.", "Персонаж изменился. Обновите каталог.", "Personnage modifié. Actualisez.", "Personaggio cambiato. Aggiorna.", "Charakter geändert. Aktualisieren.", "Personaje cambiado. Actualiza.",
        "Personagem mudou. Atualize.", "Postać zmieniona. Odśwież.", "キャラクター変更。更新してください。", "캐릭터 변경됨. 새로 고치세요.", "角色已变更，请刷新。", "角色已變更，請重新整理。");
    internal static string UnknownId => Pick(
        "Unknown ID.", "Неизвестный ID.", "ID inconnu.", "ID ignoto.", "Unbekannte ID.", "ID desconocido.",
        "ID desconhecido.", "Nieznane ID.", "不明なID。", "알 수 없는 ID", "未知 ID。", "未知 ID。");
    internal static string ItemUnavailable => Pick(
        "Unavailable in this realm.", "Предмет недоступен в этом мире.", "Indisponible dans ce royaume.", "Non disponibile in questo reame.", "In diesem Reich nicht verfügbar.", "No disponible en este reino.",
        "Indisponível neste reino.", "Niedostępne w tej krainie.", "この世界では利用不可。", "이 세계에서 사용 불가", "此领域不可用。", "此領域不可用。");
    internal static string ConfirmQuest => Pick(
        "Quest item. Confirmation required.", "Для получения сюжетного предмета требуется подтверждение.", "Objet de quête. Confirmez.", "Oggetto di missione. Conferma richiesta.", "Questgegenstand. Bestätigung nötig.", "Objeto de misión. Requiere confirmación.",
        "Item de missão. Confirmação necessária.", "Przedmiot zadania. Wymaga potwierdzenia.", "クエスト品。要確認。", "퀘스트 아이템. 확인 필요", "任务物品，需要确认。", "任務物品，需要確認。");
    internal static string BatchTooLarge => Pick(
        "Not enough inventory space. Free a slot or reduce the quantity.", "В инвентаре не хватает места. Освободите ячейку или уменьшите количество.", "Libérez une place ou réduisez la quantité.", "Libera uno slot o riduci la quantità.", "Platz schaffen oder Menge senken.", "Libera espacio o reduce la cantidad.",
        "Libere espaço ou reduza a quantidade.", "Zwolnij miejsce lub zmniejsz ilość.", "空きを作るか数量を減らしてください。", "칸을 비우거나 수량을 줄이세요.", "请腾出空间或减少数量。", "請騰出空間或減少數量。");
    internal static string IncompleteInventory => Pick(
        "Incomplete data. Refresh inventory.", "Неполный снимок инвентаря. Обновите список.", "Données incomplètes. Actualisez l’inventaire.", "Dati incompleti. Aggiorna l’inventario.", "Daten unvollständig. Inventar aktualisieren.", "Datos incompletos. Actualiza el inventario.",
        "Dados incompletos. Atualize o inventário.", "Niepełne dane. Odśwież ekwipunek.", "データ不足。所持品を更新。", "데이터 부족. 가방 새로 고침 필요", "数据不完整，请刷新背包。", "資料不完整，請重新整理背包。");
    internal static string AlreadyInRealm => Pick(
        "In realm inventory", "В инвентаре мира уже", "Dans le royaume", "Nel reame", "Im Reichsinventar", "En el reino",
        "No reino", "W krainie", "世界の所持品", "세계 가방", "领域背包", "領域背包");
    internal static string ItemLimit => Pick(
        "Item limit", "Лимит предмета —", "Limite par objet", "Limite oggetto", "Gegenstandslimit", "Límite por objeto",
        "Limite do item", "Limit przedmiotu", "所持上限", "아이템 한도", "物品上限", "物品上限");
    internal static string UnsupportedRarity => Pick(
        "Rarity unavailable.", "Редкость недоступна для этой вещи.", "Rareté indisponible.", "Rarità non disponibile.", "Seltenheit nicht verfügbar.", "Rareza no disponible.",
        "Raridade indisponível.", "Rzadkość niedostępna.", "レア度を選べません。", "희귀도 선택 불가", "此稀有度不可用。", "此稀有度不可用。");
    internal static string SpawnFailed => Pick(
        "Game failed to create item.", "Игра не создала предмет.", "Échec de création de l’objet.", "Creazione oggetto fallita.", "Erstellen fehlgeschlagen.", "Error al crear objeto.",
        "Falha ao criar item.", "Nie utworzono przedmiotu.", "アイテム生成失敗。", "아이템 생성 실패", "物品生成失败。", "物品生成失敗。");
    internal static string Added => Pick(
        "Added", "Добавлено", "Ajouté", "Aggiunto", "Hinzugefügt", "Añadido",
        "Adicionado", "Dodano", "追加済み", "추가됨", "已添加", "已添加");
    internal static string InRealm => Pick(
        "In realm inventory", "В инвентаре мира", "Dans le royaume", "Nel reame", "Im Reichsinventar", "En el reino",
        "No reino", "W krainie", "世界の所持品", "세계 가방", "领域背包", "領域背包");
    internal static string InInventory => Pick(
        "In inventory", "В инвентаре", "Dans l’inventaire", "In inventario", "Im Inventar", "En inventario",
        "No inventário", "W ekwipunku", "所持数", "보유량", "背包内", "背包內");
    internal static string SpawnDisabled => Pick(
        "Spawning disabled. Check inventory and Latest.log.", "Выдача отключена. Проверьте инвентарь и Latest.log.", "Ajout désactivé. Vérifiez inventaire et Latest.log.", "Aggiunta disattivata. Controlla inventario e Latest.log.", "Hinzufügen gesperrt. Inventar und Latest.log prüfen.", "Creación bloqueada. Revisa inventario y Latest.log.",
        "Criação bloqueada. Confira inventário e Latest.log.", "Dodawanie wyłączone. Sprawdź ekwipunek i Latest.log.", "生成停止。所持品とLatest.logを確認。", "생성 중지. 가방과 Latest.log 확인", "生成已禁用，请检查背包和 Latest.log。", "生成已禁用，請檢查背包和 Latest.log。");
    internal static string ItemCheckFailed => Pick(
        "Item check failed. See Latest.log.", "Проверка предмета не удалась. Подробности в Latest.log.", "Échec de vérification. Voir Latest.log.", "Verifica oggetto fallita. Vedi Latest.log.", "Prüfung fehlgeschlagen. Siehe Latest.log.", "Error de verificación. Consulta Latest.log.",
        "Falha na verificação. Veja Latest.log.", "Błąd weryfikacji. Zobacz Latest.log.", "確認失敗。Latest.logを参照。", "아이템 확인 실패. Latest.log 참조", "物品检查失败，详见 Latest.log。", "物品檢查失敗，詳見 Latest.log。");

    // Browser
    internal static string AllItems => Pick(
        "All items", "Все предметы", "Tous les objets", "Tutti gli oggetti", "Alle Gegenstände", "Todos los objetos",
        "Todos os itens", "Wszystkie", "全アイテム", "모든 아이템", "全部物品", "全部物品");
    internal static string Owned => Pick(
        "Owned", "В наличии", "Possédés", "Posseduti", "Im Besitz", "En posesión",
        "Em posse", "Posiadane", "所持中", "보유 중", "已拥有", "已擁有");
    internal static string Spawnable => Pick(
        "Spawnable", "Для выдачи", "Ajout possible", "Ottenibili", "Erstellbar", "Disponibles",
        "Disponíveis", "Do dodania", "生成可能", "생성 가능", "可生成", "可生成");
    internal static string Stacks => Pick(
        "Stacks", "Стеки", "Piles", "Pile", "Stapel", "Pilas",
        "Pilhas", "Stosy", "スタック", "묶음", "堆叠", "堆疊");
    internal static string AllSlots => Pick(
        "All slots", "Все слоты", "Tous les emplacements", "Tutti gli slot", "Alle Plätze", "Todas las ranuras",
        "Todos os espaços", "Wszystkie miejsca", "全スロット", "모든 슬롯", "所有栏位", "所有欄位");
    internal static string InBag => Pick(
        "In bag", "В сумке", "Dans le sac", "In borsa", "In Tasche", "En la bolsa",
        "Na bolsa", "W torbie", "バッグ内", "가방 안", "背包中", "背包中");
    internal static string Pending => Pick(
        "Pending edits", "С изменениями", "Modifiés", "Modificati", "Geändert", "Con cambios",
        "Alterados", "Ze zmianami", "変更あり", "변경 있음", "待应用", "待應用");
    internal static string Editable => Pick(
        "Editable", "Можно менять", "Modifiables", "Modificabili", "Bearbeitbar", "Editables",
        "Editáveis", "Edytowalne", "編集可能", "편집 가능", "可编辑", "可編輯");
    internal static string ByName => Pick(
        "Name", "По имени", "Nom", "Nome", "Name", "Nombre",
        "Nome", "Nazwa", "名前", "이름", "名称", "名稱");
    internal static string ByType => Pick(
        "Type", "По типу", "Type", "Tipo", "Typ", "Tipo",
        "Tipo", "Typ", "種類", "유형", "类型", "類型");
    internal static string ByLimit => Pick(
        "Limit", "По лимиту", "Limite", "Limite", "Limit", "Límite",
        "Limite", "Limit", "上限", "한도", "上限", "上限");
    internal static string ByQuantity => Pick(
        "Quantity", "По количеству", "Quantité", "Quantità", "Menge", "Cantidad",
        "Quantidade", "Ilość", "数量", "수량", "数量", "數量");
    internal static string ByRarity => Pick(
        "Rarity", "По редкости", "Rareté", "Rarità", "Seltenheit", "Rareza",
        "Raridade", "Rzadkość", "レア度", "희귀도", "稀有度", "稀有度");
    internal static string ById => Pick(
        "ID", "По ID", "ID", "ID", "ID", "ID",
        "ID", "ID", "ID", "ID", "ID", "ID");
    internal static string ByOwnership => Pick(
        "Owned", "По наличию", "Possédés", "Posseduti", "Im Besitz", "En posesión",
        "Em posse", "Posiadane", "所持中", "보유 중", "已拥有", "已擁有");
    internal static string ByLevel => Pick(
        "Level", "По уровню", "Niveau", "Livello", "Stufe", "Nivel",
        "Nível", "Poziom", "レベル", "레벨", "等级", "等級");
    internal static string AllCategories => Pick(
        "All categories", "Все категории", "Toutes catégories", "Tutte le categorie", "Alle Kategorien", "Toda categoría",
        "Categorias", "Kategorie", "全カテゴリー", "모든 분류", "所有类别", "所有類別");
    internal static string AllSets => Pick(
        "All sets", "Все комплекты", "Tous les ensembles", "Tutti i set", "Alle Sets", "Todos los sets",
        "Todos os conjuntos", "Wszystkie zestawy", "全セット", "모든 세트", "全部套装", "全部套裝");
    internal static string AnyRarity => Pick(
        "Any rarity", "Любая редкость", "Toute rareté", "Ogni rarità", "Alle Seltenheiten", "Toda rareza",
        "Toda raridade", "Każda rzadkość", "全レア度", "모든 희귀도", "所有稀有度", "所有稀有度");
    internal static string AllTypes => Pick(
        "All types", "Все типы", "Tous les types", "Tutti i tipi", "Alle Typen", "Todos los tipos",
        "Todos os tipos", "Wszystkie typy", "全種類", "모든 유형", "全部类型", "全部類型");
    internal static string LoadingDescription => Pick(
        "Loading…", "Загрузка описания…", "Chargement…", "Caricamento…", "Laden…", "Cargando…",
        "Carregando…", "Ładowanie…", "読み込み中…", "불러오는 중…", "加载中…", "載入中…");
    internal static string NoDescription => Pick(
        "No description available.", "Игра не передала описание.", "Aucune description.", "Nessuna descrizione.", "Keine Beschreibung.", "Sin descripción.",
        "Sem descrição.", "Brak opisu.", "説明なし。", "설명 없음", "暂无说明。", "暫無說明。");
    internal static string Bonuses => Pick(
        "Item bonuses", "Бонусы вещи", "Bonus d’objet", "Bonus oggetto", "Boni", "Bonificaciones",
        "Bônus", "Premie", "追加効果", "아이템 보너스", "物品加成", "物品加成");
    internal static string Enchantment => Pick(
        "Enchantment", "Зачарование", "Enchantement", "Incanto", "Verzauberung", "Encantamiento",
        "Encantamento", "Zaklęcie", "エンチャント", "마법 부여", "附魔", "附魔");

    // Character editor
    internal static string LimitedValue => Pick(
        "Adjusted to available points and limits", "С учётом свободных очков и пределов игры выбрано", "Ajusté aux points et limites", "Adeguato a punti e limiti", "An Punkte und Grenzen angepasst", "Ajustado a puntos y límites",
        "Ajustado aos pontos e limites", "Dostosowano do punktów i limitów", "所持ポイントと上限に合わせて調整", "포인트 및 한도에 맞게 조정", "按可用点数和上限调整为", "按可用點數和上限調整為");
    internal static string EnterWorld => Pick(
        "Enter a realm and wait for your character.", "Для чтения характеристик войдите в мир и дождитесь появления героя.", "Entrez dans un royaume et attendez votre personnage.", "Entra in un reame e attendi il personaggio.", "Reich betreten und auf Charakter warten.", "Entra en un reino y espera a tu personaje.",
        "Entre no reino e aguarde o personagem.", "Wejdź do krainy i poczekaj na postać.", "世界に入りキャラクターの登場を待ってください。", "세계에 입장하고 캐릭터가 나타날 때까지 기다리세요.", "请进入领域并等待角色出现。", "請進入領域并等待角色出現。");
    internal static string Character => Pick(
        "CHARACTER", "ПЕРСОНАЖ", "PERSONNAGE", "PERSONAGGIO", "CHARAKTER", "PERSONAJE",
        "PERSONAGEM", "POSTAĆ", "キャラクター", "캐릭터", "角色", "角色");
    internal static string FreePoints => Pick(
        "Available points", "Свободные очки", "Points libres", "Punti liberi", "Freie Punkte", "Puntos libres",
        "Pontos livres", "Wolne punkty", "未使用ポイント", "남은 포인트", "可用点数", "可用點數");
    internal static string CurrentValues => Pick(
        "CURRENT VALUES", "ТЕКУЩИЕ ЗНАЧЕНИЯ", "VALEURS ACTUELLES", "VALORI ATTUALI", "AKTUELLE WERTE", "VALORES ACTUALES",
        "VALORES ATUAIS", "OBECNE WARTOŚCI", "現在値", "현재 값", "当前数值", "當前數值");
    internal static string ToLevel => Pick(
        "To level", "До уровня", "Vers le niveau", "Al livello", "Bis Stufe", "Hasta nivel",
        "Até o nível", "Do poziomu", "次のレベル", "다음 레벨", "下一级", "下一級");
    internal static string MaxLevel => Pick(
        "Max level", "Максимальный уровень", "Niveau maximal", "Livello massimo", "Höchststufe", "Nivel máximo",
        "Nível máximo", "Maks. poziom", "最大レベル", "최대 레벨", "最高等级", "最高等級");
    internal static string Attributes => Pick(
        "Attributes", "Характеристики", "Attributs", "Attributi", "Attribute", "Atributos",
        "Atributos", "Atrybuty", "能力値", "능력치", "属性", "屬性");
    internal static string LevelAndXp => Pick(
        "Level and XP", "Уровень и опыт", "Niveau et XP", "Livello e PE", "Stufe und EP", "Nivel y EXP",
        "Nível e XP", "Poziom i PD", "レベルと経験値", "레벨 및 경험치", "等级和经验", "等級和經驗");
    internal static string Status => Pick(
        "Status", "Состояние", "État", "Stato", "Status", "Estado",
        "Estado", "Stan", "状態", "상태", "状态", "狀態");
    internal static string Preview => Pick(
        "PREVIEW", "ПРЕДПРОСМОТР", "APERÇU", "ANTEPRIMA", "VORSCHAU", "VISTA PREVIA",
        "PRÉVIA", "PODGLĄD", "プレビュー", "미리보기", "预览", "預覽");
    internal static string ChangesDisabled => Pick(
        "Editor disabled. See Latest.log.", "Изменения отключены. Проверьте Latest.log.", "Éditeur désactivé. Voir Latest.log.", "Editor disattivato. Vedi Latest.log.", "Editor deaktiviert. Siehe Latest.log.", "Editor desactivado. Consulta Latest.log.",
        "Editor desativado. Veja Latest.log.", "Edytor wyłączony. Zobacz Latest.log.", "編集停止。Latest.logを参照。", "편집기 비활성화. Latest.log 참조", "编辑已禁用，详见 Latest.log。", "編輯已禁用，詳見 Latest.log。");
    internal static string Autosave => Pick(
        "Autosave. Cannot undo.", "Автосохранение. Отмены нет.", "Sauvegarde auto. Irréversible.", "Autosalvataggio. Irreversibile.", "Autosave. Unwiderruflich.", "Autoguardado. Irreversible.",
        "Salvamento automático. Irreversível.", "Autozapis. Nieodwracalne.", "自動保存。取消不可。", "자동 저장. 실행 취소 불가", "自动保存，无法撤销。", "自動儲存，無法復原。");
    internal static string Confirm => Pick(
        "Confirm", "Подтвердить", "Confirmer", "Conferma", "Bestätigen", "Confirmar",
        "Confirmar", "Potwierdź", "確定", "확인", "确认", "確認");
    internal static string Apply => Pick(
        "Apply", "Применить", "Appliquer", "Applica", "Anwenden", "Aplicar",
        "Aplicar", "Zastosuj", "適用", "적용", "应用", "應用");
    internal static string Cancel => Pick(
        "Cancel", "Отменить", "Annuler", "Annulla", "Abbrechen", "Cancelar",
        "Cancelar", "Anuluj", "キャンセル", "취소", "取消", "取消");
    internal static string Refunded => Pick(
        "Points refunded", "Возвращено очков", "Points rendus", "Punti restituiti", "Erstattete Punkte", "Puntos devueltos",
        "Pontos devolvidos", "Zwrócone punkty", "返還ポイント", "반환 포인트", "返还点数", "返還點數");
    internal static string ResetStats => Pick(
        "Reset allocation", "Сбросить распределение", "Réinitialiser les attributs", "Azzera distribuzione", "Verteilung zurücksetzen", "Reiniciar reparto",
        "Redefinir distribuição", "Wyzeruj przydział", "配分リセット", "분배 초기화", "重置分配", "重置分配");
    internal static string RestoreOriginal => Pick(
        "Restore original", "Вернуть исходные", "Valeurs initiales", "Valori iniziali", "Ausgangswerte", "Valores originales",
        "Valores originais", "Przywróć wartości", "元の値に戻す", "원래 값 복원", "恢复原值", "恢復原值");
    internal static string EditStatHint => Pick(
        "Click a number to type. Hold − or + to adjust gradually.", "Нажмите на число для ввода. Удерживайте «−» или «+» для плавного изменения.", "Cliquez sur un nombre pour le saisir. Maintenez − ou + pour ajuster.", "Clicca un numero per scrivere. Tieni premuto − o + per regolarlo.", "Zahl zur Eingabe anklicken. Zum Ändern − oder + halten.", "Pulsa un número para escribir. Mantén − o + para ajustarlo.",
        "Clique no número para digitar. Segure − ou + para ajustar.", "Kliknij liczbę, aby ją wpisać. Przytrzymaj − lub +, aby zmieniać.", "数値をクリックして入力。− または + 長押しで調整。", "숫자를 클릭해 입력하거나 − 또는 +를 길게 눌러 조절하세요.", "点击数字输入，长按 − 或 + 逐渐调整。", "點選數字輸入，長按 ? 或 + 逐漸調整。");
    internal static string OnlyFreePoints => Pick(
        "Respec limits unknown. Only unused points available.", "Игра не сообщила границы перераспределения. Доступны свободные очки.", "Limites inconnues. Seuls les points libres sont disponibles.", "Limiti ignoti. Puoi usare solo i punti liberi.", "Grenzen unbekannt. Nur freie Punkte verfügbar.", "Límites desconocidos. Solo puntos libres.",
        "Limites desconhecidos. Apenas pontos livres.", "Nieznane limity. Tylko wolne punkty.", "再配分上限不明。未使用ポイントのみ。", "재분배 한도 미확인. 남은 포인트만 사용 가능", "重置限制未知，仅可用剩余点数。", "重置限制未知，僅可用剩余點數。");
    internal static string SelectStat => Pick(
        "Choose an attribute. Level up to earn points.", "Выберите характеристику. Очки начисляются при повышении уровня.", "Choisissez un attribut. Gagnez des points à chaque niveau.", "Scegli un attributo. Ottieni punti salendo di livello.", "Attribut wählen. Punkte gibt es beim Stufenaufstieg.", "Elige un atributo. Sube de nivel para ganar puntos.",
        "Escolha um atributo. Suba de nível para ganhar pontos.", "Wybierz atrybut. Awans daje punkty.", "能力値を選択。レベルアップでポイントを獲得。", "능력치를 선택하세요. 레벨업 시 포인트 획득.", "选择属性，升级可获得点数。", "選擇屬性，升級可獲得點數。");
    internal static string CannotLowerLevel => Pick(
        "Cannot deduct the required attribute points.", "Нельзя списать нужное количество очков характеристик.", "Impossible de retirer les points requis.", "Impossibile sottrarre i punti necessari.", "Die nötigen Attributpunkte können nicht abgezogen werden.", "No se pueden restar los puntos necesarios.",
        "Não foi possível descontar os pontos necessários.", "Nie można odjąć wymaganych punktów cech.", "必要な能力ポイントを差し引けません。", "필요한 능력치를 차감할 수 없습니다.", "无法扣除所需的属性点。", "無法扣除所需的屬性點。");
    internal static string UnknownThresholds => Pick(
        "XP thresholds unknown.", "Не удалось подтвердить пороги опыта.", "Seuils d’XP inconnus.", "Soglie PE ignote.", "EP-Schwellen unbekannt.", "Umbrales de EXP desconocidos.",
        "Limites de XP desconhecidos.", "Nieznane progi PD.", "必要経験値不明。", "필요 경험치 미확인", "经验阈值未知。", "經驗閾值未知。");
    internal static string XpUnavailable => Pick(
        "XP editing unavailable.", "Изменение опыта недоступно.", "Modification d’XP indisponible.", "Modifica PE non disponibile.", "EP-Änderung gesperrt.", "Edición de EXP no disponible.",
        "Edição de XP indisponível.", "Zmiana PD niedostępna.", "経験値編集不可。", "경험치 편집 불가", "经验不可编辑。", "經驗不可編輯。");
    internal static string TargetLevel => Pick(
        "Target level", "Целевой уровень", "Niveau cible", "Livello obiettivo", "Zielstufe", "Nivel objetivo",
        "Nível desejado", "Poziom docelowy", "目標レベル", "목표 레벨", "目标等级", "目標等級");
    internal static string TotalXp => Pick(
        "Total XP", "Суммарный опыт", "XP totale", "PE totali", "Gesamt-EP", "EXP total",
        "XP total", "Suma PD", "合計経験値", "총 경험치", "总经验", "總經驗");
    internal static string KeepProgress => Pick(
        "Keep XP progress", "Сохранять долю опыта", "Garder la progression", "Mantieni progressi PE", "EP-Fortschritt behalten", "Mantener progreso",
        "Manter progresso", "Zachowaj postęp PD", "経験値の割合を維持", "경험치 비율 유지", "保留经验比例", "保留經驗比例");
    internal static string LowerOneLevel => Pick(
        "Lower by 1 level", "Снизить на 1 уровень", "Baisser d’un niveau", "Scendi di un livello", "Eine Stufe zurück", "Bajar un nivel",
        "Baixar um nível", "Obniż o 1 poziom", "レベルを1下げる", "레벨 1 낮추기", "降低一级", "降低一級");
    internal static string NextLevel => Pick(
        "To next level", "До следующего уровня", "Niveau suivant", "Livello successivo", "Zur nächsten Stufe", "Siguiente nivel",
        "Próximo nível", "Do następnego poziomu", "次のレベルまで", "다음 레벨까지", "升至下一级", "升至下一級");
    internal static string RangeFrom => Pick(
        "Range", "Допустимо от", "Plage", "Intervallo", "Bereich", "Rango",
        "Intervalo", "Zakres", "範囲", "범위", "范围", "範圍");
    internal static string To => Pick(
        "–", "до", "–", "–", "–", "–",
        "–", "–", "～", "~", "至", "至");
    internal static string LevelCap => Pick(
        "XP. Level cap", "опыта. Предел уровня", "XP. Niveau max.", "PE. Livello max", "EP. Höchststufe", "EXP. Nivel máx.",
        "XP. Nível máx.", "PD. Maks. poziom", "経験値。上限レベル", "경험치. 최대 레벨", "经验。等级上限", "經驗。等級上限");
    internal static string PerLevel => Pick(
        "Points per level", "Очков за уровень", "Points par niveau", "Punti per livello", "Punkte pro Stufe", "Puntos por nivel",
        "Pontos por nível", "Punkty na poziom", "レベル毎のポイント", "레벨당 포인트", "每级点数", "每級點數");
    internal static string RestedXp => Pick(
        "Rested XP", "Опыт отдыха", "XP de repos", "PE riposo", "Erholungs-EP", "EXP de descanso",
        "XP de descanso", "PD odpoczynku", "休息経験値", "휴식 경험치", "休息经验", "休息經驗");
    internal static string ResetLevelXp => Pick(
        "Reset XP for this level", "Обнулить опыт уровня", "Réinitialiser l’XP du niveau", "Azzera PE del livello", "Stufen-EP zurücksetzen", "Reiniciar EXP del nivel",
        "Zerar XP do nível", "Wyzeruj PD poziomu", "レベル内の経験値をリセット", "현재 레벨 경험치 초기화", "清零本级经验", "清零本級經驗");
    internal static string ResetProgress => Pick(
        "Reset to level 1 · 0 XP", "Сбросить до уровня 1 · 0 XP", "Revenir au niveau 1 · 0 XP", "Torna al livello 1 · 0 PE", "Zurück auf Stufe 1 · 0 EP", "Volver al nivel 1 · 0 EXP",
        "Voltar ao nível 1 · 0 XP", "Wróć do poziomu 1 · 0 PD", "レベル1に戻す · 経験値0", "1레벨로 초기화 · 경험치 0", "重置为1级 · 0经验", "重設為1級 · 0經驗");
    internal static string ProgressHint => Pick(
        "Click a number to enter a level or total XP. Resetting level XP keeps the selected level.", "Нажмите на число, чтобы ввести уровень или суммарный опыт. Обнуление опыта уровня сохраняет выбранный уровень.", "Cliquez pour saisir un niveau ou l’XP totale. Remettre l’XP du niveau à zéro conserve le niveau choisi.", "Clicca per inserire il livello o i PE totali. Azzerare i PE del livello mantiene il livello scelto.", "Zahl anklicken, um Stufe oder Gesamt-EP einzugeben. Beim Zurücksetzen der Stufen-EP bleibt die gewählte Stufe erhalten.", "Pulsa un número para introducir el nivel o la EXP total. Reiniciar la EXP del nivel mantiene el nivel elegido.",
        "Clique no número para inserir o nível ou a XP total. Zerar a XP do nível mantém o nível escolhido.", "Kliknij liczbę, aby wpisać poziom lub sumę PD. Wyzerowanie PD poziomu zachowuje wybrany poziom.", "数値をクリックしてレベルまたは合計経験値を入力します。レベル内の経験値をリセットしても選択したレベルは変わりません。", "숫자를 눌러 레벨이나 총 경험치를 입력하세요. 레벨 경험치만 초기화하면 선택한 레벨이 유지됩니다.", "点击数字输入等级或总经验。清零本级经验会保留所选等级。", "點選數字輸入等級或總經驗。清零本級經驗會保留所選等級。");
    internal static string LowerLevelHint => Pick(
        "Free points are deducted first, then allocated points proportionally.", "Сначала списываются свободные очки, затем пропорционально уменьшаются вложенные.", "Les points libres sont retirés en premier, puis les points investis au prorata.", "Prima si sottraggono i punti liberi, poi quelli assegnati in proporzione.", "Erst werden freie Punkte abgezogen, dann verteilte Punkte anteilig.", "Primero se restan los puntos libres y luego los asignados en proporción.",
        "Primeiro saem os pontos livres, depois os distribuídos em proporção.", "Najpierw ubywa wolnych punktów, potem proporcjonalnie przydzielonych.", "未使用ポイントから引き、足りない分は割り振った割合で引きます。", "미사용 포인트부터 차감하고 부족분은 배분 비율에 따라 차감합니다.", "先扣除可用点数，不足部分按分配比例扣除。", "先扣除可用點數，不足部分按分配比例扣除。");
    internal static string ProgressReverted => Pick(
        "Level change failed. Original values restored.", "Не удалось изменить уровень. Исходные значения восстановлены.", "Échec du changement de niveau. Valeurs rétablies.", "Cambio di livello fallito. Valori ripristinati.", "Stufenänderung fehlgeschlagen. Werte wiederhergestellt.", "Error al cambiar el nivel. Valores restaurados.",
        "Falha ao mudar de nível. Valores restaurados.", "Zmiana poziomu nieudana. Przywrócono wartości.", "レベル変更に失敗し、元の値に戻しました。", "레벨 변경에 실패하여 원래 값으로 복원했습니다.", "等级修改失败，已恢复原值。", "等級修改失敗，已還原原值。");
    internal static string CheckProgress => Pick(
        "Check level or total XP.", "Проверьте введённый уровень или суммарный опыт.", "Vérifiez niveau et XP totale.", "Controlla livello e PE totali.", "Stufe und Gesamt-EP prüfen.", "Revisa nivel y EXP total.",
        "Confira nível e XP total.", "Sprawdź poziom i sumę PD.", "レベルと合計経験値を確認。", "레벨과 총 경험치 확인", "请检查等级和总经验。", "請檢查等級和總經驗。");
    internal static string TotalExperience => Pick(
        "Total XP", "Общий опыт", "XP totale", "PE totali", "Gesamt-EP", "EXP total",
        "XP total", "Suma PD", "合計経験値", "총 경험치", "总经验", "總經驗");
    internal static string LevelXp => Pick(
        "Level XP", "Опыт на уровне", "XP du niveau", "PE del livello", "Stufen-EP", "EXP del nivel",
        "XP do nível", "PD poziomu", "レベル内経験値", "레벨 경험치", "当前等级经验", "當前等級經驗");
    internal static string XpHint => Pick(
        "Uses game thresholds. The XP multiplier does not apply.", "Используются пороги игры. Множитель опыта из правил игры к правке не применяется.", "Seuils du jeu. Multiplicateur d’XP ignoré.", "Soglie del gioco. Moltiplicatore PE escluso.", "Spielschwellen ohne EP-Multiplikator.", "Usa umbrales del juego sin multiplicador de EXP.",
        "Usa limites do jogo sem multiplicador de XP.", "Progi gry bez mnożnika PD.", "ゲームの基準値を使用。経験値倍率は無効。", "게임 기준 적용. 경험치 배율 제외", "采用游戏阈值，不受经验倍率影响。", "采用遊戲閾值，不受經驗倍率影響。");
    internal static string BaseAndFinal => Pick(
        "Base and final values", "Базовые и итоговые значения", "Valeurs de base et finales", "Valori base e finali", "Basis- und Endwerte", "Valores base y finales",
        "Valores base e finais", "Wartości bazowe i końcowe", "基本値と最終値", "기본 및 최종 값", "基础和最终数值", "基礎和最終數值");
    internal static string LiveStats => Pick(
        "Live values include active modifiers.", "Итог включает действующие модификаторы игры. Данные обновляются вместе с персонажем.", "Les valeurs actuelles incluent les modificateurs actifs.", "I valori attuali includono i modificatori attivi.", "Aktuelle Werte enthalten aktive Modifikatoren.", "Los valores incluyen los modificadores activos.",
        "Os valores incluem modificadores ativos.", "Bieżące wartości zawierają aktywne modyfikatory.", "現在値は有効な補正を含みます。", "현재 값은 활성 보정을 포함합니다.", "实时数值包含当前生效的修正。", "實時數值包含當前生效的修正。");
    internal static string IncludeFocus => Pick(
        "Include focus", "Включить фокус", "Inclure la concentration", "Includi focus", "Fokus einbeziehen", "Incluir enfoque",
        "Incluir foco", "Uwzględnij skupienie", "集中力も回復", "집중력 포함", "包含专注", "包含專注");
    internal static string PrepareRestore => Pick(
        "Prepare recovery", "Подготовить восстановление", "Préparer la récupération", "Prepara recupero", "Erholung vorbereiten", "Preparar recuperación",
        "Preparar recuperação", "Przygotuj odnowę", "回復を準備", "회복 준비", "准备恢复", "準備恢復");
    internal static string RestoreHint => Pick(
        "Living characters only. The game sets the maximums.", "Восстановление доступно живому персонажу. Максимальные значения определяет игра.", "Personnage vivant uniquement. Limites fixées par le jeu.", "Solo personaggi vivi. Massimi stabiliti dal gioco.", "Nur für lebende Charaktere. Das Spiel bestimmt die Maxima.", "Solo personajes vivos. El juego fija los máximos.",
        "Só para personagens vivos. O jogo define os limites.", "Tylko żywe postacie. Limity określa gra.", "生存中のみ。上限はゲーム準拠。", "살아 있을 때만 가능. 게임 최대치 적용", "仅限存活角色，上限由游戏决定。", "僅限存活角色，上限由遊戲決定。");
    internal static string ConfirmRestore => Pick(
        "Confirm recovery.", "Подтвердите восстановление текущих ресурсов.", "Confirmez la récupération.", "Conferma il recupero.", "Erholung bestätigen.", "Confirma la recuperación.",
        "Confirme a recuperação.", "Potwierdź odnowę.", "回復を確定してください。", "회복을 확인하세요.", "请确认恢复。", "請確認恢復。");
    internal static string AlreadyFull => Pick(
        "Already full or unable to restore.", "Шкалы заполнены или восстановление недоступно.", "Jauges pleines ou récupération impossible.", "Barre piene o ripristino non disponibile.", "Bereits voll oder Wiederherstellung gesperrt.", "Barras llenas o recuperación no disponible.",
        "Barras cheias ou recuperação indisponível.", "Paski pełne lub odnowa niedostępna.", "最大値または回復不可。", "이미 가득 찼거나 회복 불가", "已满或无法恢复。", "已滿或無法恢復。");

    // Navigation
    internal static string SpawnItem => Pick(
        "Spawn Item", "Выдать предмет", "Obtenir un objet", "Crea oggetto", "Item erstellen", "Crear objeto",
        "Criar item", "Dodaj przedmiot", "アイテム生成", "아이템 생성", "生成物品", "生成物品");
    internal static string ItemEditor => Pick(
        "Item Editor", "Редактор вещей", "Éditeur d’objet", "Modifica oggetto", "Item-Editor", "Editar objeto",
        "Editar item", "Edytor przedmiotów", "アイテム編集", "아이템 편집", "物品编辑", "物品編輯");
    internal static string CharacterEditor => Pick(
        "Character Editor", "Редактор героя", "Personnage", "Modifica personaggio", "Charaktereditor", "Editar personaje",
        "Editar personagem", "Edytor postaci", "キャラクター編集", "캐릭터 편집", "角色编辑", "角色編輯");
    internal static string GameRules => Pick(
        "Game Rules", "Правила игры", "Règles du jeu", "Regole di gioco", "Spielregeln", "Reglas de juego",
        "Regras do jogo", "Zasady gry", "ゲームルール", "게임 규칙", "游戏规则", "遊戲規則");
    internal static string Inventory => Pick(
        "Inventory", "Инвентарь", "Inventaire", "Inventario", "Inventar", "Inventario",
        "Inventário", "Ekwipunek", "所持品", "가방", "背包", "背包");
    internal static string Settings => Pick(
        "Settings", "Настройки", "Paramètres", "Impostazioni", "Einstellungen", "Ajustes",
        "Configurações", "Ustawienia", "設定", "설정", "设置", "設定");
    internal static string SaveFailed => Pick(
        "Settings not saved. See Latest.log.", "Не удалось сохранить настройки. Проверьте Latest.log.", "Paramètres non enregistrés. Voir Latest.log.", "Impostazioni non salvate. Vedi Latest.log.", "Nicht gespeichert. Siehe Latest.log.", "Ajustes sin guardar. Consulta Latest.log.",
        "Configurações não salvas. Veja Latest.log.", "Nie zapisano ustawień. Zobacz Latest.log.", "設定保存失敗。Latest.logを参照。", "설정 저장 실패. Latest.log 참조", "设置未保存，详见 Latest.log。", "設定未儲存，詳見 Latest.log。");
    internal static string ReadPaused => Pick(
        "Read paused. Retrying in 5 s. See Latest.log.", "Чтение приостановлено. Повтор через 5 секунд. Подробности в Latest.log.", "Lecture suspendue. Nouvel essai dans 5 s. Voir Latest.log.", "Lettura sospesa. Riprovo tra 5 s. Vedi Latest.log.", "Lesen pausiert. Neuer Versuch in 5 s. Siehe Latest.log.", "Lectura pausada. Reintento en 5 s. Consulta Latest.log.",
        "Leitura pausada. Nova tentativa em 5 s. Veja Latest.log.", "Odczyt wstrzymany. Ponowienie za 5 s. Zobacz Latest.log.", "読み込み停止。5秒後再試行。Latest.logを参照。", "읽기 중지. 5초 후 재시도. Latest.log 참조", "读取暂停，5 秒后重试。详见 Latest.log。", "讀取暫停，5 秒后重試。詳見 Latest.log。");
    internal static string Awaiting => Pick(
        "Waiting for game confirmation…", "Ожидание подтверждения игры…", "Attente de confirmation du jeu…", "Attesa conferma del gioco…", "Warte auf Bestätigung des Spiels…", "Esperando confirmación del juego…",
        "Aguardando confirmação do jogo…", "Oczekiwanie na potwierdzenie gry…", "ゲームの確認待ち…", "게임 확인 대기 중…", "等待游戏确认…", "等待遊戲確認…");
    internal static string SafeMode => Pick(
        "Safe mode", "Безопасный режим", "Mode sécurisé", "Modalità sicura", "Sicherer Modus", "Modo seguro",
        "Modo seguro", "Tryb bezpieczny", "セーフモード", "안전 모드", "安全模式", "安全模式");
    internal static string ReadOnly => Pick(
        "Read only", "Только чтение", "Lecture seule", "Sola lettura", "Schreibgeschützt", "Solo lectura",
        "Somente leitura", "Tylko odczyt", "読み取り専用", "읽기 전용", "只读", "只讀");
    internal static string Solo => Pick(
        "Single-player", "Одиночная игра", "Solo", "Giocatore singolo", "Einzelspieler", "Un jugador",
        "Um jogador", "Gra solo", "ソロプレイ", "싱글 플레이", "单人游戏", "單人遊戲");
    internal static string Unsaved => Pick(
        "Unsaved changes", "Несохранённые изменения", "Modifications en attente", "Modifiche non salvate", "Ungespeicherte Änderungen", "Cambios sin guardar",
        "Alterações não salvas", "Niezapisane zmiany", "未保存の変更", "저장하지 않은 변경", "未保存的更改", "未儲存的更改");
    internal static string CancelBinding => Pick(
        "Cancel binding", "Отменить назначение", "Annuler l’affectation", "Annulla assegnazione", "Zuweisung abbrechen", "Cancelar asignación",
        "Cancelar atribuição", "Anuluj przypisanie", "割り当てを取消", "지정 취소", "取消绑定", "取消綁定");
    internal static string CloseMenu => Pick(
        "Close menu", "Закрыть меню", "Fermer le menu", "Chiudi menu", "Menü schließen", "Cerrar menú",
        "Fechar menu", "Zamknij menu", "メニューを閉じる", "메뉴 닫기", "关闭菜单", "關閉選單");
    internal static string ApplyOrCancel => Pick(
        "Apply or cancel changes first.", "Сначала примените изменения или нажмите «Отменить».", "Appliquez ou annulez les modifications.", "Prima applica o annulla le modifiche.", "Erst anwenden oder abbrechen.", "Primero aplica o cancela los cambios.",
        "Primeiro aplique ou cancele as alterações.", "Najpierw zastosuj lub anuluj zmiany.", "先に変更を適用またはキャンセル。", "먼저 변경을 적용하거나 취소하세요.", "请先应用或取消更改。", "請先應用或取消更改。");

    // Enchantments and filters
    internal static string CheckEffects => Pick(
        "Check free slots and duplicate effects.", "Не удалось добавить правку. Проверьте свободные места и повторяющиеся эффекты.", "Vérifiez les places libres et doublons.", "Controlla slot liberi ed effetti doppi.", "Freie Plätze und doppelte Effekte prüfen.", "Revisa ranuras y efectos duplicados.",
        "Confira espaços e efeitos repetidos.", "Sprawdź miejsca i powtórzone efekty.", "空きと効果の重複を確認。", "빈칸과 중복 효과 확인", "请检查空位和重复效果。", "請檢查空位和重復效果。");
    internal static string Changes => Pick(
        "Changes", "Изменений", "Modifications", "Modifiche", "Änderungen", "Cambios",
        "Alterações", "Zmiany", "変更", "변경", "更改", "更改");
    internal static string LastChange => Pick(
        "Latest", "Последнее", "Dernière", "Ultima", "Zuletzt", "Último",
        "Última", "Ostatnia", "直近", "최근", "最近", "最近");
    internal static string Remove => Pick(
        "Remove", "Удалить", "Retirer", "Rimuovi", "Entfernen", "Quitar",
        "Remover", "Usuń", "削除", "제거", "移除", "移除");
    internal static string Boost => Pick(
        "Boost", "Усилить", "Renforcer", "Potenzia", "Verstärken", "Mejorar",
        "Melhorar", "Wzmocnij", "強化", "강화", "强化", "強化");
    internal static string SublimeEmber => Pick(
        "Sublime Ember", "Искра возвышения", "Braise sublime", "Brace sublime", "Erhabene Glut", "Ascua sublime",
        "Brasa sublime", "Żar wyniesienia", "昇華の残り火", "승화의 불씨", "升华余烬", "昇華餘燼");
    internal static string Exaltation => Pick(
        "Exaltation", "Возвышение", "Exaltation", "Esaltazione", "Erhöhung", "Exaltación",
        "Exaltação", "Wyniesienie", "昇華", "승화", "升华", "昇華");
    internal static string ExaltsLeft => Pick(
        "Exaltations left on this item", "Осталось возвышений на вещи", "Exaltations restantes sur cet objet",
        "Esaltazioni rimaste sull’oggetto", "Verbleibende Erhöhungen", "Exaltaciones restantes del objeto",
        "Exaltações restantes no item", "Pozostałe wyniesienia przedmiotu", "この装備の残り昇華回数", "이 장비의 남은 승화 횟수", "装备剩余升华次数", "裝備剩餘昇華次數");
    internal static string CannotExalt => Pick(
        "Exaltation unavailable", "Возвышение недоступно", "Exaltation indisponible", "Esaltazione non disponibile",
        "Erhöhung nicht verfügbar", "Exaltación no disponible", "Exaltação indisponível", "Wyniesienie niedostępne",
        "昇華できません", "승화 불가", "无法升华", "無法昇華");
    internal static string ExaltLimit => Pick(
        "This item is fully exalted.", "Вещь достигла предела возвышения.", "Cet objet est au maximum d’exaltation.",
        "Esaltazione massima raggiunta.", "Maximale Erhöhung erreicht.", "Se alcanzó la exaltación máxima.",
        "Exaltação máxima atingida.", "Osiągnięto limit wyniesień.", "昇華回数が上限です。", "승화 횟수가 최대입니다.", "已达到升华上限。", "已達到昇華上限。");
    internal static string ExaltLocked => Pick(
        "Exaltation locks the enchantment set and rarity.", "После возвышения нельзя менять набор чар и редкость.",
        "L’exaltation verrouille les enchantements et la rareté.", "L’esaltazione blocca incantesimi e rarità.",
        "Nach der Erhöhung sind Verzauberungen und Seltenheit gesperrt.", "La exaltación bloquea los encantamientos y la rareza.",
        "A exaltação bloqueia encantamentos e raridade.", "Wyniesienie blokuje zestaw zaklęć i rzadkość.",
        "昇華後はエンチャントの構成とレア度を変更できません。", "승화 후에는 마법 부여 구성과 희귀도를 변경할 수 없습니다.",
        "升华后无法更改附魔组合和稀有度。", "昇華後無法變更附魔組合和稀有度。");
    internal static string RedistributeExalt => Pick(
        "Use − to remove an exaltation and + to assign it elsewhere. No ember is returned.",
        "«−» снимает возвышение, «+» даёт его другому бонусу. Искра в сумку не возвращается.",
        "Retirez un niveau avec − et réattribuez-le avec +. Aucune braise rendue.",
        "Usa − per togliere un livello e + per riassegnarlo. Non ricevi braci.",
        "Mit − eine Erhöhung entfernen und mit + neu vergeben. Keine Glut zurück.",
        "Usa − para quitar una exaltación y + para reasignarla. No se devuelven ascuas.",
        "Use − para remover uma exaltação e + para redistribuir. Nenhuma brasa é devolvida.",
        "Użyj −, aby cofnąć wyniesienie, a +, aby przenieść je na inną premię. Żar nie wraca.",
        "−で昇華を解除し、＋で別の効果に割り当てます。残り火は戻りません。",
        "−로 승화를 제거하고 +로 다른 효과에 적용하세요. 불씨는 반환되지 않습니다.",
        "按 − 移除一次升华，按 + 分配给其他加成。不会返还余烬。", "按 − 移除一次昇華，按 + 分配給其他加成。不會返還餘燼。");
    internal static string ExaltHint => Pick(
        "Choose bonuses with +. No ember is spent. Exalting locks enchantment replacement.",
        "Нажмите «+» у бонуса. Искра не тратится. После возвышения заменить чары нельзя.",
        "Choisissez avec +. Aucune braise dépensée. L’exaltation bloque le remplacement des enchantements.",
        "Scegli con +. Non consumi braci. Dopo l’esaltazione non puoi sostituire gli incantesimi.",
        "Mit + wählen. Verbraucht keine Glut. Nach der Erhöhung ist kein Verzauberungswechsel möglich.",
        "Elige con +. No gastas ascuas. Tras la exaltación no podrás cambiar encantamientos.",
        "Escolha com +. Não gasta brasas. Após exaltar, não poderá trocar encantamentos.",
        "Wybierz premię przyciskiem +. Nie zużywasz żaru. Po wyniesieniu nie można zmienić zaklęć.",
        "＋で選択。残り火は消費しません。昇華後はエンチャントを交換できません。",
        "+로 선택하세요. 불씨는 소모되지 않습니다. 승화 후에는 마법 부여를 교체할 수 없습니다.",
        "按 + 选择加成。不消耗余烬。升华后无法更换附魔。", "按 + 選擇加成。不消耗餘燼。昇華後無法更換附魔。");
    internal static string PendingChanges => Pick(
        "CHANGES", "ИЗМЕНЕНИЯ", "MODIFICATIONS", "MODIFICHE", "ÄNDERUNGEN", "CAMBIOS",
        "ALTERAÇÕES", "ZMIANY", "変更内容", "변경 사항", "更改", "更改");
    internal static string CheckList => Pick(
        "Review changes on the right.", "Проверьте список справа.", "Vérifiez les modifications à droite.", "Controlla le modifiche a destra.", "Änderungen rechts prüfen.", "Revisa los cambios a la derecha.",
        "Confira as alterações à direita.", "Sprawdź zmiany po prawej.", "右の変更内容を確認。", "오른쪽 변경 사항 확인", "查看右侧更改。", "查看右側更改。");
    internal static string SearchEffect => Pick(
        "Search effect or ID", "Поиск по эффекту или ID", "Chercher par effet ou ID", "Cerca effetto o ID", "Effekt oder ID suchen", "Buscar efecto o ID",
        "Buscar efeito ou ID", "Szukaj efektu lub ID", "効果またはIDで検索", "효과 또는 ID 검색", "搜索效果或 ID", "搜尋效果或 ID");
    internal static string Back => Pick(
        "Back", "Назад", "Retour", "Indietro", "Zurück", "Atrás",
        "Voltar", "Wstecz", "戻る", "뒤로", "返回", "返回");
    internal static string Traits => Pick(
        "Traits", "Особенности", "Traits", "Tratti", "Merkmale", "Rasgos",
        "Traços", "Cechy", "特性", "특성", "特性", "特性");
    internal static string Adding => Pick(
        "Adding", "Добавление", "Ajout", "Aggiunta", "Hinzufügen", "Añadir",
        "Adicionar", "Dodawanie", "追加", "추가", "添加", "添加");
    internal static string Replacing => Pick(
        "Replace", "Замена", "Remplacer", "Sostituisci", "Ersetzen", "Sustituir",
        "Substituir", "Zamień", "置換", "교체", "替换", "替換");
    internal static string Found => Pick(
        "Found", "Найдено", "Résultats", "Trovati", "Treffer", "Hallados",
        "Achados", "Wyniki", "件数", "검색", "找到", "找到");
    internal static string LoadingCount => Pick(
        "Loading", "Загрузка", "Chargement", "Caricamento", "Laden", "Cargando",
        "Carregando", "Ładowanie", "読み込み中", "로딩 중", "加载中", "載入中");
    internal static string NoEffects => Pick(
        "No effects. Check search, rarity and item limits.", "Нет доступных эффектов. Проверьте запрос, редкость и ограничения вещи.", "Aucun effet. Vérifiez recherche, rareté et restrictions.", "Nessun effetto. Controlla ricerca, rarità e limiti.", "Keine Effekte. Suche, Seltenheit und Grenzen prüfen.", "Sin efectos. Revisa búsqueda, rareza y límites.",
        "Sem efeitos. Confira busca, raridade e limites.", "Brak efektów. Sprawdź wyszukiwanie, rzadkość i limity.", "効果なし。検索条件、レア度、制限を確認。", "효과 없음. 검색어와 희귀도, 제한 확인", "无可用效果，请检查搜索词、稀有度和物品限制。", "無可用效果，請檢查搜尋詞、稀有度和物品限制。");
    internal static string StageOnSelection => Pick(
        "Select to stage change", "Выбор добавит правку", "Choisir pour préparer", "Seleziona per preparare", "Auswahl vormerken", "Elige para preparar",
        "Selecione para preparar", "Wybierz, by dodać zmianę", "選択すると変更に追加", "선택 시 변경 목록에 추가", "选择后加入待应用列表", "選擇后加入待應用列表");
    internal static string CheckChanges => Pick(
        "Review changes on the right.", "Проверьте список правок справа.", "Vérifiez les modifications à droite.", "Controlla le modifiche a destra.", "Änderungen rechts prüfen.", "Revisa los cambios a la derecha.",
        "Confira as alterações à direita.", "Sprawdź zmiany po prawej.", "右の変更内容を確認。", "오른쪽 변경 사항 확인", "查看右侧更改。", "查看右側更改。");
    internal static string Quality => Pick(
        "Quality", "Качество", "Qualité", "Qualità", "Qualität", "Calidad",
        "Qualidade", "Jakość", "品質", "품질", "品质", "品質");
    internal static string ItemTrait => Pick(
        "ITEM TRAIT", "ОСОБЕННОСТЬ ПРЕДМЕТА", "TRAIT DE L’OBJET", "TRATTO OGGETTO", "MERKMAL", "RASGO DEL OBJETO",
        "TRAÇO DO ITEM", "CECHA PRZEDMIOTU", "アイテム特性", "아이템 특성", "物品特性", "物品特性");
    internal static string ChosenTrait => Pick(
        "SELECTED TRAIT", "ВЫБРАННАЯ ОСОБЕННОСТЬ", "TRAIT CHOISI", "TRATTO SCELTO", "GEWÄHLTES MERKMAL", "RASGO ELEGIDO",
        "TRAÇO ESCOLHIDO", "WYBRANA CECHA", "選択した特性", "선택한 특성", "所选特性", "所選特性");
    internal static string GoldQualityHint => Pick(
        "Adjust quality to change strength. The original effect stays.", "Качество меняет силу. Сам золотой эффект сохранится.", "La qualité ajuste la puissance. L’effet d’origine reste.", "La qualità regola la potenza. L’effetto originale resta.", "Qualität bestimmt die Stärke. Der Effekt bleibt erhalten.", "La calidad ajusta la potencia. El efecto original se conserva.",
        "A qualidade ajusta a potência. O efeito original permanece.", "Jakość reguluje siłę. Oryginalny efekt pozostaje.", "品質で強さを調整します。元の効果は維持されます。", "품질로 강도를 조절합니다. 원래 효과는 유지됩니다.", "调整品质可改变强度，原有效果保留。", "調整品質可改變強度，原有效果保留。");
    internal static string FixedGoldEffect => Pick(
        "No adjustable quality scale for this effect.", "Для этого эффекта не удалось определить шкалу качества.", "Aucune échelle de qualité disponible.", "Scala di qualità non disponibile.", "Keine Qualitätsskala verfügbar.", "Escala de calidad no disponible.",
        "Escala de qualidade indisponível.", "Brak skali jakości dla tego efektu.", "この効果の品質範囲は不明です。", "이 효과의 품질 범위를 확인할 수 없습니다.", "无法确定该效果的品质范围。", "無法確定此效果的品質範圍。");
    internal static string PickTrait => Pick(
        "Choose trait", "Выбрать особенность", "Choisir un trait", "Scegli tratto", "Merkmal wählen", "Elegir rasgo",
        "Escolher traço", "Wybierz cechę", "特性を選択", "특성 선택", "选择特性", "選擇特性");
    internal static string Effects => Pick(
        "Effects", "Эффекты", "Effets", "Effetti", "Effekte", "Efectos",
        "Efeitos", "Efekty", "効果", "효과", "效果", "效果");
    internal static string Page => Pick(
        "Page", "Страница", "Page", "Pagina", "Seite", "Página",
        "Página", "Strona", "ページ", "페이지", "页", "頁");
    internal static string ViewOnly => Pick(
        "View only", "Только просмотр", "Consultation", "Sola lettura", "Nur Ansicht", "Solo lectura",
        "Só leitura", "Tylko podgląd", "閲覧のみ", "보기 전용", "仅查看", "僅查看");
    internal static string AddEffect => Pick(
        "Add effect", "Добавить эффект", "Ajouter un effet", "Aggiungi effetto", "Effekt hinzufügen", "Añadir efecto",
        "Adicionar efeito", "Dodaj efekt", "効果を追加", "효과 추가", "添加效果", "添加效果");
    internal static string NoFixedEffects => Pick(
        "No fixed enchantments.", "Нет фиксированных зачарований.", "Aucun enchantement fixe.", "Nessun incantamento fisso.", "Keine festen Verzauberungen.", "Sin encantamientos fijos.",
        "Sem encantamentos fixos.", "Brak stałych zaklęć.", "固定のエンチャントはありません。", "고정 마법 부여가 없습니다.", "无固定附魔。", "無固定附魔。");
    internal static string NoSeparateEffects => Pick(
        "No separate enchantments reported.", "Игра не вернула отдельных зачарований для этой вещи.", "Aucun enchantement distinct.", "Nessun incanto separato.", "Keine einzelnen Verzauberungen.", "Sin encantamientos separados.",
        "Sem encantamentos separados.", "Brak osobnych zaklęć.", "個別のエンチャントなし。", "개별 마법 부여 없음", "未获取到单独附魔。", "未獲取到單獨附魔。");
    internal static string CompatibleEffect => Pick(
        "Choose a compatible effect.", "Выберите совместимый эффект.", "Choisissez un effet compatible.", "Scegli un effetto compatibile.", "Passenden Effekt wählen.", "Elige un efecto compatible.",
        "Escolha um efeito compatível.", "Wybierz zgodny efekt.", "対応する効果を選択。", "호환 효과 선택", "选择兼容效果。", "選擇兼容效果。");
    internal static string CheckRarity => Pick(
        "No enchantments. Check rarity.", "Нет доступных зачарований. Проверьте редкость предмета.", "Aucun enchantement. Vérifiez la rareté.", "Nessun incanto. Controlla la rarità.", "Keine Verzauberung. Seltenheit prüfen.", "Sin encantamientos. Revisa la rareza.",
        "Sem encantamentos. Confira a raridade.", "Brak zaklęć. Sprawdź rzadkość.", "エンチャントなし。レア度を確認。", "마법 부여 없음. 희귀도 확인", "没有附魔，请检查稀有度。", "沒有附魔，請檢查稀有度。");
    internal static string Protected => Pick(
        "Protected", "Защищено", "Protégé", "Protetto", "Geschützt", "Protegido",
        "Protegido", "Chronione", "保護", "보호됨", "受保护", "受保護");
    internal static string UniqueEnchantment => Pick(
        "Unique enchantment", "Уникальное зачарование", "Enchantement unique", "Incanto unico", "Einzigartige Verzauberung", "Encantamiento único",
        "Encantamento único", "Unikatowe zaklęcie", "固有エンチャント", "고유 마법 부여", "独特附魔", "獨特附魔");
    internal static string Drawback => Pick(
        "Required drawback", "Обязательный недостаток", "Malus obligatoire", "Penalità obbligatoria", "Pflichtnachteil", "Penalización obligatoria",
        "Penalidade obrigatória", "Wymagana wada", "必須のデメリット", "필수 페널티", "必需负面效果", "必需負面效果");
    internal static string Select => Pick(
        "Select", "Выбрать", "Choisir", "Scegli", "Wählen", "Elegir",
        "Escolher", "Wybierz", "選択", "선택", "选择", "選擇");
    internal static string UndoBoost => Pick(
        "Undo boost", "Вернуть усиление", "Annuler le renfort", "Annulla potenziamento", "Verstärkung zurück", "Deshacer mejora",
        "Desfazer melhoria", "Cofnij wzmocnienie", "強化を戻す", "강화 취소", "撤销强化", "復原強化");
    internal static string Categories => Pick(
        "Categories", "Категории", "Catégories", "Categorie", "Kategorien", "Categorías",
        "Categorias", "Kategorie", "カテゴリー", "분류", "类别", "類別");
    internal static string BackToItems => Pick(
        "Back to items", "К предметам", "Aux objets", "Agli oggetti", "Zu Gegenständen", "A objetos",
        "Ver itens", "Do przedmiotów", "アイテムへ", "아이템으로", "返回物品", "返回物品");
    internal static string Sets => Pick(
        "Sets", "Комплекты", "Ensembles", "Set", "Sets", "Conjuntos",
        "Conjuntos", "Zestawy", "セット", "세트", "套装", "套裝");
    internal static string ArmorSets => Pick(
        "Armor sets", "Комплекты брони", "Ensembles d’armure", "Set armatura", "Rüstungssets", "Sets de armadura",
        "Conjuntos de armadura", "Zestawy zbroi", "防具セット", "방어구 세트", "护甲套装", "護甲套裝");
    internal static string Rarity => Pick(
        "Rarity", "Редкость", "Rareté", "Rarità", "Seltenheit", "Rareza",
        "Raridade", "Rzadkość", "レア度", "희귀도", "稀有度", "稀有度");
    internal static string List => Pick(
        "List", "Список", "Liste", "Elenco", "Liste", "Lista",
        "Lista", "Lista", "リスト", "목록", "列表", "列表");
    internal static string Grid => Pick(
        "Grid", "Сетка", "Grille", "Griglia", "Raster", "Cuadrícula",
        "Grade", "Siatka", "グリッド", "격자", "网格", "網格");
    internal static string SelectedEffect => Pick(
        "EFFECT ON SELECTED ITEM", "ЭФФЕКТ ДЛЯ ВЫБРАННОЙ ВЕЩИ", "EFFET SUR L’OBJET CHOISI", "EFFETTO SULL’OGGETTO", "EFFEKT AUF AUSWAHL", "EFECTO EN OBJETO ELEGIDO",
        "EFEITO NO ITEM ESCOLHIDO", "EFEKT NA PRZEDMIOCIE", "選択中のアイテムへの効果", "선택한 아이템 효과", "所选物品的效果", "所選物品的效果");

    // Equipment editor
    internal static string CommonItem => Pick(
        "Common", "Обычный", "Ordinaire", "Comune", "Gewöhnlich", "Común",
        "Comum", "Zwykłe", "通常", "일반", "普通", "普通");
    internal static string MagicalItem => Pick(
        "Magical", "Магический", "Magique", "Magico", "Magisch", "Mágico",
        "Mágico", "Magiczne", "魔法", "마법", "魔法", "魔法");
    internal static string CursedItem => Pick(
        "Cursed", "Проклятый", "Maudit", "Maledetto", "Verflucht", "Maldito",
        "Amaldiçoado", "Przeklęte", "呪い", "저주", "诅咒", "詛咒");
    internal static string ItemSwitched => Pick(
        "Item switched. Previous edits cancelled.", "Выбрана другая вещь. Предыдущие изменения отменены.", "Nouvel objet. Modifications annulées.", "Altro oggetto. Modifiche annullate.", "Auswahl geändert. Änderungen verworfen.", "Otro objeto. Cambios cancelados.",
        "Outro item. Alterações canceladas.", "Zmieniono wybór. Anulowano zmiany.", "選択変更。前の編集を取消。", "다른 아이템 선택. 변경 취소됨", "已切换物品，取消先前更改。", "已切換物品，取消先前更改。");
    internal static string ItemChanged => Pick(
        "Item changed. Edits cancelled.", "Состояние вещи изменилось. Изменения отменены.", "Objet modifié. Changements annulés.", "Oggetto cambiato. Modifiche annullate.", "Gegenstand geändert. Bearbeitung verworfen.", "Objeto cambiado. Edición cancelada.",
        "Item mudou. Edição cancelada.", "Przedmiot zmieniony. Edycja anulowana.", "状態変更。編集を取消。", "아이템 변경. 편집 취소됨", "物品已变更，编辑已取消。", "物品已變更，編輯已取消。");
    internal static string Enchantments => Pick(
        "Enchantments", "Зачарования", "Enchantements", "Incanti", "Verzauberungen", "Encantamientos",
        "Encantamentos", "Zaklęcia", "エンチャント", "마법 부여", "附魔", "附魔");
    internal static string Sockets => Pick(
        "Sockets", "Гнёзда", "Châsses", "Incavi", "Sockel", "Ranuras",
        "Encaixes", "Gniazda", "ソケット", "홈", "镶孔", "鑲孔");
    internal static string Min => Pick(
        "Min", "Мин.", "Min.", "Min.", "Min.", "Mín.",
        "Mín.", "Min.", "最小", "최소", "最小", "最小");
    internal static string Max => Pick(
        "Max", "Макс.", "Max.", "Max.", "Max.", "Máx.",
        "Máx.", "Maks.", "最大", "최대", "最大", "最大");
    internal static string UpgradeDenied => Pick(
        "This type cannot be upgraded.", "Игра не разрешает прокачку этого типа.", "Ce type ne peut pas être amélioré.", "Tipo non potenziabile.", "Dieser Typ ist nicht aufwertbar.", "Este tipo no admite mejoras.",
        "Este tipo não aceita melhorias.", "Nie można ulepszyć tego typu.", "この種類は強化不可。", "이 유형은 강화 불가", "此类型不能升级。", "此類型不能升級。");
    internal static string LegendaryGear => Pick(
        "Legendary gear", "Легендарная экипировка", "Équipement légendaire", "Equipaggiamento leggendario", "Legendäre Ausrüstung", "Equipo legendario",
        "Equipamento lendário", "Legendarny sprzęt", "伝説の装備", "전설 장비", "传奇装备", "傳奇裝備");
    internal static string UniqueGear => Pick(
        "Unique gear", "Уникальная экипировка", "Équipement unique", "Equipaggiamento unico", "Einzigartige Ausrüstung", "Equipo único",
        "Equipamento único", "Unikatowy sprzęt", "ユニーク装備", "고유 장비", "独特装备", "獨特裝備");
    internal static string ProtectedGear => Pick(
        "Rarity and signature effect stay. Click a value to edit it.", "Редкость и золотой эффект сохранятся. Нажмите на число для ввода.", "Rareté et effet unique conservés. Cliquez sur une valeur.", "Rarità ed effetto unico restano. Fai clic sul valore.", "Seltenheit und Effekt bleiben. Zum Ändern Zahl anklicken.", "Se conservan la rareza y el efecto único. Pulsa un valor.",
        "Raridade e efeito único mantidos. Clique no valor.", "Rzadkość i złoty efekt pozostają. Kliknij liczbę.", "レア度と固有効果は維持されます。数値をクリックして入力。", "희귀도와 고유 효과는 유지됩니다. 숫자를 클릭해 입력하세요.", "保留稀有度和金色效果。点击数值进行编辑。", "保留稀有度和金色效果。點擊數值進行編輯。");
    internal static string RarityHint => Pick(
        "Changing rarity recalculates sockets and effects.", "При смене редкости игра пересчитает гнёзда и эффекты.", "La rareté modifie les châsses et les effets.", "Cambiare rarità ricalcola incavi ed effetti.", "Neue Seltenheit berechnet Sockel und Effekte neu.", "Cambiar rareza recalcula ranuras y efectos.",
        "Mudar raridade recalcula encaixes e efeitos.", "Zmiana rzadkości przelicza gniazda i efekty.", "レア度変更でソケットと効果を再計算。", "희귀도 변경 시 홈과 효과 재계산", "改变稀有度会重新计算镶孔和效果。", "改變稀有度會重新計算鑲孔和效果。");
    internal static string EmptyFirst => Pick(
        "Empty sockets first.", "Сначала освободите гнёзда.", "Videz d’abord les châsses.", "Prima svuota gli incavi.", "Erst Sockel leeren.", "Primero vacía las ranuras.",
        "Esvazie os encaixes primeiro.", "Najpierw opróżnij gniazda.", "先にソケットを空にしてください。", "먼저 홈을 비우세요.", "请先清空镶孔。", "請先清空鑲孔。");
    internal static string NoChanges => Pick(
        "Unchanged", "Без изменений", "Inchangé", "Invariato", "Unverändert", "Sin cambios",
        "Sem alteração", "Bez zmian", "変更なし", "변경 없음", "无更改", "無更改");
    internal static string BaseBonus => Pick(
        "Base", "К базе", "Base", "Base", "Basis", "Base",
        "Base", "Baza", "基本値", "기본", "基础", "基礎");
    internal static string BonusDuration => Pick(
        "Base bonuses last until recalculation or leaving the realm.", "Бонусы к базе действуют до пересчёта вещи или выхода из мира.", "Bonus valides jusqu’au recalcul ou à la sortie du royaume.", "Bonus attivi fino al ricalcolo o all’uscita dal reame.", "Boni bis Neuberechnung oder Verlassen des Reichs.", "Bonos hasta recalcular o salir del reino.",
        "Bônus até recalcular ou sair do reino.", "Premie do przeliczenia lub opuszczenia krainy.", "再計算または世界を出るまで有効。", "재계산 또는 세계 퇴장 전까지 적용", "基础加成在重新计算或离开领域前有效。", "基礎加成在重新計算或離開領域前有效。");
    internal static string NoSockets => Pick(
        "No sockets on this item.", "У этого экземпляра нет доступных гнёзд.", "Aucune châsse sur cet objet.", "Nessun incavo su questo oggetto.", "Keine Sockel vorhanden.", "Este objeto no tiene ranuras.",
        "Este item não tem encaixes.", "Przedmiot nie ma gniazd.", "ソケットなし。", "사용 가능한 홈 없음", "此物品没有镶孔。", "此物品沒有鑲孔。");
    internal static string NoGems => Pick(
        "This type cannot use gems.", "Этот тип снаряжения не поддерживает самоцветы.", "Ce type n’accepte pas les gemmes.", "Tipo incompatibile con gemme.", "Dieser Typ erlaubt keine Edelsteine.", "Este tipo no admite gemas.",
        "Este tipo não aceita gemas.", "Ten typ nie obsługuje klejnotów.", "この種類は宝石非対応。", "보석 사용 불가 유형", "此类型不支持宝石。", "此類型不支持寶石。");
    internal static string ClearSocket => Pick(
        "Clear socket", "Очистить гнездо", "Vider la châsse", "Svuota incavo", "Sockel leeren", "Vaciar ranura",
        "Esvaziar encaixe", "Opróżnij gniazdo", "ソケットを空にする", "홈 비우기", "清空镶孔", "清空鑲孔");
    internal static string WillClear => Pick(
        "Socket will be cleared", "Гнездо будет очищено", "La châsse sera vidée", "Incavo da svuotare", "Sockel wird geleert", "Se vaciará la ranura",
        "O encaixe será esvaziado", "Gniazdo zostanie opróżnione", "ソケットを空にします", "홈이 비워집니다", "将清空镶孔", "將清空鑲孔");
    internal static string GemLost => Pick(
        "Gem will not return to your bag", "камень не вернётся в сумку", "La gemme sera perdue", "La gemma andrà persa", "Edelstein geht verloren", "La gema se perderá",
        "A gema será perdida", "Klejnot przepadnie", "宝石は戻りません", "보석은 반환되지 않음", "宝石不会返还", "寶石不會返還");
    internal static string LoadingCatalog => Pick(
        "Loading catalog…", "Загрузка каталога…", "Chargement du catalogue…", "Caricamento catalogo…", "Katalog lädt…", "Cargando catálogo…",
        "Carregando catálogo…", "Wczytywanie katalogu…", "一覧読み込み中…", "목록 로딩 중…", "正在加载目录…", "正在載入目錄…");
    internal static string NoCompatibleGems => Pick(
        "No compatible gems found.", "Игра не нашла совместимых самоцветов для этой вещи.", "Aucune gemme compatible.", "Nessuna gemma compatibile.", "Keine passenden Edelsteine.", "Sin gemas compatibles.",
        "Sem gemas compatíveis.", "Brak pasujących klejnotów.", "対応する宝石なし。", "호환되는 보석 없음", "没有兼容的宝石。", "沒有兼容的寶石。");
    internal static string Gem => Pick(
        "Gem", "Камень", "Gemme", "Gemma", "Edelstein", "Gema",
        "Gema", "Klejnot", "宝石", "보석", "宝石", "寶石");
    internal static string PickGem => Pick(
        "Choose gem", "Выбрать камень", "Choisir une gemme", "Scegli gemma", "Edelstein wählen", "Elegir gema",
        "Escolher gema", "Wybierz klejnot", "宝石を選択", "보석 선택", "选择宝石", "選擇寶石");
    internal static string InsertGem => Pick(
        "Insert gem", "Установить камень", "Sertir la gemme", "Inserisci gemma", "Edelstein einsetzen", "Insertar gema",
        "Inserir gema", "Osadź klejnot", "宝石を装着", "보석 장착", "镶嵌宝石", "鑲嵌寶石");
    internal static string GemChosen => Pick(
        "Gem selected", "Камень выбран", "Gemme choisie", "Gemma scelta", "Edelstein gewählt", "Gema elegida",
        "Gema escolhida", "Wybrano klejnot", "宝石選択済み", "보석 선택됨", "已选宝石", "已選寶石");
    internal static string GemEffect => Pick(
        "Effect on this item", "Эффект для этой вещи", "Effet sur cet objet", "Effetto sull’oggetto", "Effekt auf diesen Gegenstand", "Efecto en este objeto",
        "Efeito neste item", "Efekt na tym przedmiocie", "このアイテムへの効果", "이 아이템의 효과", "此物品的效果", "此物品的效果");
    internal static string GemFree => Pick(
        "No gem consumed from bag", "Камень из сумки не расходуется", "Aucune gemme du sac consommée", "Non consuma gemme in borsa", "Verbraucht keinen Edelstein aus der Tasche", "No gasta gemas de la bolsa",
        "Não consome gemas da bolsa", "Nie zużywa klejnotów z torby", "バッグの宝石は消費しません", "가방의 보석을 소모하지 않음", "不消耗背包内的宝石", "不消耗背包內的寶石");
    internal static string ChooseChange => Pick(
        "Choose a change. Undo works in this realm.", "Выберите изменение. Отмена доступна в текущем мире.", "Choisissez une modification. Annulation possible dans ce royaume.", "Scegli una modifica. Annullabile in questo reame.", "Änderung wählen. Rückgängig in diesem Reich möglich.", "Elige un cambio. Puedes deshacerlo en este reino.",
        "Escolha uma alteração. Pode desfazer neste reino.", "Wybierz zmianę. Możesz ją cofnąć w tej krainie.", "変更を選択。この世界では元に戻せます。", "변경 선택. 현재 세계에서 실행 취소 가능", "选择更改，可在当前领域撤销。", "選擇更改，可在當前領域復原。");
    internal static string Undo => Pick(
        "Undo", "Вернуть прежнее", "Annuler la dernière", "Ripristina", "Rückgängig", "Deshacer",
        "Desfazer", "Cofnij", "元に戻す", "실행 취소", "撤销", "復原");
    internal static string CheckValues => Pick(
        "Check values on the right and click Apply.", "Проверьте значения справа и нажмите «Применить».", "Vérifiez les valeurs à droite et cliquez sur Appliquer.", "Controlla i valori a destra e premi Applica.", "Werte rechts prüfen und Anwenden drücken.", "Revisa a la derecha y pulsa Aplicar.",
        "Confira à direita e clique em Aplicar.", "Sprawdź po prawej i kliknij Zastosuj.", "右の値を確認して適用してください。", "오른쪽 값을 확인 후 적용하세요.", "检查右侧数值后点击应用。", "檢查右側數值后點選應用。");
    internal static string BaseOffset => Pick(
        "Base", "к базе", "Base", "Base", "Basis", "Base",
        "Base", "Baza", "基本値", "기본", "基础", "基礎");
    internal static string DependsOnBonuses => Pick(
        "Bonuses affect the final value.", "Итог зависит от бонусов вещи.", "Les bonus affectent le total.", "I bonus modificano il totale.", "Boni beeinflussen den Endwert.", "Los bonos afectan al total.",
        "Bônus afetam o total.", "Premie wpływają na wynik.", "結果はボーナスに依存。", "보너스에 따라 최종 값 변동", "最终数值受加成影响。", "最終數值受加成影響。");

    // Item lists
    internal static string SearchName => Pick(
        "Search name or ID", "Поиск по названию или ID", "Nom ou ID", "Nome o ID", "Name oder ID", "Nombre o ID",
        "Nome ou ID", "Nazwa lub ID", "名前またはID", "이름 또는 ID", "名称或 ID", "名稱或 ID");
    internal static string Reset => Pick(
        "Reset", "Сброс", "Réinitialiser", "Azzera", "Zurücksetzen", "Reiniciar",
        "Redefinir", "Resetuj", "リセット", "초기화", "重置", "重置");
    internal static string Have => Pick(
        "Owned", "Есть", "Possédés", "Posseduti", "Im Besitz", "En posesión",
        "Em posse", "Posiadane", "所持中", "보유 중", "已拥有", "已擁有");
    internal static string Variants => Pick(
        "Variants", "Варианты", "Variantes", "Varianti", "Varianten", "Variantes",
        "Variantes", "Warianty", "種類", "변형", "变体", "變體");
    internal static string NothingToRepair => Pick(
        "Nothing to repair in this selection.", "В выборке нет вещей для ремонта.", "Aucune réparation dans la sélection.", "Nulla da riparare nella selezione.", "Nichts zu reparieren.", "Nada que reparar en la selección.",
        "Nada a reparar na seleção.", "Brak rzeczy do naprawy.", "修理対象なし。", "수리할 아이템 없음", "当前筛选下没有可修理物品。", "當前篩選下沒有可修理物品。");
    internal static string NoMatches => Pick(
        "No matches", "Совпадений нет", "Aucun résultat", "Nessun risultato", "Keine Treffer", "Sin resultados",
        "Sem resultados", "Brak wyników", "該当なし", "결과 없음", "无匹配", "無匹配");
    internal static string ShowAll => Pick(
        "Show all items", "Показать все вещи", "Tout afficher", "Mostra tutto", "Alle anzeigen", "Mostrar todo",
        "Mostrar tudo", "Pokaż wszystko", "すべて表示", "모두 보기", "显示全部物品", "顯示全部物品");
    internal static string NeedsRepair => Pick(
        "Needs repair", "Требуют ремонта", "À réparer", "Da riparare", "Reparatur nötig", "Necesita reparación",
        "Precisa de reparo", "Do naprawy", "要修理", "수리 필요", "需要修理", "需要修理");
    internal static string CheckFilters => Pick(
        "Item unavailable. Check filters and edits.", "Предмет недоступен. Проверьте фильтры и изменения.", "Objet indisponible. Vérifiez filtres et modifications.", "Oggetto non disponibile. Controlla filtri e modifiche.", "Nicht verfügbar. Filter und Änderungen prüfen.", "Objeto no disponible. Revisa filtros y cambios.",
        "Item indisponível. Confira filtros e alterações.", "Niedostępne. Sprawdź filtry i zmiany.", "アイテムなし。フィルターと変更を確認。", "아이템 없음. 필터와 변경 확인", "物品不可用，请检查筛选和更改。", "物品不可用，請檢查篩選和更改。");
    internal static string Selected => Pick(
        "Selected", "Выбрано", "Sélection", "Selezionati", "Auswahl", "Elegidos",
        "Seleção", "Wybrano", "選択中", "선택됨", "已选", "已選");
    internal static string UnselectPage => Pick(
        "Clear page", "Снять со страницы", "Désélectionner la page", "Deseleziona pagina", "Seite abwählen", "Desmarcar página",
        "Desmarcar página", "Odznacz stronę", "ページの選択解除", "페이지 선택 해제", "取消本页选择", "取消本頁選擇");
    internal static string SelectPage => Pick(
        "Select page", "Выбрать страницу", "Sélectionner la page", "Seleziona pagina", "Seite auswählen", "Marcar página",
        "Selecionar página", "Zaznacz stronę", "ページを選択", "페이지 선택", "全选本页", "全選本頁");
    internal static string DeselectAll => Pick(
        "Clear all", "Снять все", "Tout décocher", "Deseleziona", "Alle abwählen", "Desmarcar todo",
        "Desmarcar tudo", "Odznacz", "全選択解除", "모두 해제", "取消全选", "取消全選");
    internal static string Overview => Pick(
        "Overview", "Обзор", "Aperçu", "Riepilogo", "Übersicht", "Resumen",
        "Resumo", "Przegląd", "概要", "개요", "概览", "概覽");
    internal static string Quantity => Pick(
        "Quantity", "Количество", "Quantité", "Quantità", "Menge", "Cantidad",
        "Quantidade", "Ilość", "数量", "수량", "数量", "數量");
    internal static string Definition => Pick(
        "Definition", "Определение", "Définition", "Definizione", "Definition", "Definición",
        "Definição", "Definicja", "定義", "정의", "定义", "定義");
    internal static string Instance => Pick(
        "Instance", "Экземпляр", "Instance", "Istanza", "Instanz", "Instancia",
        "Instância", "Instancja", "インスタンス", "인스턴스", "实例", "實例");
    internal static string ReleaseName => "beta v0.0.1";
    internal static string Version => Pick(
        "version", "версия", "version", "versione", "Version", "versión",
        "versão", "wersja", "バージョン", "버전", "版本", "版本");
    internal static string Entry => Pick(
        "Entry", "Запись", "Entrée", "Voce", "Eintrag", "Entrada",
        "Entrada", "Wpis", "項目", "항목", "条目", "條目");
    internal static string Durability => Pick(
        "Durability", "Прочность", "Durabilité", "Durata", "Haltbarkeit", "Durabilidad",
        "Durabilidade", "Trwałość", "耐久度", "내구도", "耐久", "耐久");
    internal static string ViewOnlyGear => Pick(
        "View only. Editing needs a verified weapon or armor in your solo inventory.", "Только просмотр. Для правки нужен подтверждённый экземпляр оружия или брони в личном инвентаре одиночного мира.", "Lecture seule. Édition sur arme ou armure vérifiée en inventaire solo.", "Sola lettura. Serve un’arma o armatura verificata nell’inventario in solitaria.", "Nur Ansicht. Bearbeiten erfordert geprüfte Waffe oder Rüstung im Solo-Inventar.", "Solo lectura. Se requiere arma o armadura verificada en tu inventario individual.",
        "Só leitura. Requer arma ou armadura verificada no inventário solo.", "Tylko podgląd. Wymagana potwierdzona broń lub zbroja w ekwipunku solo.", "閲覧のみ。ソロの所持品で確認された武器・防具が必要です。", "보기 전용. 싱글 플레이 가방에서 확인된 무기 또는 방어구 필요", "仅查看。编辑需要单人背包内已验证的武器或护甲。", "僅查看。編輯需要單人背包內已驗證的武器或護甲。");
    internal static string GameProperties => Pick(
        "Game properties", "Свойства из игры", "Propriétés du jeu", "Proprietà di gioco", "Spieleigenschaften", "Propiedades del juego",
        "Propriedades do jogo", "Właściwości z gry", "ゲーム内性能", "게임 속성", "游戏属性", "遊戲屬性");
    internal static string AvailableProperties => Pick(
        "Only options on the right are editable.", "изменять можно только доступные справа параметры.", "Seules les options à droite sont modifiables.", "Modifica solo le opzioni a destra.", "Nur Optionen rechts änderbar.", "Solo se editan las opciones de la derecha.",
        "Edite apenas as opções à direita.", "Edytuj tylko opcje po prawej.", "右の項目のみ変更可能。", "오른쪽 옵션만 편집 가능", "仅可编辑右侧选项。", "僅可編輯右側選項。");

    // Removal
    internal static string RemovalCheckFailed => Pick(
        "Cannot verify deletion. See Latest.log.", "Проверка удаления недоступна. Подробности в Latest.log.", "Suppression invérifiable. Voir Latest.log.", "Verifica eliminazione fallita. Vedi Latest.log.", "Löschprüfung fehlgeschlagen. Siehe Latest.log.", "No se pudo verificar el borrado. Consulta Latest.log.",
        "Falha ao verificar exclusão. Veja Latest.log.", "Błąd weryfikacji usunięcia. Zobacz Latest.log.", "削除確認失敗。Latest.logを参照。", "삭제 확인 실패. Latest.log 참조", "无法验证删除，详见 Latest.log。", "無法驗證刪除，詳見 Latest.log。");
    internal static string RemovalReset => Pick(
        "Items changed. Deletion selection cleared.", "Состав или состояние вещей изменилось. Выбор для удаления сброшен.", "Objets modifiés. Sélection effacée.", "Oggetti cambiati. Selezione azzerata.", "Gegenstände geändert. Auswahl aufgehoben.", "Objetos cambiados. Selección borrada.",
        "Itens alterados. Seleção limpa.", "Przedmioty zmienione. Wyczyszczono wybór.", "変更を検出。削除選択を解除。", "아이템 변경됨. 삭제 선택 해제", "物品已变更，删除选择已清空。", "物品已變更，刪除選擇已清空。");
    internal static string Done => Pick(
        "Done", "Завершить", "Terminer", "Fine", "Fertig", "Finalizar",
        "Concluir", "Gotowe", "完了", "완료", "完成", "完成");
    internal static string Removal => Pick(
        "Delete", "Удаление", "Suppression", "Elimina", "Löschen", "Eliminar",
        "Excluir", "Usuń", "削除", "삭제", "删除", "刪除");
    internal static string FinishEdits => Pick(
        "Finish edits and deselect stacks before deleting.", "Завершите правки вещей и снимите выбор стеков перед удалением.", "Terminez les modifications et décochez les piles avant de supprimer.", "Completa le modifiche e deseleziona le pile prima di eliminare.", "Vor dem Löschen Änderungen abschließen und Stapel abwählen.", "Termina la edición y desmarca las pilas antes de eliminar.",
        "Conclua as edições e desmarque as pilhas antes de excluir.", "Zakończ edycję i odznacz stosy przed usunięciem.", "削除前に編集を完了しスタック選択を解除。", "삭제 전 편집을 끝내고 묶음 선택 해제", "删除前请完成编辑并取消堆叠选择。", "刪除前請完成編輯并取消堆疊選擇。");
    internal static string ToRemove => Pick(
        "Marked", "К удалению", "Marqués", "Segnati", "Markiert", "Marcados",
        "Marcados", "Wybrano", "削除対象", "삭제 대상", "待删除", "待刪除");
    internal static string RemoveFromBag => Pick(
        "DELETE FROM BAG", "УДАЛЕНИЕ ИЗ СУМКИ", "RETIRER DU SAC", "ELIMINA DALLA BORSA", "AUS TASCHE LÖSCHEN", "ELIMINAR DE LA BOLSA",
        "EXCLUIR DA BOLSA", "USUŃ Z TORBY", "バッグから削除", "가방에서 삭제", "从背包删除", "從背包刪除");
    internal static string RemovalUnavailable => Pick(
        "Cannot delete", "Удаление недоступно", "Suppression impossible", "Impossibile eliminare", "Löschen gesperrt", "No eliminable",
        "Exclusão indisponível", "Nie można usunąć", "削除不可", "삭제 불가", "不可删除", "不可刪除");
    internal static string Unmark => Pick(
        "Unmark", "Снять отметку", "Décocher", "Deseleziona", "Abwählen", "Desmarcar",
        "Desmarcar", "Odznacz", "選択解除", "선택 해제", "取消标记", "取消標記");
    internal static string MarkForRemoval => Pick(
        "Mark for deletion", "Отметить для удаления", "Marquer pour suppression", "Segna per eliminare", "Zum Löschen markieren", "Marcar para eliminar",
        "Marcar para excluir", "Zaznacz do usunięcia", "削除対象に指定", "삭제 대상 지정", "标记删除", "標記刪除");
    internal static string Excluded => Pick(
        "Excludes equipped, unique, quest and protected items.", "Экипировка на герое, уникальные, сюжетные и защищённые вещи исключены.", "Exclut les objets équipés, uniques, de quête ou protégés.", "Esclusi oggetti equipaggiati, unici, di missione e protetti.", "Angelegte, einzigartige, Quest- und geschützte Gegenstände ausgenommen.", "Excluye objetos equipados, únicos, de misión y protegidos.",
        "Exclui itens equipados, únicos, de missão e protegidos.", "Bez przedmiotów założonych, unikatowych, zadań i chronionych.", "装備中、ユニーク、クエスト品、保護対象は除外。", "장착 중, 고유, 퀘스트, 보호 아이템 제외", "排除已装备、独特、任务和受保护物品。", "排除已裝備、獨特、任務和受保護物品。");
    internal static string Entries => Pick(
        "Entries", "Позиций", "Entrées", "Voci", "Einträge", "Entradas",
        "Entradas", "Pozycje", "項目", "항목", "条目", "條目");
    internal static string Units => Pick(
        "Units", "Единиц", "Unités", "Unità", "Einheiten", "Unidades",
        "Unidades", "Sztuki", "個数", "수량", "数量", "數量");
    internal static string WholeStacks => Pick(
        "Deletes whole stacks selected across all pages.", "Стеки удаляются целиком. В список входят отметки со всех страниц.", "Supprime les piles entières cochées sur toutes les pages.", "Elimina pile intere selezionate su tutte le pagine.", "Ganze markierte Stapel aller Seiten werden gelöscht.", "Elimina pilas completas marcadas en todas las páginas.",
        "Exclui pilhas inteiras selecionadas em todas as páginas.", "Usuwa całe stosy zaznaczone na wszystkich stronach.", "全ページで選択したスタックを丸ごと削除。", "모든 페이지에서 선택한 묶음을 통째로 삭제", "将删除所有页面中选中的整组物品。", "將刪除所有頁面中選中的整組物品。");
    internal static string Review => Pick(
        "Review list", "Проверить список", "Vérifier la liste", "Controlla elenco", "Liste prüfen", "Revisar lista",
        "Revisar lista", "Sprawdź listę", "一覧を確認", "목록 확인", "检查列表", "檢查列表");
    internal static string RemoveQuestion => Pick(
        "Delete selected items?", "Удалить выбранные вещи?", "Supprimer les objets choisis ?", "Eliminare gli oggetti selezionati?", "Ausgewählte Gegenstände löschen?", "¿Eliminar los objetos seleccionados?",
        "Excluir os itens selecionados?", "Usunąć wybrane przedmioty?", "選択したアイテムを削除しますか？", "선택한 아이템을 삭제할까요?", "删除所选物品？", "刪除所選物品？");
    internal static string StacksAndItems => Pick(
        "Stacks and items", "Стеков и вещей", "Piles et objets", "Pile e oggetti", "Stapel und Gegenstände", "Pilas y objetos",
        "Pilhas e itens", "Stosy i przedmioty", "スタックとアイテム", "묶음 및 아이템", "堆叠和物品", "堆疊和物品");
    internal static string LevelShort => Pick(
        "Lv.", "Ур.", "Niv.", "Liv.", "St.", "Niv.",
        "Nív.", "Poz.", "Lv.", "레벨", "等级", "等級");
    internal static string RemovalWarning => Pick(
        "Entire stacks will be deleted. This cannot be undone. The game may autosave.", "Стеки будут удалены целиком. Отмена невозможна. Игра может сохранить результат автоматически.", "Piles entières supprimées. Action irréversible. Sauvegarde automatique possible.", "Elimina pile intere. Azione irreversibile. Il gioco potrebbe salvare automaticamente.", "Ganze Stapel werden unwiderruflich gelöscht. Das Spiel kann automatisch speichern.", "Se eliminarán pilas enteras. Es irreversible. El juego puede guardar automáticamente.",
        "Pilhas inteiras serão excluídas. Não há como desfazer. O jogo pode salvar automaticamente.", "Usunięte zostaną całe stosy. Nie można tego cofnąć. Gra może zapisać stan automatycznie.", "スタック全体を削除します。取り消せません。自動保存される場合があります。", "묶음 전체가 삭제됩니다. 되돌릴 수 없으며 자동 저장될 수 있습니다.", "将删除整组物品。无法撤销，游戏可能自动保存。", "將刪除整組物品。無法復原，遊戲可能自動儲存。");
    internal static string CancelAction => Pick(
        "Cancel", "Отмена", "Annuler", "Annulla", "Abbrechen", "Cancelar",
        "Cancelar", "Anuluj", "キャンセル", "취소", "取消", "取消");
    internal static string Next => Pick(
        "Next", "Далее", "Suivant", "Avanti", "Weiter", "Siguiente",
        "Avançar", "Dalej", "次へ", "다음", "下一步", "下一步");
    internal static string DeleteForever => Pick(
        "Delete permanently", "Удалить навсегда", "Supprimer définitivement", "Elimina per sempre", "Endgültig löschen", "Borrar para siempre",
        "Excluir para sempre", "Usuń trwale", "完全に削除", "영구 삭제", "永久删除", "永久刪除");

    // Game rules
    internal static string Harvest => Pick(
        "Gathering", "Добыча", "Récolte", "Raccolta", "Sammeln", "Recolección",
        "Coleta", "Zbieranie", "採集", "채집", "采集", "採集");
    internal static string Crafting => Pick(
        "Crafting", "Крафт", "Fabrication", "Creazione", "Herstellung", "Fabricación",
        "Fabricação", "Wytwarzanie", "クラフト", "제작", "制作", "制作");
    internal static string Wear => Pick(
        "Durability loss", "Износ", "Usure", "Usura", "Verschleiß", "Desgaste",
        "Desgaste", "Zużycie", "耐久度消耗", "내구도 감소", "耐久损耗", "耐久損耗");
    internal static string IncomingDamage => Pick(
        "Damage taken", "Входящий урон", "Dégâts reçus", "Danni subiti", "Eingehender Schaden", "Daño recibido",
        "Dano recebido", "Otrzymywane obrażenia", "被ダメージ", "받는 피해", "受到伤害", "受到傷害");
    internal static string Recovery => Pick(
        "Stamina regen", "Восстановление сил", "Régén. d’endurance", "Recupero vigore", "Ausdauerregeneration", "Regen. de aguante",
        "Regen. de vigor", "Regeneracja kondycji", "スタミナ回復", "스태미나 회복", "耐力恢复", "耐力恢復");
    internal static string DisableGroup => Pick(
        "Unavailable. Disable this group before applying.", "Метод недоступен. Выключите группу перед применением.", "Indisponible. Désactivez ce groupe avant d’appliquer.", "Non disponibile. Disattiva il gruppo prima di applicare.", "Nicht verfügbar. Gruppe vor Anwendung deaktivieren.", "No disponible. Desactiva el grupo antes de aplicar.",
        "Indisponível. Desative o grupo antes de aplicar.", "Niedostępne. Wyłącz grupę przed zastosowaniem.", "利用不可。適用前にグループを無効化。", "사용 불가. 적용 전 그룹 비활성화", "不可用，请先关闭此组再应用。", "不可用，請先關閉此組再應用。");
    internal static string Inactive => Pick(
        "Modifier inactive", "Модификатор не активен", "Modificateur inactif", "Modificatore inattivo", "Modifikator inaktiv", "Modificador inactivo",
        "Modificador inativo", "Modyfikator nieaktywny", "補正無効", "보정 비활성", "修正未启用", "修正未啟用");
    internal static string WaitingReward => Pick(
        "Waiting for reward", "Ожидание награды", "En attente de récompense", "Attesa ricompensa", "Warte auf Belohnung", "Esperando recompensa",
        "Aguardando recompensa", "Oczekiwanie na nagrodę", "報酬待ち", "보상 대기 중", "等待奖励", "等待獎勵");
    internal static string Rewards => Pick(
        "Rewards", "Наград", "Récompenses", "Ricompense", "Belohnungen", "Recompensas",
        "Recompensas", "Nagrody", "報酬", "보상", "奖励", "獎勵");
    internal static string LastReward => Pick(
        "Latest", "Последняя", "Dernière", "Ultima", "Zuletzt", "Último",
        "Última", "Ostatnia", "直近", "최근", "最近", "最近");
    internal static string WaitingWear => Pick(
        "Waiting for wear", "Ожидание износа", "En attente d’usure", "Attesa usura", "Warte auf Verschleiß", "Esperando desgaste",
        "Aguardando desgaste", "Oczekiwanie na zużycie", "消耗待ち", "내구도 감소 대기 중", "等待损耗", "等待損耗");
    internal static string Events => Pick(
        "Events", "Событий", "Événements", "Eventi", "Ereignisse", "Eventos",
        "Eventos", "Zdarzenia", "イベント", "이벤트", "事件", "事件");
    internal static string Total => Pick(
        "Total", "Всего", "Total", "Totale", "Gesamt", "Total",
        "Total", "Razem", "合計", "합계", "总计", "總計");
    internal static string WaitingBonus => Pick(
        "Waiting for bonus", "Ожидание бонуса", "En attente de bonus", "Attesa bonus", "Warte auf Bonus", "Esperando bono",
        "Aguardando bônus", "Oczekiwanie na premię", "ボーナス待ち", "보너스 대기 중", "等待加成", "等待加成");
    internal static string WaitingCalculation => Pick(
        "Waiting for calculation", "Ожидание расчёта", "En attente du calcul", "Attesa calcolo", "Warte auf Berechnung", "Esperando cálculo",
        "Aguardando cálculo", "Oczekiwanie na obliczenia", "計算待ち", "계산 대기 중", "等待计算", "等待計算");
    internal static string BonusCount => Pick(
        "Bonuses", "Бонусов", "Bonus", "Bonus", "Boni", "Bonos",
        "Bônus", "Premie", "ボーナス", "보너스", "加成", "加成");
    internal static string LastHarvest => Pick(
        "Last yield", "Последний сбор", "Dernière récolte", "Ultima raccolta", "Letzter Ertrag", "Última cosecha",
        "Última coleta", "Ostatni zbiór", "直近の採集", "최근 채집", "最近采集", "最近採集");
    internal static string RecipeCount => Pick(
        "Recipe checks", "Расчётов рецепта", "Recettes vérifiées", "Verifiche ricetta", "Rezeptprüfungen", "Consultas de receta",
        "Consultas de receita", "Sprawdzenia przepisu", "レシピ計算", "제작법 계산", "配方计算", "配方計算");
    internal static string IngredientsTotal => Pick(
        "Ingredients total", "Сумма ингредиентов", "Total ingrédients", "Totale ingredienti", "Zutaten gesamt", "Total ingredientes",
        "Total de ingredientes", "Suma składników", "材料合計", "재료 합계", "原料总数", "原料總數");
    internal static string Calculations => Pick(
        "Calculations", "Расчётов", "Calculs", "Calcoli", "Berechnungen", "Cálculos",
        "Cálculos", "Obliczenia", "計算回数", "계산 횟수", "计算次数", "計算次數");
    internal static string Last => Pick(
        "Latest", "Последний", "Dernière", "Ultima", "Zuletzt", "Último",
        "Última", "Ostatnia", "直近", "최근", "最近", "最近");
    internal static string Global => Pick(
        "Global", "Общий", "Global", "Globale", "Gesamt", "Global",
        "Geral", "Ogólne", "全体", "전체", "全局", "全局");
    internal static string RulesTitle => Pick(
        "Game Rules", "ИГРОВЫЕ ПРАВИЛА", "Règles du jeu", "Regole di gioco", "Spielregeln", "Reglas de juego",
        "Regras do jogo", "Zasady gry", "ゲームルール", "게임 규칙", "游戏规则", "遊戲規則");
    internal static string On => Pick(
        "On", "Вкл", "Oui", "Sì", "Ein", "Sí",
        "Sim", "Wł.", "オン", "켜짐", "开", "開");
    internal static string Off => Pick(
        "Off", "Выкл", "Non", "No", "Aus", "No",
        "Não", "Wył.", "オフ", "꺼짐", "关", "關");
    internal static string RulesApplied => Pick(
        "Rules applied", "Правила применены", "Règles appliquées", "Regole applicate", "Regeln aktiv", "Reglas aplicadas",
        "Regras aplicadas", "Zasady aktywne", "ルール適用中", "규칙 적용됨", "规则已应用", "規則已應用");
    internal static string RulesInactive => Pick(
        "Rules inactive", "Правила не активны", "Règles inactives", "Regole inattive", "Regeln inaktiv", "Reglas inactivas",
        "Regras inativas", "Zasady nieaktywne", "ルール無効", "규칙 비활성", "规则未启用", "規則未啟用");
    internal static string Reapply => Pick(
        "Reapply after switching characters or restarting.", "После смены героя или перезапуска примените настройки заново.", "Réappliquez après un changement de personnage ou un redémarrage.", "Riapplica dopo un riavvio o cambio di personaggio.", "Nach Charakterwechsel oder Neustart erneut anwenden.", "Vuelve a aplicar al cambiar personaje o reiniciar.",
        "Reaplique após trocar de personagem ou reiniciar.", "Zastosuj ponownie po zmianie postaci lub restarcie.", "キャラクター変更・再起動後は再適用。", "캐릭터 변경 또는 재시작 후 재적용", "切换角色或重启后请重新应用。", "切換角色或重啟后請重新應用。");
    internal static string Enabled => Pick(
        "Enabled", "Включено", "Activé", "Attivo", "Aktiv", "Activado",
        "Ativado", "Włączone", "有効", "활성화", "已启用", "已啟用");
    internal static string Disabled => Pick(
        "Disabled", "Выключено", "Désactivé", "Disattivo", "Inaktiv", "Desactivado",
        "Desativado", "Wyłączone", "無効", "비활성화", "已禁用", "已禁用");
    internal static string ExperienceHint => Pick(
        "Kills and activity rewards. XP carried over on level-up is not multiplied again. Step 0.25.", "Убийства и награды за активности. Остаток при переходе на следующий уровень не умножается. Шаг множителя 0,25.", "Éliminations et activités. L’XP restante au niveau suivant ne se multiplie pas à nouveau. Pas de 0,25.", "Uccisioni e attività. I PE trasferiti al nuovo livello non vengono moltiplicati di nuovo. Passo 0,25.", "Kills und Aktivitäten. Beim Aufstieg übertragene EP werden nicht erneut multipliziert. Schritt 0,25.", "Bajas y actividades. La EXP sobrante al subir de nivel no se multiplica de nuevo. Paso 0,25.",
        "Abates e atividades. A XP restante ao subir de nível não é multiplicada novamente. Passo 0,25.", "Zabójstwa i aktywności. Nadwyżka PD po awansie nie jest mnożona ponownie. Krok 0,25.", "撃破・活動報酬が対象。レベルアップ時の余剰経験値には再適用しません。0.25刻み。", "처치 및 활동 보상에 적용. 레벨업 후 남은 경험치는 다시 곱하지 않습니다. 0.25 단위.", "适用于击杀和活动奖励。升级后的剩余经验不重复计算倍率。步长 0.25。", "適用于擊殺和活動獎勵。升級后的剩余經驗不重復計算倍率。步長 0.25。");
    internal static string HighQuality => Pick(
        "High quality", "Высокое качество", "Haute qualité", "Alta qualità", "Hohe Qualität", "Alta calidad",
        "Alta qualidade", "Wysoka jakość", "高品質", "고품질", "高品质", "高品質");
    internal static string HarvestHint => Pick(
        "Farming only. Bonus goes to the same normal stack. Full or changed stacks are skipped. Global restores the group multiplier.", "Только сбор с пометкой Farming. Бонус помещается в тот же обычный стек. Полные или изменившиеся стеки пропускаются. «Общий» возвращает множитель группы.", "Récoltes Farming seulement. Bonus dans la même pile normale, sauf si pleine ou modifiée. Global reprend le multiplicateur du groupe.", "Solo raccolta Farming. Bonus nella stessa pila normale. Pile piene o cambiate escluse. Globale ripristina il moltiplicatore del gruppo.", "Nur Farming. Bonus im selben normalen Stapel. Volle oder geänderte Stapel werden übersprungen. Gesamt übernimmt den Gruppenfaktor.", "Solo Farming. El bono va a la misma pila normal. Omite pilas llenas o modificadas. Global restaura el multiplicador del grupo.",
        "Só Farming. Bônus na mesma pilha comum. Pilhas cheias ou alteradas são ignoradas. Geral restaura o multiplicador do grupo.", "Tylko Farming. Premia trafia do tego samego zwykłego stosu. Pełne lub zmienione są pomijane. Ogólne przywraca mnożnik grupy.", "Farmingのみ。同じ通常スタックに追加。満杯・変更済みは除外。「全体」でグループ倍率に戻します。", "Farming 채집만 적용. 같은 일반 묶음에 추가하며 가득 찼거나 변경된 묶음은 제외합니다. 전체로 그룹 배율 복원.", "仅限 Farming 采集。加成放入同一普通堆叠，已满或已变更则跳过。选择全局恢复组倍率。", "僅限 Farming 採集。加成放入同一普通堆疊，已滿或已變更則跳過。選擇全局恢復組倍率。");
    internal static string Example => Pick(
        "Example for 7 units", "Пример для 7 единиц материала", "Exemple pour 7 unités", "Esempio per 7 unità", "Beispiel für 7 Stück", "Ejemplo con 7 unidades",
        "Exemplo com 7 unidades", "Przykład dla 7 sztuk", "7個の場合", "7개 예시", "7 个单位示例", "7 個單位示例");
    internal static string CraftingHint => Pick(
        "Normal materials only. Each ingredient rounds up to at least 1. Counts recipe queries. Check cost and actual consumption.", "Только рецепты из обычных материалов. Каждый ингредиент округляется вверх, минимум 1. Счётчик отражает запросы рецепта. Перед крафтом проверьте цену и фактический расход.", "Matériaux ordinaires uniquement. Chaque ingrédient est arrondi au supérieur, minimum 1. Compte les consultations. Vérifiez le coût et la consommation.", "Solo materiali comuni. Ingredienti arrotondati per eccesso, minimo 1. Conta le richieste di ricetta. Controlla costo e consumo.", "Nur normale Materialien. Zutaten einzeln aufgerundet, mindestens 1. Zählt Rezeptabfragen. Kosten und Verbrauch prüfen.", "Solo materiales comunes. Cada ingrediente se redondea hacia arriba, mínimo 1. Cuenta consultas de recetas. Comprueba coste y consumo.",
        "Só materiais comuns. Cada ingrediente é arredondado para cima, mínimo 1. Conta consultas de receitas. Confira custo e consumo.", "Tylko zwykłe materiały. Każdy składnik zaokrąglany w górę, min. 1. Liczy zapytania o przepis. Sprawdź koszt i zużycie.", "通常素材のみ。各材料は切り上げ、最小1。レシピ照会を集計。費用と実際の消費量を確認してください。", "일반 재료만 적용. 각 재료는 올림 처리하며 최소 1개입니다. 제작법 조회 횟수를 셉니다. 비용과 실제 소모량을 확인하세요.", "仅限普通材料。每种原料向上取整，最少 1 个。统计配方查询次数，请核对费用和实际消耗。", "僅限普通材料。每種原料向上取整，最少 1 個。統計配方查詢次數，請核對費用和實際消耗。");
    internal static string DamageHint => Pick(
        "Damage before defenses. Excludes instant death, pure damage and invulnerability bypass. Healing affects positive health effects on your hero only.", "Входящий урон до защиты. Исключены мгновенная смерть, чистый урон и обход неуязвимости. Лечение меняет только положительные эффекты здоровья на герое.", "Dégâts avant défense, hors mort instantanée, dégâts purs et contournement d’invulnérabilité. Soins positifs du héros uniquement.", "Danni prima della difesa. Esclusi morte istantanea, danni puri e colpi che ignorano l’invulnerabilità. Solo cure positive sull’eroe.", "Schaden vor Abwehr. Soforttod, reiner Schaden und Umgehen der Unverwundbarkeit ausgenommen. Heilung nur für positive Lebenspunkteffekte des Helden.", "Daño antes de defensa. Excluye muerte instantánea, daño puro y golpes que ignoran invulnerabilidad. Solo curación positiva del héroe.",
        "Dano antes da defesa. Exclui morte instantânea, dano puro e ataques que ignoram invulnerabilidade. Só cura positiva no herói.", "Obrażenia przed obroną. Pomija natychmiastową śmierć, czyste obrażenia i omijanie niewrażliwości. Leczenie dotyczy tylko dodatnich efektów zdrowia bohatera.", "防御前のダメージ。即死、純粋ダメージ、無敵貫通を除外。回復は自分への正の体力効果のみ。", "방어 전 피해에 적용. 즉사, 고정 피해, 무적 무시 제외. 치유는 영웅의 양수 체력 효과에만 적용됩니다.", "防御前的伤害。排除即死、纯粹伤害和无视无敌的攻击。治疗只影响角色的正向生命恢复。", "防御前的傷害。排除即死、純粹傷害和無視無敵的攻擊。治療只影響角色的正向生命恢復。");
    internal static string StaminaHint => Pick(
        "Action cost and stamina recovery during actions. Cannot enable recovery while the game blocks it.", "Стоимость действий героя и коэффициент восстановления во время действий. Если игра полностью блокирует восстановление, множитель его не запустит.", "Coût et régénération pendant les actions. Ne débloque pas une récupération interdite par le jeu.", "Costo e recupero durante le azioni. Non riattiva il recupero bloccato dal gioco.", "Kosten und Erholung bei Aktionen. Vom Spiel blockierte Erholung bleibt gesperrt.", "Coste y recuperación durante acciones. No activa la recuperación bloqueada por el juego.",
        "Custo e recuperação durante ações. Não libera recuperação bloqueada pelo jogo.", "Koszt czynności i regeneracja w trakcie. Nie odblokowuje regeneracji zablokowanej przez grę.", "行動コストと行動中の回復。ゲームが回復を禁止している間は無効。", "행동 소모량과 행동 중 회복 배율입니다. 게임에서 회복을 차단하면 적용되지 않습니다.", "影响行动消耗和行动时的耐力恢复。游戏禁止恢复时倍率无效。", "影響行動消耗和行動時的耐力恢復。遊戲禁止恢復時倍率無效。");
    internal static string WearHint => Pick(
        "Combat wear accumulates per item. Excludes death and effects. Zero wear does not repair damage.", "Боевой износ экипировки суммируется отдельно для каждого экземпляра. Смерть и эффекты исключены. Нулевой износ не ремонтирует уже повреждённые вещи.", "Usure au combat cumulée par objet, hors mort et effets. L’usure nulle ne répare rien.", "Usura in combattimento per oggetto. Esclusi morte ed effetti. Usura zero non ripara i danni.", "Kampfverschleiß pro Gegenstand, ohne Tod und Effekte. Null Verschleiß repariert keine Schäden.", "Desgaste de combate por objeto. Excluye muerte y efectos. Desgaste cero no repara daños.",
        "Desgaste de combate por item. Exclui morte e efeitos. Desgaste zero não repara danos.", "Zużycie w walce sumuje się osobno dla każdego przedmiotu. Pomija śmierć i efekty. Zero nie naprawia uszkodzeń.", "戦闘消耗を装備ごとに集計。死亡・効果は除外。消耗ゼロでも修理されません。", "전투 내구도 감소는 아이템별 누적. 사망과 효과 제외. 0으로 설정해도 수리되지 않습니다.", "逐件累计战斗损耗。不含死亡和效果。零损耗不会修复现有损伤。", "逐件累計戰斗損耗。不含死亡和效果。零損耗不會修復現有損傷。");
    internal static string Scope => Pick(
        "SCOPE", "ОБЛАСТЬ ДЕЙСТВИЯ", "PORTÉE", "AMBITO", "WIRKUNGSBEREICH", "ALCANCE",
        "ALCANCE", "ZAKRES", "適用範囲", "적용 범위", "作用范围", "作用範圍");
    internal static string CountersHint => Pick(
        "Counters show values before final game limits. Changing applied rules resets them.", "Счётчики показывают расчёты игры до её итоговых ограничений. Изменение применённых правил сбрасывает счётчики.", "Compteurs avant limites du jeu. Modifier les règles appliquées les réinitialise.", "Valori prima dei limiti del gioco. Modificare le regole applicate azzera i contatori.", "Zähler vor Spiellimits. Bei Regeländerungen werden sie zurückgesetzt.", "Valores previos a los límites del juego. Cambiar reglas aplicadas reinicia los contadores.",
        "Valores antes dos limites do jogo. Mudar regras aplicadas zera contadores.", "Wyniki przed limitami gry. Zmiana aktywnych zasad zeruje liczniki.", "ゲームの最終制限前の値。適用ルール変更でカウンターをリセット。", "게임 최종 제한 전 수치입니다. 적용된 규칙 변경 시 카운터 초기화.", "计数器显示游戏最终限制前的数值。更改已应用规则会重置计数器。", "計數器顯示遊戲最終限制前的數值。更改已應用規則會重置計數器。");
    internal static string Now => Pick(
        "NOW", "СЕЙЧАС", "ACTUEL", "ORA", "JETZT", "AHORA",
        "AGORA", "TERAZ", "現在", "현재", "当前", "當前");
    internal static string AfterApply => Pick(
        "AFTER APPLYING", "ПОСЛЕ ПРИМЕНЕНИЯ", "APRÈS APPLICATION", "DOPO", "DANACH", "AL APLICAR",
        "APÓS APLICAR", "PO ZASTOSOWANIU", "適用後", "적용 후", "应用后", "應用后");
    internal static string SoloRequired => Pick(
        "Requires local single-player.", "Нужен одиночный локальный мир.", "Partie solo locale requise.", "Serve una partita locale in solitaria.", "Lokaler Einzelspieler erforderlich.", "Requiere partida local individual.",
        "Requer jogo solo local.", "Wymagana lokalna gra solo.", "ローカルソロプレイ限定。", "로컬 싱글 플레이 전용", "仅限本地单人游戏。", "僅限本地單人遊戲。");
    internal static string MasterOff => Pick(
        "Global switch is off.", "Общий переключатель выключен.", "Interrupteur global désactivé.", "Interruttore globale spento.", "Hauptschalter aus.", "Interruptor global apagado.",
        "Controle geral desligado.", "Główny przełącznik wyłączony.", "全体スイッチがオフです。", "전체 스위치 꺼짐", "全局开关已关闭。", "全局開關已關閉。");
    internal static string Neutral => Pick(
        "All values are neutral.", "Все значения нейтральны.", "Toutes les valeurs sont neutres.", "Valori neutri.", "Alle Werte neutral.", "Todos los valores son neutros.",
        "Valores neutros.", "Wszystkie wartości neutralne.", "すべて標準値です。", "모든 값 기본 상태", "所有数值均无影响。", "所有數值均無影響。");
    internal static string CheckRules => Pick(
        "Check new rules in game.", "Новые правила требуют проверки в игре.", "Vérifiez les règles en jeu.", "Verifica le regole in gioco.", "Neue Regeln im Spiel prüfen.", "Verifica las reglas en el juego.",
        "Confira as regras no jogo.", "Sprawdź zasady w grze.", "ゲーム内で新ルールを確認。", "게임에서 새 규칙 확인", "请在游戏中验证新规则。", "請在遊戲中驗證新規則。");
    internal static string DisableNow => Pick(
        "Disable now", "Отключить сейчас", "Désactiver", "Disattiva ora", "Jetzt deaktivieren", "Desactivar ahora",
        "Desativar agora", "Wyłącz teraz", "今すぐ無効化", "지금 끄기", "立即禁用", "立即禁用");
    internal static string RulesOff => Pick(
        "Rules off for this session.", "Правила отключены для текущей сессии.", "Règles désactivées pour cette session.", "Regole disattivate per la sessione.", "Regeln für diese Sitzung aus.", "Reglas desactivadas en esta sesión.",
        "Regras desativadas nesta sessão.", "Zasady wyłączone w tej sesji.", "このセッションで無効化。", "현재 세션 규칙 꺼짐", "本次会话规则已禁用。", "本次會話規則已禁用。");
    internal static string Defaults => Pick(
        "Defaults", "По умолчанию", "Par défaut", "Predefiniti", "Standard", "Predeterminados",
        "Padrões", "Domyślne", "初期設定", "기본값", "默认设置", "預設設定");
    internal static string ApplySettings => Pick(
        "Apply settings", "Применить настройки", "Appliquer les paramètres", "Applica impostazioni", "Einstellungen anwenden", "Aplicar ajustes",
        "Aplicar configurações", "Zastosuj ustawienia", "設定を適用", "설정 적용", "应用设置", "應用設定");
    internal static string SettingsApplied => Pick(
        "Applied to current character.", "Настройки применены для текущего героя.", "Appliqué au personnage actuel.", "Applicato al personaggio attuale.", "Auf aktuellen Charakter angewendet.", "Aplicado al personaje actual.",
        "Aplicado ao personagem atual.", "Zastosowano do bieżącej postaci.", "現在のキャラクターに適用。", "현재 캐릭터에 적용됨", "已应用于当前角色。", "已應用于當前角色。");
    internal static string DisabledRules => Pick(
        "Rules disabled.", "Игровые правила отключены.", "Règles désactivées.", "Regole disattivate.", "Regeln deaktiviert.", "Reglas desactivadas.",
        "Regras desativadas.", "Zasady wyłączone.", "ルール無効。", "규칙 꺼짐", "规则已禁用。", "規則已禁用。");
    internal static string RuleFailure => Pick(
        "Not applied. Disable unavailable rules. See Latest.log.", "Настройки не применены. Отключите недоступное правило. Подробности в Latest.log.", "Échec. Désactivez les règles indisponibles. Voir Latest.log.", "Errore. Disattiva le regole non disponibili. Vedi Latest.log.", "Nicht angewendet. Fehlende Regeln deaktivieren. Siehe Latest.log.", "Error. Desactiva reglas no disponibles. Consulta Latest.log.",
        "Falha. Desative regras indisponíveis. Veja Latest.log.", "Błąd. Wyłącz niedostępne zasady. Zobacz Latest.log.", "適用失敗。使えないルールを無効化。Latest.logを参照。", "적용 실패. 사용할 수 없는 규칙을 끄세요. Latest.log 참조", "未应用，请关闭不可用规则。详见 Latest.log。", "未應用，請關閉不可用規則。詳見 Latest.log。");
    internal static string DiscardChanges => Pick(
        "Discard changes", "Отменить изменения", "Annuler les modifications", "Annulla modifiche", "Änderungen verwerfen", "Descartar cambios",
        "Descartar alterações", "Odrzuć zmiany", "変更を破棄", "변경 취소", "放弃更改", "放棄更改");

    // Key bindings
    internal static string ToggleMenu => Pick(
        "Toggle menu", "Открыть и закрыть меню", "Ouvrir ou fermer le menu", "Apri o chiudi menu", "Menü umschalten", "Abrir o cerrar menú",
        "Abrir ou fechar menu", "Pokaż lub ukryj menu", "メニュー開閉", "메뉴 열기 및 닫기", "开关菜单", "開關選單");
    internal static string PreviousItem => Pick(
        "Previous item", "Предыдущий предмет", "Objet précédent", "Oggetto precedente", "Voriger Gegenstand", "Objeto anterior",
        "Item anterior", "Poprzedni przedmiot", "前のアイテム", "이전 아이템", "上一物品", "上一物品");
    internal static string NextItem => Pick(
        "Next item", "Следующий предмет", "Objet suivant", "Oggetto successivo", "Nächster Gegenstand", "Objeto siguiente",
        "Próximo item", "Następny przedmiot", "次のアイテム", "다음 아이템", "下一物品", "下一物品");
    internal static string PreviousTip => Pick(
        "Previous tooltip page", "Назад в подсказке", "Infobulle précédente", "Indietro nei dettagli", "Hinweis zurück", "Ayuda anterior",
        "Dica anterior", "Poprzednia strona opisu", "説明の前ページ", "설명 이전 페이지", "说明上一页", "說明上一頁");
    internal static string NextTip => Pick(
        "Next tooltip page", "Вперёд в подсказке", "Infobulle suivante", "Avanti nei dettagli", "Hinweis weiter", "Ayuda siguiente",
        "Próxima dica", "Następna strona opisu", "説明の次ページ", "설명 다음 페이지", "说明下一页", "說明下一頁");
    internal static string TextKey => Pick(
        "Reserved for text entry. Choose another key.", "Эта клавиша нужна для ввода текста. Выберите другую.", "Touche de saisie. Choisissez-en une autre.", "Tasto di scrittura. Scegline un altro.", "Für Eingabe reserviert. Andere Taste wählen.", "Reservada para texto. Elige otra tecla.",
        "Reservada para texto. Escolha outra tecla.", "Klawisz do pisania. Wybierz inny.", "入力用です。別のキーを選択。", "텍스트 입력용입니다. 다른 키를 선택하세요.", "文本输入保留键，请另选。", "文本輸入保留鍵，請另選。");
    internal static string SystemKey => Pick(
        "System shortcut. Choose another.", "Системное сочетание. Выберите другое.", "Raccourci système. Choisissez-en un autre.", "Scorciatoia di sistema. Scegline un’altra.", "Systemkürzel. Anderes wählen.", "Atajo del sistema. Elige otro.",
        "Atalho do sistema. Escolha outro.", "Skrót systemowy. Wybierz inny.", "システム用です。別のキーを選択。", "시스템 단축키입니다. 다른 키를 선택하세요.", "系统快捷键，请另选。", "系統快捷鍵，請另選。");
    internal static string AlreadyAssigned => Pick(
        "already assigned to", "уже назначено для", "déjà affecté à", "già assegnato a", "bereits belegt für", "ya asignada a",
        "já atribuído a", "już przypisano do", "割り当て済み", "이미 지정됨", "已绑定至", "已綁定至");
    internal static string CheckBindings => Pick(
        "Check key bindings.", "Проверьте назначения клавиш.", "Vérifiez les raccourcis.", "Controlla i comandi.", "Tastenbelegung prüfen.", "Revisa las teclas.",
        "Confira os atalhos.", "Sprawdź przypisania.", "キー設定を確認。", "키 설정 확인", "请检查按键绑定。", "請檢查按鍵綁定。");
    internal static string BindingSaveFailed => Pick(
        "Save failed. Previous keys still active.", "Не удалось сохранить настройки. Прежние клавиши остаются активными.", "Échec de sauvegarde. Anciens raccourcis actifs.", "Salvataggio fallito. Restano i tasti precedenti.", "Speichern fehlgeschlagen. Alte Tasten bleiben aktiv.", "Error al guardar. Siguen las teclas anteriores.",
        "Falha ao salvar. Teclas anteriores mantidas.", "Błąd zapisu. Stare klawisze nadal aktywne.", "保存失敗。以前のキーを維持。", "저장 실패. 기존 키 유지", "保存失败，原按键仍有效。", "儲存失敗，原按鍵仍有效。");
    internal static string KeysSaved => Pick(
        "Keys saved. Open menu", "Клавиши сохранены. Открыть меню", "Touches enregistrées. Ouvrir", "Tasti salvati. Apri menu", "Gespeichert. Menü öffnen", "Teclas guardadas. Abrir menú",
        "Teclas salvas. Abrir menu", "Zapisano. Otwórz menu", "キー保存完了。メニュー", "저장 완료. 메뉴 열기", "按键已保存，打开菜单", "按鍵已儲存，打開選單");
    internal static string PressKey => Pick(
        "Press a key…", "Нажмите клавишу…", "Appuyez sur une touche…", "Premi un tasto…", "Taste drücken…", "Pulsa una tecla…",
        "Pressione uma tecla…", "Naciśnij klawisz…", "キーを押す…", "키를 누르세요…", "请按键…", "請按鍵…");
    internal static string KeyBindings => Pick(
        "Key bindings", "Назначение клавиш", "Raccourcis clavier", "Assegnazione tasti", "Tastenbelegung", "Asignación de teclas",
        "Atalhos de teclado", "Przypisanie klawiszy", "キー設定", "키 설정", "按键绑定", "按鍵綁定");
    internal static string Navigation => Pick(
        "MENU AND NAVIGATION", "МЕНЮ И НАВИГАЦИЯ", "MENU ET NAVIGATION", "MENU E NAVIGAZIONE", "MENÜ UND NAVIGATION", "MENÚ Y NAVEGACIÓN",
        "MENU E NAVEGAÇÃO", "MENU I NAWIGACJA", "メニューと移動", "메뉴 및 탐색", "菜单与导航", "選單與導航");
    internal static string TabShortcuts => Pick(
        "TAB SHORTCUTS", "БЫСТРЫЙ ПЕРЕХОД К РАЗДЕЛУ", "RACCOURCIS DES ONGLETS", "SCORCIATOIE SCHEDE", "REGISTERKÜRZEL", "ATAJOS DE PESTAÑAS",
        "ATALHOS DE ABAS", "SKRÓTY KART", "タブのショートカット", "탭 바로 가기", "标签页快捷键", "標籤頁快捷鍵");
    internal static string NavigationHint => Pick(
        "Item keys also navigate filter lists. Open the menu before using tab shortcuts.", "Клавиши выбора предмета также работают в списках фильтров. Для перехода между вкладками сначала откройте меню.", "Les touches d’objet parcourent aussi les filtres. Ouvrez le menu pour changer d’onglet.", "I tasti degli oggetti scorrono anche i filtri. Apri il menu per cambiare scheda.", "Gegenstandstasten steuern auch Filterlisten. Für Registerkürzel zuerst Menü öffnen.", "Las teclas de objetos también recorren filtros. Abre el menú para cambiar de pestaña.",
        "As teclas de itens também percorrem filtros. Abra o menu para usar os atalhos de abas.", "Klawisze przedmiotów działają też w filtrach. Otwórz menu przed zmianą karty.", "アイテム選択キーでフィルターも移動できます。タブ移動はメニューを開いてから。", "아이템 선택 키로 필터 목록도 이동합니다. 탭 변경 전 메뉴를 여세요.", "物品选择键也可浏览筛选列表。请先打开菜单再切换标签页。", "物品選擇鍵也可瀏覽篩選列表。請先打開選單再切換標籤頁。");
    internal static string CancelOrClose => Pick(
        "Cancel or close", "Отмена или закрытие", "Annuler ou fermer", "Annulla o chiudi", "Abbrechen oder schließen", "Cancelar o cerrar",
        "Cancelar ou fechar", "Anuluj lub zamknij", "取消・閉じる", "취소 또는 닫기", "取消或关闭", "取消或關閉");
    internal static string FinishInput => Pick(
        "Finish input", "Завершить ввод", "Valider la saisie", "Fine inserimento", "Eingabe beenden", "Finalizar entrada",
        "Concluir entrada", "Zakończ wpisywanie", "入力完了", "입력 완료", "结束输入", "結束輸入");
    internal static string Unbind => Pick(
        "Unbind", "Убрать назначение", "Dissocier", "Rimuovi tasto", "Belegung löschen", "Quitar tecla",
        "Desvincular", "Usuń przypisanie", "割り当て解除", "지정 해제", "解除绑定", "解除綁定");
    internal static string Controls => Pick(
        "CONTROLS", "УПРАВЛЕНИЕ", "COMMANDES", "COMANDI", "STEUERUNG", "CONTROLES",
        "CONTROLES", "STEROWANIE", "操作", "조작", "控制", "控制");
    internal static string CurrentMenuKey => Pick(
        "Current menu key", "Действующая клавиша меню", "Touche du menu", "Tasto menu attuale", "Aktuelle Menütaste", "Tecla de menú actual",
        "Tecla atual do menu", "Obecny klawisz menu", "現在のメニューキー", "현재 메뉴 키", "当前菜单键", "當前選單鍵");
    internal static string Assigning => Pick(
        "Binding", "Назначение", "Affectation", "Assegnazione", "Belegung", "Asignación",
        "Atribuição", "Przypisanie", "割り当て", "지정", "绑定", "綁定");
    internal static string BindingHelp => Pick(
        "Change a key", "Как изменить клавишу", "Changer une touche", "Cambia tasto", "Taste ändern", "Cambiar tecla",
        "Alterar tecla", "Zmień klawisz", "キーの変更方法", "키 변경 방법", "更改按键", "更改按鍵");
    internal static string CaptureHint => Pick(
        "Press a key, optionally with Ctrl, Alt or Shift. Esc cancels.", "Нажмите новую клавишу, при желании удерживая Ctrl, Alt или Shift. Esc отменит назначение.", "Appuyez sur une touche avec ou sans Ctrl, Alt ou Shift. Esc annule.", "Premi un tasto con o senza Ctrl, Alt o Shift. Esc annulla.", "Taste mit oder ohne Ctrl, Alt oder Shift drücken. Esc bricht ab.", "Pulsa una tecla con o sin Ctrl, Alt o Shift. Esc cancela.",
        "Pressione uma tecla com ou sem Ctrl, Alt ou Shift. Esc cancela.", "Naciśnij klawisz, opcjonalnie z Ctrl, Alt lub Shift. Esc anuluje.", "キーを押してください。Ctrl、Alt、Shift併用可。Escで取消。", "키를 누르세요. Ctrl, Alt, Shift 조합 가능. Esc로 취소.", "按下新键，可搭配 Ctrl、Alt 或 Shift。Esc 取消。", "按下新鍵，可搭配 Ctrl、Alt 或 Shift。Esc 取消。");
    internal static string BindingHint => Pick(
        "Click a binding and press a new key or combination. Supports Ctrl, Alt, Shift and side mouse buttons.", "Нажмите кнопку с клавишей, затем новую клавишу или сочетание. Поддерживаются Ctrl, Alt, Shift и боковые кнопки мыши.", "Cliquez sur une touche puis tapez le raccourci. Ctrl, Alt, Shift et boutons latéraux de souris acceptés.", "Clicca sul comando e premi il nuovo tasto. Sono validi Ctrl, Alt, Shift e tasti laterali del mouse.", "Belegung anklicken, dann neue Taste drücken. Ctrl, Alt, Shift und seitliche Maustasten möglich.", "Pulsa una asignación y luego la nueva tecla. Admite Ctrl, Alt, Shift y botones laterales del ratón.",
        "Clique no atalho e pressione a nova tecla. Aceita Ctrl, Alt, Shift e botões laterais do mouse.", "Kliknij przypisanie i naciśnij nowy klawisz. Obsługuje Ctrl, Alt, Shift i boczne przyciski myszy.", "割り当てをクリックして新しいキーを押します。Ctrl、Alt、Shiftとマウスのサイドボタン対応。", "버튼을 클릭하고 새 키를 누르세요. Ctrl, Alt, Shift 및 마우스 측면 버튼 지원.", "点击按键后输入新键或组合键。支持 Ctrl、Alt、Shift 和鼠标侧键。", "點選按鍵后輸入新鍵或組合鍵。支持 Ctrl、Alt、Shift 和滑鼠側鍵。");
    internal static string AvoidConflict => Pick(
        "Choose a menu shortcut unused by the game.", "Выбирайте для меню сочетание, которое не используется в игре.", "Choisissez un raccourci inutilisé par le jeu.", "Scegli un tasto menu libero nel gioco.", "Unbenutzte Menütaste wählen.", "Elige un atajo libre en el juego.",
        "Escolha um atalho livre no jogo.", "Wybierz skrót nieużywany w grze.", "ゲームで未使用のキーを選択。", "게임에서 쓰지 않는 키를 선택하세요.", "请选择游戏未占用的菜单快捷键。", "請選擇遊戲未占用的選單快捷鍵。");

    // Inventory and quantities
    internal static string RealmInventory => Pick(
        "Realm inventory", "Инвентарь мира", "Inventaire du royaume", "Inventario reame", "Reichsinventar", "Inventario del reino",
        "Inventário do reino", "Ekwipunek krainy", "世界の所持品", "세계 가방", "领域背包", "領域背包");
    internal static string Catalog => Pick(
        "Catalog", "В каталог", "Catalogue", "Catalogo", "Katalog", "Catálogo",
        "Catálogo", "Katalog", "一覧", "목록", "目录", "目錄");
    internal static string Give => Pick(
        "Give", "Выдать", "Obtenir", "Ottieni", "Erhalten", "Obtener",
        "Obter", "Otrzymaj", "入手", "획득", "获取", "取得");
    internal static string ShowInventory => Pick(
        "Show in inventory", "В инвентарь", "Voir dans l’inventaire", "Mostra in inventario", "Im Inventar zeigen", "Ver en inventario",
        "Ver no inventário", "Pokaż w ekwipunku", "所持品で表示", "가방에서 보기", "在背包中查看", "在背包中查看");
    internal static string Verifying => Pick(
        "Verifying result…", "Проверка результата…", "Vérification…", "Verifica in corso…", "Prüfe Ergebnis…", "Verificando…",
        "Verificando…", "Sprawdzanie…", "結果確認中…", "결과 확인 중…", "正在验证结果…", "正在驗證結果…");
    internal static string EditSolo => Pick(
        "Requires local single-player.", "Для изменений войдите в одиночный локальный мир.", "Partie solo locale requise.", "Serve una partita locale in solitaria.", "Lokaler Einzelspieler erforderlich.", "Requiere partida local individual.",
        "Requer jogo solo local.", "Wymagana lokalna gra solo.", "ローカルソロプレイ限定。", "로컬 싱글 플레이 전용", "仅限本地单人游戏。", "僅限本地單人遊戲。");
    internal static string WriteUnavailable => Pick(
        "Writes unavailable. Check data and Latest.log.", "Запись недоступна. Проверьте снимок и Latest.log.", "Écriture impossible. Vérifiez les données et Latest.log.", "Scrittura non disponibile. Controlla dati e Latest.log.", "Schreiben gesperrt. Daten und Latest.log prüfen.", "Escritura bloqueada. Revisa datos y Latest.log.",
        "Gravação bloqueada. Confira dados e Latest.log.", "Zapis zablokowany. Sprawdź dane i Latest.log.", "書き込み不可。データとLatest.logを確認。", "쓰기 불가. 데이터와 Latest.log 확인", "无法写入，请检查数据和 Latest.log。", "無法寫入，請檢查資料和 Latest.log。");
    internal static string SpawnUnavailable => Pick(
        "Spawning disabled. See Latest.log.", "Выдача отключена. Проверьте Latest.log.", "Ajout désactivé. Voir Latest.log.", "Aggiunta disattivata. Vedi Latest.log.", "Erstellen deaktiviert. Siehe Latest.log.", "Creación bloqueada. Consulta Latest.log.",
        "Criação bloqueada. Veja Latest.log.", "Dodawanie wyłączone. Zobacz Latest.log.", "生成停止。Latest.logを参照。", "생성 중지. Latest.log 참조", "生成已禁用，详见 Latest.log。", "生成已禁用，詳見 Latest.log。");
    internal static string SpawnRarity => Pick(
        "SPAWN RARITY", "РЕДКОСТЬ ПРИ ВЫДАЧЕ", "RARETÉ À L’AJOUT", "RARITÀ ALLA CREAZIONE", "SELTENHEIT BEI ERSTELLUNG", "RAREZA AL CREAR",
        "RARIDADE AO CRIAR", "RZADKOŚĆ PRZY DODANIU", "生成時のレア度", "생성 희귀도", "生成稀有度", "生成稀有度");
    internal static string GameDecides => Pick(
        "Game sets level and effects.", "Уровень и эффекты задаёт игра.", "Niveau et effets fixés par le jeu.", "Livello ed effetti decisi dal gioco.", "Spiel bestimmt Stufe und Effekte.", "El juego fija nivel y efectos.",
        "O jogo define nível e efeitos.", "Gra określa poziom i efekty.", "レベルと効果はゲームが決定。", "게임이 레벨과 효과 결정", "等级与效果由游戏决定。", "等級與效果由遊戲決定。");
    internal static string WaitingNames => Pick(
        "Loading names", "Загрузка названий…", "Chargement des noms", "Caricamento nomi", "Namen laden", "Cargando nombres",
        "Carregando nomes", "Wczytywanie nazw", "名前を読み込み中", "이름 불러오는 중", "加载名称", "載入名稱");
    internal static string Add => Pick(
        "Add", "Добавить", "Ajouter", "Aggiungi", "Hinzufügen", "Añadir",
        "Adicionar", "Dodaj", "追加", "추가", "添加", "添加");
    internal static string ToRealm => Pick(
        "Realm inventory", "В инвентарь мира", "Inventaire du royaume", "Inventario reame", "Reichsinventar", "Inventario del reino",
        "Inventário do reino", "Ekwipunek krainy", "世界の所持品", "세계 가방", "领域背包", "領域背包");
    internal static string NewCount => Pick(
        "Total", "будет", "Total", "Totale", "Gesamt", "Total",
        "Total", "Razem", "合計", "합계", "总计", "總計");
    internal static string QuestConfirmation => Pick(
        "Quest item. Confirmation required.", "Сюжетный предмет. Потребуется подтверждение.", "Objet de quête. Confirmez.", "Oggetto di missione. Conferma richiesta.", "Questgegenstand. Bestätigung nötig.", "Objeto de misión. Requiere confirmación.",
        "Item de missão. Confirmação necessária.", "Przedmiot zadania. Wymaga potwierdzenia.", "クエスト品。要確認。", "퀘스트 아이템. 확인 필요", "任务物品，需要确认。", "任務物品，需要確認。");
    internal static string CapacityCheck => Pick(
        "The game checks space and character limits.", "Игра проверит свободное место и лимит героя перед выдачей.", "Le jeu vérifie la place et les limites du héros.", "Il gioco verifica spazio e limiti dell’eroe.", "Spiel prüft Platz und Charakterlimits.", "El juego comprueba espacio y límites.",
        "O jogo verifica espaço e limites.", "Gra sprawdzi miejsce i limity postaci.", "空きと所持上限をゲームが確認。", "게임이 공간과 한도 확인", "游戏将检查空间和角色上限。", "遊戲將檢查空間和角色上限。");
    internal static string AddToInventory => Pick(
        "Add to inventory", "Добавить в инвентарь", "Ajouter à l’inventaire", "Aggiungi all’inventario", "Ins Inventar legen", "Añadir al inventario",
        "Adicionar ao inventário", "Dodaj do ekwipunku", "所持品に追加", "가방에 추가", "添加到背包", "添加到背包");
    internal static string FullRepair => Pick(
        "Full repair", "Полный ремонт", "Réparation complète", "Riparazione completa", "Voll reparieren", "Reparación completa",
        "Reparo completo", "Pełna naprawa", "完全修理", "전체 수리", "完全修理", "完全修理");
    internal static string GearChanged => Pick(
        "Item or durability changed.", "Выбран другой предмет или прочность изменилась.", "Objet ou durabilité modifié.", "Oggetto o durata cambiati.", "Gegenstand oder Haltbarkeit geändert.", "Objeto o durabilidad cambiados.",
        "Item ou durabilidade mudou.", "Zmieniono przedmiot lub trwałość.", "アイテムか耐久度が変化。", "아이템 또는 내구도 변경됨", "物品或耐久已变更。", "物品或耐久已變更。");
    internal static string ApplyRepair => Pick(
        "Apply repair", "Применить ремонт", "Réparer", "Ripara", "Reparieren", "Reparar",
        "Reparar", "Napraw", "修理する", "수리 적용", "确认修理", "確認修理");
    internal static string NoRepair => Pick(
        "No repair needed.", "Ремонт не требуется.", "Aucune réparation requise.", "Riparazione non necessaria.", "Keine Reparatur nötig.", "No requiere reparación.",
        "Sem necessidade de reparo.", "Naprawa zbędna.", "修理不要。", "수리 불필요", "无需修理。", "無需修理。");
    internal static string CannotRepair => Pick(
        "Cannot repair this item.", "Игра не разрешает ремонт этой вещи.", "Objet irréparable.", "Oggetto non riparabile.", "Nicht reparierbar.", "No se puede reparar.",
        "Não é possível reparar.", "Nie można naprawić.", "修理できません。", "수리 불가", "无法修理此物品。", "無法修理此物品。");
    internal static string Recoverable => Pick(
        "Recoverable", "Можно восстановить", "Récupérable", "Recuperabile", "Reparierbar", "Recuperable",
        "Recuperável", "Do odnowienia", "修理可能", "복구 가능", "可恢复", "可恢復");
    internal static string MergeStacks => Pick(
        "Merge stacks", "Объединить стеки", "Fusionner les piles", "Unisci pile", "Stapel vereinen", "Combinar pilas",
        "Combinar pilhas", "Połącz stosy", "スタック統合", "묶음 합치기", "合并堆叠", "合并堆疊");
    internal static string Set => Pick(
        "Set", "Задать", "Définir", "Imposta", "Setzen", "Fijar",
        "Definir", "Ustaw", "設定", "설정", "设定", "設定");
    internal static string Fill => Pick(
        "Fill", "Заполнить", "Remplir", "Riempi", "Füllen", "Llenar",
        "Encher", "Wypełnij", "最大にする", "채우기", "填满", "填滿");
    internal static string ViewProperties => Pick(
        "View properties only.", "Свойства доступны для просмотра.", "Propriétés en lecture seule.", "Proprietà in sola lettura.", "Eigenschaften nur lesbar.", "Propiedades de solo lectura.",
        "Propriedades só para leitura.", "Tylko podgląd właściwości.", "性能の閲覧のみ。", "속성 보기 전용", "属性仅供查看。", "屬性僅供查看。");
    internal static string PrepareMerge => Pick(
        "Prepare merge", "Подготовить объединение", "Préparer la fusion", "Prepara unione", "Vereinen vorbereiten", "Preparar combinación",
        "Preparar combinação", "Przygotuj połączenie", "統合準備", "합치기 준비", "准备合并", "準備合并");
    internal static string WillDisappear => Pick(
        "will disappear", "исчезнет", "disparaîtra", "sparirà", "entfällt", "desaparecerá",
        "desaparecerá", "zniknie", "消滅", "사라짐", "将消失", "將消失");
    internal static string ResetMerge => Pick(
        "Selection changed. Cancel merge.", "Выбор изменился. Сбросьте объединение.", "Sélection modifiée. Annulez la fusion.", "Selezione cambiata. Annulla unione.", "Auswahl geändert. Vereinen abbrechen.", "Selección cambiada. Cancela la unión.",
        "Seleção mudou. Cancele a combinação.", "Wybór zmieniony. Anuluj łączenie.", "選択変更。統合をキャンセル。", "선택 변경. 합치기 취소 필요", "选择已变更，请取消合并。", "選擇已變更，請取消合并。");
    internal static string Merge => Pick(
        "Merge", "Объединить", "Fusionner", "Unisci", "Vereinen", "Combinar",
        "Combinar", "Połącz", "統合", "합치기", "合并", "合并");
    internal static string CheckQuantity => Pick(
        "Check quantity or cancel stale edits.", "Проверьте количество или сбросьте устаревшие изменения.", "Vérifiez la quantité ou annulez les modifications périmées.", "Verifica la quantità o annulla le vecchie modifiche.", "Menge prüfen oder alte Änderungen verwerfen.", "Revisa la cantidad o cancela cambios antiguos.",
        "Confira a quantidade ou cancele alterações antigas.", "Sprawdź ilość lub anuluj stare zmiany.", "数量を確認するか古い編集を取消。", "수량 확인 또는 이전 편집 취소", "请检查数量或取消已过期的更改。", "請檢查數量或取消已過期的更改。");
    internal static string UndoQuantity => Pick(
        "Restore quantities", "Вернуть количество", "Rétablir les quantités", "Ripristina quantità", "Mengen zurücksetzen", "Restaurar cantidades",
        "Restaurar quantidades", "Przywróć ilości", "数量を戻す", "수량 복원", "恢复数量", "恢復數量");
    internal static string PositiveAmount => Pick(
        "Enter a positive amount.", "Введите положительное количество.", "Entrez une quantité positive.", "Inserisci una quantità positiva.", "Positive Menge eingeben.", "Introduce una cantidad positiva.",
        "Digite uma quantidade positiva.", "Wpisz dodatnią ilość.", "正の数量を入力。", "양수 입력 필요", "请输入正数。", "請輸入正數。");
    internal static string ChangedOrFull => Pick(
        "changed or lacks space.", "изменился или не вмещает партию.", "a changé ou manque de place.", "cambiata o senza spazio.", "geändert oder zu voll.", "cambió o no tiene espacio.",
        "mudou ou não tem espaço.", "zmieniony lub za pełny.", "変更または容量不足。", "변경 또는 공간 부족", "已变更或空间不足。", "已變更或空間不足。");
    internal static string ForSelection => Pick(
        "SELECTED", "ДЛЯ ВЫБРАННЫХ", "SÉLECTION", "SELEZIONE", "AUSWAHL", "SELECCIÓN",
        "SELEÇÃO", "WYBRANE", "選択中", "선택됨", "已选", "已選");
    internal static string QuantityTitle => Pick(
        "QUANTITY", "КОЛИЧЕСТВО", "QUANTITÉ", "QUANTITÀ", "MENGE", "CANTIDAD",
        "QUANTIDADE", "ILOŚĆ", "数量", "수량", "数量", "數量");
    internal static string Current => Pick(
        "Current", "Сейчас", "Actuel", "Attuale", "Aktuell", "Actual",
        "Atual", "Teraz", "現在", "현재", "当前", "當前");
    internal static string Limit => Pick(
        "Limit", "Лимит", "Limite", "Limite", "Limit", "Límite",
        "Limite", "Limit", "上限", "한도", "上限", "上限");

    // Story items and tooltips
    internal static string SpawnCancelled => Pick(
        "Selection changed. Spawn cancelled.", "Выбор изменился. Выдача отменена.", "Sélection modifiée. Ajout annulé.", "Selezione cambiata. Creazione annullata.", "Auswahl geändert. Erstellen abgebrochen.", "Selección cambiada. Creación cancelada.",
        "Seleção mudou. Criação cancelada.", "Wybór zmieniony. Dodawanie anulowane.", "選択変更。生成を中止。", "선택 변경. 생성 취소", "选择已变更，生成已取消。", "選擇已變更，生成已取消。");
    internal static string QuestQuestion => Pick(
        "Receive this quest item?", "Вы действительно хотите получить сюжетный предмет?", "Obtenir cet objet de quête ?", "Ottenere questo oggetto di missione?", "Diesen Questgegenstand erhalten?", "¿Recibir este objeto de misión?",
        "Receber este item de missão?", "Otrzymać ten przedmiot zadania?", "このクエスト品を受け取りますか？", "이 퀘스트 아이템을 받을까요?", "确定领取此任务物品？", "確定領取此任務物品？");
    internal static string SharedDestination => Pick(
        "Goes to the shared realm inventory.", "Предмет попадёт в общий инвентарь мира.", "Va dans l’inventaire partagé du royaume.", "Va nell’inventario condiviso del reame.", "Kommt ins gemeinsame Reichsinventar.", "Se añadirá al inventario compartido del reino.",
        "Vai para o inventário compartilhado do reino.", "Trafi do wspólnego ekwipunku krainy.", "世界の共有所持品に入ります。", "세계 공유 가방에 추가됩니다.", "物品将进入领域共享背包。", "物品將進入領域共享背包。");
    internal static string QuestWarning => Pick(
        "Getting it early can change quest progress or prevent completion.", "Досрочное получение может изменить ход задания или помешать его завершению.", "L’obtenir trop tôt peut modifier ou bloquer la quête.", "Ottenerlo in anticipo può alterare o bloccare la missione.", "Früher Erhalt kann die Quest verändern oder blockieren.", "Recibirlo antes de tiempo puede alterar o bloquear la misión.",
        "Receber antes da hora pode alterar ou bloquear a missão.", "Wcześniejsze zdobycie może zmienić lub zablokować zadanie.", "早期入手で進行が変わるか、クリア不能になる場合があります。", "미리 획득하면 퀘스트 진행이 바뀌거나 완료할 수 없게 될 수 있습니다.", "提前领取可能改变任务进度或导致任务无法完成。", "提前領取可能改變任務進度或導致任務無法完成。");
    internal static string NoUndo => Pick(
        "Esc cancels. No automatic undo after receipt.", "Esc отменяет выдачу. Автоматической отмены после получения нет.", "Esc annule. Pas d’annulation automatique après réception.", "Esc annulla. Nessun ripristino automatico dopo la consegna.", "Esc bricht ab. Nach Erhalt kein automatisches Rückgängigmachen.", "Esc cancela. No hay reversión automática tras recibirlo.",
        "Esc cancela. Sem reversão automática após receber.", "Esc anuluje. Po odbiorze brak automatycznego cofania.", "Escで中止。受け取り後の自動取消はありません。", "Esc로 취소. 획득 후 자동 복원 불가", "Esc 取消。领取后无法自动撤销。", "Esc 取消。領取后無法自動復原。");
    internal static string GrantCancelled => Pick(
        "Spawn cancelled.", "Выдача отменена.", "Ajout annulé.", "Creazione annullata.", "Erstellen abgebrochen.", "Creación cancelada.",
        "Criação cancelada.", "Dodawanie anulowane.", "生成中止。", "생성 취소됨", "生成已取消。", "生成已取消。");
    internal static string Grant => Pick(
        "Yes, receive item", "Да, получить предмет", "Oui, obtenir l’objet", "Sì, ottieni oggetto", "Ja, Gegenstand erhalten", "Sí, recibir objeto",
        "Sim, receber item", "Tak, odbierz przedmiot", "受け取る", "예, 아이템 받기", "确认领取", "確認領取");
    internal static string SetName => Pick(
        "Set", "Комплект", "Ensemble", "Set", "Set", "Conjunto",
        "Conjunto", "Zestaw", "セット", "세트", "套装", "套裝");
    internal static string VariantGrades => Pick(
        "Common, magical, cursed", "Обычная, магическая, проклятая", "Ordinaire, magique, maudit", "Comune, magico, maledetto", "Gewöhnlich, magisch, verflucht", "Común, mágico, maldito",
        "Comum, mágico, amaldiçoado", "Zwykłe, magiczne, przeklęte", "通常・魔法・呪い", "일반, 마법, 저주", "普通、魔法、诅咒", "普通、魔法、詛咒");
    internal static string StackLimit => Pick(
        "Stack limit", "Лимит стека", "Limite de pile", "Limite pila", "Stapellimit", "Límite de pila",
        "Limite da pilha", "Limit stosu", "スタック上限", "묶음 한도", "堆叠上限", "堆疊上限");
    internal static string Requirements => Pick(
        "Requirements", "Требования", "Prérequis", "Requisiti", "Anforderungen", "Requisitos",
        "Requisitos", "Wymagania", "必要条件", "요구 조건", "需求", "需求");
    internal static string DropRequirements => Pick(
        "Drop requirements", "Требования при выпадении", "Prérequis au butin", "Requisiti alla raccolta", "Anforderungen bei Fund", "Requisitos al caer",
        "Requisitos ao obter", "Wymagania przy zdobyciu", "入手時の必要条件", "획득 시 요구 조건", "掉落时需求", "掉落時需求");
    internal static string Scaling => Pick(
        "Scaling attributes", "Связанные характеристики", "Attributs associés", "Attributi correlati", "Skalierende Attribute", "Atributos asociados",
        "Atributos associados", "Powiązane atrybuty", "関連能力値", "관련 능력치", "关联属性", "關聯屬性");
    internal static string SelectedItem => Pick(
        "Selected item", "Выбранная вещь", "Objet choisi", "Oggetto scelto", "Gewählter Gegenstand", "Objeto elegido",
        "Item escolhido", "Wybrany przedmiot", "選択中のアイテム", "선택한 아이템", "所选物品", "所選物品");
    internal static string BaseValue => Pick(
        "Base value", "Базовая стоимость", "Valeur de base", "Valore base", "Grundwert", "Valor base",
        "Valor base", "Wartość bazowa", "基本価格", "기본 가격", "基础价值", "基礎價值");
    internal static string DropLevel => Pick(
        "Drop level", "Уровень добычи", "Niveau de butin", "Livello bottino", "Fundstufe", "Nivel del botín",
        "Nível de saque", "Poziom łupu", "ドロップレベル", "획득 레벨", "掉落等级", "掉落等級");
    internal static string YourChoice => Pick(
        "Selectable", "На выбор", "Au choix", "A scelta", "Wählbar", "A elegir",
        "À escolha", "Do wyboru", "選択可", "선택 가능", "可选", "可選");
    internal static string VersionCheckFailed => Pick(
        "Cannot verify game version. See MelonLoader/Latest.log.", "Не удалось проверить версию игры. См. MelonLoader/Latest.log.", "Version non vérifiée. Voir MelonLoader/Latest.log.", "Versione non verificata. Vedi MelonLoader/Latest.log.", "Spielversion unbekannt. Siehe MelonLoader/Latest.log.", "Versión sin verificar. Consulta MelonLoader/Latest.log.",
        "Versão não verificada. Veja MelonLoader/Latest.log.", "Nieznana wersja gry. Zobacz MelonLoader/Latest.log.", "バージョン確認失敗。MelonLoader/Latest.logを参照。", "게임 버전 확인 실패. MelonLoader/Latest.log 참조", "无法验证游戏版本，详见 MelonLoader/Latest.log。", "無法驗證遊戲版本，詳見 MelonLoader/Latest.log。");
}
