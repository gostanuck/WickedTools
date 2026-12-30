namespace WickedTools.Core;

internal static partial class L
{
    internal static string Construction => Pick(
        "Construction","Строительство","Construction","Costruzione","Bauprojekte","Construcción",
        "Construção","Budowa","建設","건설","建设","建設");
    internal static string Projects => Pick(
        "Projects","Проекты","Projets","Progetti","Projekte","Proyectos",
        "Projetos","Projekty","プロジェクト","프로젝트","项目","專案");
    internal static string AllProjects => Pick(
        "All projects","Все проекты","Tous les projets","Tutti i progetti","Alle Projekte","Todos los proyectos",
        "Todos os projetos","Wszystkie projekty","全プロジェクト","모든 프로젝트","全部项目","所有專案");
    internal static string BuilderName(Builder builder) => builder==Builder.Danos
        ? Pick("Danos","Данос","Danos","Danos","Danos","Danos","Danos","Danos","ダノス","다노스","达诺斯","達諾斯")
        : Pick("Seneschal","Сенешаль","Sénéchal","Siniscalco","Seneschall","Senescal",
            "Senescal","Seneszal","セネシャル","세네샬","总管","總管");
    internal static string Needed => Pick(
        "Required","Нужно","Requis","Necessari","Benötigt","Se necesita",
        "Necessário","Potrzeba","必要数","필요","需要","需要");
    internal static string Shortage => Pick(
        "Missing","Не хватает","Manquant","Mancanti","Fehlend","Falta",
        "Faltam","Brakuje","不足","부족","还缺","還缺");
    internal static string Contributed => Pick(
        "Delivered","Сдано","Livré","Consegnato","Geliefert","Entregado",
        "Entregue","Oddano","納品済み","납품","已交付","已交付");
    internal static string UnderConstruction => Pick(
        "Building","Строится","En chantier","In costruzione","Im Bau","En obras",
        "Em obras","W budowie","建設中","건설 중","建设中","建設中");
    internal static string FullyFunded => Pick(
        "All materials delivered.","Все материалы сданы.","Tous les matériaux sont livrés.","Tutti i materiali consegnati.",
        "Alle Materialien geliefert.","Materiales entregados.","Materiais entregues.","Oddano wszystkie materiały.",
        "素材はすべて納品済みです。","모든 재료를 납품했습니다.","材料已全部交付。","材料已全部交付。");
    internal static string InStorage => Pick(
        "In chests","В сундуках","En coffre","Nei bauli","In Truhen","En cofres",
        "Nos baús","W skrzyniach","収納箱","상자 안","箱内","箱內");
    internal static string StorageUnavailable => Pick(
        "Could not read chest contents. Retrying…","Не удалось прочитать содержимое сундуков. Повторяю…",
        "Coffres indisponibles. Nouvel essai…","Bauli non disponibili. Nuovo tentativo…",
        "Truhen nicht verfügbar. Neuer Versuch…","Cofres no disponibles. Reintentando…",
        "Baús indisponíveis. Tentando novamente…","Nie można odczytać zawartości skrzyń. Ponawianie…",
        "収納箱の中身を再取得中…","상자 내용을 다시 불러오는 중…","正在重新读取箱内物品…","正在重新讀取箱內物品…");
    internal static string EnoughMaterials => Pick(
        "You have everything needed.","Материалов хватает.","Vous avez tout le nécessaire.","Hai tutto il necessario.",
        "Alle Materialien vorhanden.","Ya tienes todo lo necesario.","Você já tem tudo.","Masz wszystko, czego potrzeba.",
        "必要な素材は揃っています。","필요한 재료가 모두 있습니다.","材料已足够。","材料已足夠。");
    internal static string ProgressUnavailable => Pick(
        "Project progress unavailable. Retrying…","Не удалось прочитать прогресс проектов. Повторяю…",
        "Progression indisponible. Nouvel essai…","Progressi non disponibili. Nuovo tentativo…",
        "Baufortschritt unbekannt. Neuer Versuch…","Progreso no disponible. Reintentando…",
        "Progresso indisponível. Tentando novamente…","Brak postępów. Ponawianie odczytu…",
        "進捗を再取得中…","진행 상황을 다시 불러오는 중…","正在重新读取项目进度…","正在重新讀取專案進度…");
    internal static string OnlyMissing => Pick(
        "Get missing only","Получить недостающее","Obtenir le reste","Solo mancanti","Nur Fehlendes","Solo lo que falta",
        "Só o que falta","Tylko brakujące","不足分のみ入手","부족분만 받기","仅补足缺少的材料","僅補足缺少的材料");
    internal static string SeneschalNote => Pick(
        "Adds the missing currency up to the Crucible limit. Spend it at the Seneschal.",
        "Пополняет счёт Горнила на недостающую сумму в пределах лимита. Внеси оплату у Сенешаля.",
        "Complète le solde dans la limite du Creuset. Payez auprès du Sénéchal.",
        "Aggiunge la valuta mancante fino al limite del Crogiolo. Paga il Siniscalco.",
        "Füllt den fehlenden Betrag bis zum Limit des Schmelztiegels auf. Bezahle beim Seneschall.",
        "Añade la moneda que falta hasta el límite del Crisol. Paga al Senescal.",
        "Adiciona a moeda que falta até o limite do Crisol. Pague ao Senescal.",
        "Uzupełnia brakującą walutę do limitu Tygla. Zapłać u seneszala.",
        "不足分を試練の上限まで補充します。支払いは執事のもとで行ってください。",
        "시련의 장 한도까지 부족한 화폐를 채웁니다. 집사에게 직접 지불하세요.",
        "补足缺少的熔炉货币，最多补到上限。请前往总管处支付。","補足缺少的熔爐貨幣，最多補到上限。請前往總管處支付。");
    internal static string BuildingNote => Pick(
        "The shortfall excludes deliveries and materials in your bag and personal chests. Items stay in their chests.",
        "Из расчёта вычтены сданные материалы и запасы в сумке и личных сундуках. Предметы остаются в сундуках.",
        "Les livraisons et le contenu du sac et des coffres personnels sont déduits. Les objets restent dans les coffres.",
        "Si sottraggono le consegne e le scorte nella borsa e nei bauli personali. Gli oggetti restano nei bauli.",
        "Lieferungen und Vorräte in Tasche und eigenen Truhen sind abgezogen. Truheninhalte bleiben unberührt.",
        "Se descuentan las entregas y los materiales de la bolsa y cofres personales. Los objetos siguen en los cofres.",
        "Descontamos entregas e materiais na bolsa e nos baús pessoais. Os itens ficam nos baús.",
        "Odliczono oddane materiały oraz zapasy w torbie i osobistych skrzyniach. Przedmioty pozostają w skrzyniach.",
        "納品済みの素材とバッグ・個人用収納箱の中身を差し引きます。収納箱からは取り出しません。",
        "납품한 재료와 가방 및 개인 상자 속 재료를 뺍니다. 상자 속 아이템은 그대로 유지됩니다.",
        "扣除已交付和背包、个人箱子中的材料。箱内物品不会移走。","扣除已交付和背包、個人箱子中的材料。箱內物品不會移走。");
    internal static string NoProjects => Pick(
        "No building projects found.","Строительные проекты не найдены.","Aucun projet trouvé.","Nessun progetto trovato.",
        "Keine Bauprojekte gefunden.","No se encontraron proyectos.","Nenhum projeto encontrado.","Nie znaleziono projektów.",
        "建設計画がありません。","건설 프로젝트가 없습니다.","未找到建设项目。","找不到建設專案。");
}
