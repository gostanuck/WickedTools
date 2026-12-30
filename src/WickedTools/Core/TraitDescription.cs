namespace WickedTools.Core;

internal static class TraitDescription
{
    internal static string Join(IEnumerable<string> changes) =>
        string.Join("   ·   ",changes.Where(s=>!string.IsNullOrWhiteSpace(s)));

    // A damage-taken modifier is negative for resistance. Keep that sign with this label.
    internal static string DamageTaken(string element,double fraction) =>
        $"{element} {(fraction*100).ToString("+0.##;-0.##;0",System.Globalization.CultureInfo.InvariantCulture)}%";
}

internal static partial class L
{
    internal static string PlagueTaken => Pick(
        "Plague damage taken","Входящий урон от чумы","Dégâts de peste subis","Danni da peste subiti","Erlittener Pestschaden","Daño de peste recibido",
        "Dano de peste recebido","Otrzymywane obrażenia od zarazy","疫病の被ダメージ","받는 역병 피해","受到的瘟疫伤害","受到的瘟疫傷害");
    internal static string IceTaken => Pick(
        "Cold damage taken","Входящий урон от холода","Dégâts de froid subis","Danni da freddo subiti","Erlittener Kälteschaden","Daño de frío recibido",
        "Dano de frio recebido","Otrzymywane obrażenia od zimna","冷気の被ダメージ","받는 냉기 피해","受到的冰霜伤害","受到的冰霜傷害");
    internal static string FireTaken => Pick(
        "Fire damage taken","Входящий урон от огня","Dégâts de feu subis","Danni da fuoco subiti","Erlittener Feuerschaden","Daño de fuego recibido",
        "Dano de fogo recebido","Otrzymywane obrażenia od ognia","炎の被ダメージ","받는 화염 피해","受到的火焰伤害","受到的火焰傷害");
    internal static string LightningTaken => Pick(
        "Lightning damage taken","Входящий урон от молнии","Dégâts de foudre subis","Danni da fulmine subiti","Erlittener Blitzschaden","Daño de rayo recibido",
        "Dano de raio recebido","Otrzymywane obrażenia od błyskawic","雷の被ダメージ","받는 번개 피해","受到的闪电伤害","受到的閃電傷害");
    internal static string AttackSpeed => Pick(
        "Attack speed","Скорость атаки","Vitesse d’attaque","Velocità d’attacco","Angriffstempo","Velocidad de ataque",
        "Velocidade de ataque","Szybkość ataku","攻撃速度","공격 속도","攻击速度","攻擊速度");
    internal static string MovementSpeed => Pick(
        "Movement speed","Скорость передвижения","Vitesse de déplacement","Velocità di movimento","Bewegungstempo","Velocidad de movimiento",
        "Velocidade de movimento","Szybkość ruchu","移動速度","이동 속도","移动速度","移動速度");
    internal static string AttackCost => Pick(
        "Attack stamina cost","Расход выносливости на атаки","Endurance par attaque","Vigore per attacco","Ausdauerkosten pro Angriff","Aguante por ataque",
        "Vigor por ataque","Koszt wytrzymałości ataku","攻撃時のスタミナ消費","공격 시 스태미나 소모","攻击体力消耗","攻擊體力消耗");
    internal static string FocusOnBlock => Pick(
        "Focus per block","Фокус при блокировании","Concentration par blocage","Focus per parata","Fokus beim Blocken","Enfoque por bloqueo",
        "Foco por bloqueio","Skupienie przy bloku","ガード時の集中力獲得","방어 시 집중력 획득","格挡获得的专注值","格擋獲得的專注值");
    internal static string PoiseOnBlock => Pick(
        "Poise damage on block","Урон стойкости при блокировании","Dégâts d’équilibre au blocage","Danni all’equilibrio in parata","Haltungsschaden beim Blocken","Daño de aplomo al bloquear",
        "Dano de postura ao bloquear","Obrażenia równowagi przy bloku","ガード時の強靭ダメージ","방어 시 강인도 피해","格挡时造成的韧性伤害","格擋時造成的韌性傷害");
    internal static string ShieldArmor => Pick(
        "Shield armor","Броня щита","Armure du bouclier","Armatura dello scudo","Schildrüstung","Armadura del escudo",
        "Armadura do escudo","Pancerz tarczy","盾の防御力","방패 방어력","盾牌护甲","盾牌護甲");
    internal static string DamageType => Pick(
        "Damage type","Тип урона","Type de dégâts","Tipo di danno","Schadensart","Tipo de daño",
        "Tipo de dano","Rodzaj obrażeń","ダメージ属性","피해 유형","伤害类型","傷害類型");
    internal static string Indestructible => Pick(
        "Cannot break","Предмет не ломается","Objet incassable","Oggetto indistruttibile","Unzerstörbar","Objeto irrompible",
        "Item indestrutível","Przedmiot niezniszczalny","壊れない","파괴되지 않음","不会损坏","不會損壞");
    internal static string NoTraitChanges => Pick(
        "No stat changes","Характеристики не меняются","Aucun changement de stats","Nessuna modifica alle statistiche","Keine Werteänderung","Sin cambios de atributos",
        "Sem alterações de atributos","Bez zmian statystyk","能力値の変化なし","능력치 변화 없음","属性无变化","屬性無變化");
}
