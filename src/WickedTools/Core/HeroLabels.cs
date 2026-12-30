namespace WickedTools.Core;

internal static partial class L
{
    internal static string LoadName(LoadClass weight) => weight switch
    {
        LoadClass.Light => Pick("Light","Лёгкий","Léger","Leggero","Leicht","Ligero","Leve","Lekki","軽量","가벼움","轻装","輕裝"),
        LoadClass.Medium => Pick("Medium","Средний","Moyen","Medio","Mittel","Medio","Médio","Średni","中量","보통","中装","中裝"),
        LoadClass.Heavy => Pick("Heavy","Тяжёлый","Lourd","Pesante","Schwer","Pesado","Pesado","Ciężki","重量","무거움","重装","重裝"),
        LoadClass.Encumbered => Pick("Overloaded","Перегруз","Surchargé","Sovraccarico","Überladen","Sobrecarga",
            "Sobrecarga","Przeciążenie","重量超過","과적","超重","超重"),
        _ => "—"
    };
    internal static string NoScalingGear => Pick("No scaling gear equipped","Нет надетых вещей со скейлингом",
        "Aucun équipement lié aux attributs","Nessun oggetto legato agli attributi","Keine skalierende Ausrüstung",
        "Sin equipo vinculado a atributos","Sem itens vinculados a atributos","Brak skalującego się wyposażenia",
        "能力補正のある装備なし","능력치 보정 장비 없음","未穿戴有属性加成的装备","未穿戴有屬性加成的裝備");
    internal static string PreviewUnavailable => Pick("Preview unavailable","Прогноз недоступен","Aperçu indisponible",
        "Anteprima non disponibile","Vorschau nicht verfügbar","Vista previa no disponible","Prévia indisponível",
        "Podgląd niedostępny","プレビュー不可","미리 보기 불가","无法预览","無法預覽");
    internal static string TransferHint => Pick(
        "Use − to free a point, then + to spend it on another attribute.",
        "Сначала нажмите «−» у одной характеристики, затем «+» у другой.",
        "Libérez un point avec − puis dépensez-le ailleurs avec +.", "Usa − per recuperare un punto, poi + su un altro attributo.",
        "Mit − einen Punkt freigeben, dann mit + neu verteilen.", "Libera un punto con − y asígnalo a otro atributo con +.",
        "Use − para liberar um ponto e + em outro atributo.", "Zwolnij punkt przyciskiem − i użyj + przy innej cesze.",
        "− でポイントを戻し、別の能力に + で割り振ります。", "−로 포인트를 돌려받고 다른 능력치에 +로 배분하세요.",
        "按 − 取回点数，再按其他属性的 + 进行分配。", "按 − 取回點數，再按其他屬性的 + 進行分配。");
    internal static string WeaponScaling => Pick(
        "The game calculates damage and weight for this weapon.", "Урон и вес оружия рассчитывает игра с учётом уровня и бонусов.",
        "Les dégâts et le poids sont calculés par le jeu.", "Il gioco calcola danni e peso dell’arma.",
        "Das Spiel berechnet Schaden und Gewicht dieser Waffe.", "El juego calcula el daño y el peso del arma.",
        "O jogo calcula o dano e o peso da arma.", "Gra oblicza obrażenia i masę broni.",
        "ダメージと重量はゲームが計算します。", "무기 피해와 무게는 게임에서 계산합니다.", "伤害和重量由游戏计算。", "傷害與重量由遊戲計算。");
    internal static string WeaponAfter => Pick(
        "Current values shown. Damage and weight update on Apply.", "Сейчас показаны текущие значения. Урон и вес обновятся после применения.",
        "Valeurs actuelles. Mise à jour après application.", "Valori attuali. Si aggiornano dopo la conferma.",
        "Aktuelle Werte. Aktualisierung nach dem Anwenden.", "Valores actuales. Se actualizarán al aplicar.",
        "Valores atuais. Serão atualizados ao aplicar.", "Bieżące wartości. Zmiana po zastosowaniu.",
        "現在の値です。適用後に更新されます。", "현재 수치입니다. 적용 후 갱신됩니다.", "当前数值将在应用后更新。", "目前數值將於套用後更新。");
    internal static string SignatureKept => Pick(
        "Rarity and signature effect are preserved.", "Редкость и золотой эффект сохранятся.",
        "La rareté et l’effet unique sont conservés.", "Rarità ed effetto unico rimangono invariati.",
        "Seltenheit und einzigartiger Effekt bleiben erhalten.", "Se conservan la rareza y el efecto único.",
        "A raridade e o efeito único são preservados.", "Rzadkość i unikatowy efekt zostaną zachowane.",
        "レア度と固有効果は維持されます。", "희귀도와 고유 효과는 유지됩니다.", "保留稀有度和专属效果。", "保留稀有度和專屬效果。");
    internal static string FreeRespec => Pick(
        "Free redistribution. Unused points stay available.", "Перераспределение бесплатно. Остаток вернётся в свободные очки.",
        "Gratuit. Les points restants seront disponibles.", "Gratis. I punti residui restano disponibili.",
        "Kostenlos. Restpunkte bleiben verfügbar.", "Gratis. Se conservan los puntos sobrantes.",
        "Grátis. Pontos restantes ficam disponíveis.", "Bezpłatnie. Pozostałe punkty wrócą do puli.",
        "無料。余ったポイントは未使用に戻ります。", "무료. 남은 포인트는 반환됩니다.", "免费。剩余点数将返还。", "免費。剩餘點數將歸還。");
    internal static string WeaponRunes => Pick(
        "Weapon runes", "Руны оружия", "Runes d’arme", "Rune dell’arma", "Waffenrunen", "Runas de arma",
        "Runas de arma", "Runy broni", "武器ルーン", "무기 룬", "武器符文", "武器符文");
    internal static string WeaponRuneHint => Pick(
        "Select a slot and a rune, then press Apply.", "Выберите слот и руну, затем нажмите «Применить».",
        "Choisissez un emplacement et une rune, puis appliquez.", "Scegli uno slot e una runa, poi premi Applica.",
        "Platz und Rune wählen, dann anwenden.", "Elige una ranura y una runa y pulsa Aplicar.",
        "Escolha um espaço e uma runa e pressione Aplicar.", "Wybierz gniazdo i runę, potem kliknij Zastosuj.",
        "枠とルーンを選択して適用してください。", "슬롯과 룬을 선택하고 적용을 누르세요.", "选择槽位和符文，然后点击应用。", "選擇欄位和符文，然後按套用。");
    internal static string BuiltInRune => Pick(
        "Built-in", "Встроенная", "Intégrée", "Integrata", "Integriert", "Integrada",
        "Integrada", "Wbudowana", "固有", "내장", "内置", "內建");
    internal static string BuiltInRuneHint => Pick(
        "The built-in rune will go into your bag. Its slot will become a regular open slot.",
        "Встроенная руна вернётся в сумку. Её слот станет обычным открытым слотом.",
        "La rune intégrée ira dans le sac. Son emplacement deviendra un emplacement libre ordinaire.",
        "La runa integrata finirà nella borsa. Lo slot diventerà uno slot normale sbloccato.",
        "Die integrierte Rune kommt in die Tasche. Ihr Platz wird zu einem normalen offenen Platz.",
        "La runa integrada irá a la bolsa. Su ranura pasará a ser una ranura normal desbloqueada.",
        "A runa integrada irá para a bolsa. O espaço passará a ser um espaço comum desbloqueado.",
        "Wbudowana runa trafi do torby. Jej gniazdo stanie się zwykłym odblokowanym gniazdem.",
        "固有ルーンはバッグに戻り、通常の解放済みの枠になります。", "내장 룬은 가방으로 이동하며 슬롯은 일반 개방 슬롯이 됩니다.",
        "内置符文将放入背包，槽位将变为已解锁的普通槽位。", "內建符文將放入背包，欄位將變為已解鎖的普通欄位。");
    internal static string WeaponReorderDenied => Pick(
        "The game declined this move. The runes are in their original slots.",
        "Игра не разрешила перестановку. Руны остались на прежних местах.",
        "Déplacement refusé. Les runes restent en place.", "Spostamento rifiutato. Le rune restano al loro posto.",
        "Verschieben abgelehnt. Die Runen bleiben an ihrem Platz.", "Movimiento rechazado. Las runas siguen en su lugar.",
        "Movimento recusado. As runas continuam no lugar.", "Gra odrzuciła zmianę. Runy pozostały na swoich miejscach.",
        "移動できませんでした。ルーンは元の位置にあります。", "이동할 수 없습니다. 룬은 원래 위치에 있습니다.",
        "游戏拒绝移动，符文仍在原位。", "遊戲拒絕移動，符文仍在原位。");
    internal static string WeaponReorderHint => Pick(
        "Choose Move or Swap under another slot, then press Apply.",
        "Под другим слотом нажмите «Перенести» или «Поменять», затем «Применить».",
        "Sous un autre emplacement, choisissez Déplacer ou Échanger, puis appliquez.",
        "Sotto un altro slot scegli Sposta o Scambia, poi premi Applica.",
        "Unter einem anderen Platz Verschieben oder Tauschen wählen, dann anwenden.",
        "Elige Mover o Intercambiar bajo otra ranura y pulsa Aplicar.",
        "Escolha Mover ou Trocar em outro espaço e pressione Aplicar.",
        "Pod innym gniazdem wybierz Przenieś lub Zamień, potem Zastosuj.",
        "別の枠の「移動」か「入れ替え」を選び、適用してください。", "다른 슬롯 아래에서 이동 또는 맞바꾸기를 선택하고 적용을 누르세요.",
        "在另一个槽位下选择移动或交换，然后点击应用。", "在另一個欄位下選擇移動或交換，然後按套用。");
    internal static string NoWeaponRunes => Pick(
        "No compatible runes for this slot.", "Для этого слота нет совместимых рун.",
        "Aucune rune compatible avec cet emplacement.", "Nessuna runa compatibile con questo slot.",
        "Keine passenden Runen für diesen Platz.", "No hay runas compatibles con esta ranura.",
        "Não há runas compatíveis com este espaço.", "Brak zgodnych run dla tego gniazda.",
        "この枠に対応するルーンがありません。", "이 슬롯에 맞는 룬이 없습니다.", "此槽位没有兼容的符文。", "此欄位沒有相容的符文。");
    internal static string UtilityRunes => Pick(
        "Utility runes", "Вспомогательные руны", "Runes utilitaires", "Rune di utilità", "Hilfsrunen", "Runas de utilidad",
        "Runas utilitárias", "Runy użytkowe", "補助ルーン", "보조 룬", "辅助符文", "輔助符文");
    internal static string RuneSkill => Pick(
        "Skill", "Умение", "Compétence", "Abilità", "Fertigkeit", "Habilidad",
        "Habilidade", "Umiejętność", "スキル", "스킬", "技能", "技能");
    internal static string EmptyRune => Pick(
        "Empty", "Свободно", "Vide", "Vuoto", "Leer", "Vacío", "Vazio", "Wolne", "空き", "비어 있음", "空", "空");
    internal static string LockedRune => Pick(
        "Locked", "Закрыто", "Verrouillé", "Bloccato", "Gesperrt", "Bloqueado", "Bloqueado", "Zablokowane", "ロック中", "잠김", "锁定", "鎖定");
    internal static string UnlockRuneSlot => Pick(
        "Unlock slot", "Открыть слот", "Débloquer l’emplacement", "Sblocca slot", "Platz freischalten", "Desbloquear espacio",
        "Desbloquear espaço", "Odblokuj gniazdo", "枠を解放", "슬롯 잠금 해제", "解锁槽位", "解鎖欄位");
    internal static string RuneUnlockHint => Pick(
        "Confirm to unlock this slot, then choose a rune.", "Подтвердите открытие слота, затем выберите руну.",
        "Confirmez le déblocage, puis choisissez une rune.", "Conferma lo sblocco, poi scegli una runa.",
        "Freischaltung bestätigen, dann eine Rune wählen.", "Confirma el desbloqueo y elige una runa.",
        "Confirme o desbloqueio e escolha uma runa.", "Potwierdź odblokowanie, a następnie wybierz runę.",
        "解放を確定してからルーンを選択してください。", "잠금 해제를 확인한 후 룬을 선택하세요.",
        "确认解锁后选择符文。", "確認解鎖後選擇符文。");
    internal static string RuneUnlockDenied => Pick(
        "The game cannot unlock this slot.", "Игра не разрешила открыть этот слот.",
        "Le jeu refuse de débloquer cet emplacement.", "Il gioco non consente di sbloccare questo slot.",
        "Das Spiel lässt die Freischaltung nicht zu.", "El juego no permite desbloquear este espacio.",
        "O jogo não permite desbloquear este espaço.", "Gra nie pozwala odblokować tego gniazda.",
        "この枠は解放できません。", "이 슬롯을 잠금 해제할 수 없습니다.", "游戏不允许解锁此槽位。", "遊戲不允許解鎖此欄位。");
    internal static string RuneHint => Pick(
        "Select a slot and a rune. In game, hold the utility rune control and press the slot button.",
        "Выберите слот и руну. В игре зажмите клавишу вспомогательных рун и нажмите кнопку слота.",
        "Choisissez un emplacement et une rune. En jeu, maintenez la touche des runes utilitaires et appuyez sur celle de l’emplacement.",
        "Scegli slot e runa. In gioco, tieni premuto il tasto delle rune di utilità e premi quello dello slot.",
        "Platz und Rune wählen. Im Spiel die Hilfsrunentaste halten und die Taste für den Platz drücken.",
        "Elige ranura y runa. En el juego, mantén pulsado el botón de runas de utilidad y pulsa el de la ranura.",
        "Escolha o espaço e a runa. No jogo, segure o botão de runas utilitárias e aperte o do espaço.",
        "Wybierz gniazdo i runę. W grze przytrzymaj przycisk run użytkowych i naciśnij przycisk gniazda.",
        "枠とルーンを選択。ゲーム中は補助ルーンのボタンを押しながら枠のボタンを押します。",
        "슬롯과 룬을 선택하세요. 게임에서 보조 룬 버튼을 누른 채 슬롯 버튼을 누르세요.",
        "选择槽位和符文。在游戏中按住辅助符文键，再按对应的槽位键。",
        "選擇欄位和符文。在遊戲中按住輔助符文鍵，再按對應的欄位鍵。");
    internal static string ExtractRune => Pick(
        "Take into bag", "Забрать в сумку", "Mettre dans le sac", "Metti in borsa", "In die Tasche", "Guardar en la bolsa",
        "Guardar na bolsa", "Do torby", "バッグに戻す", "가방에 넣기", "放入背包", "放入背包");
    internal static string ExtractRuneHint => Pick(
        "The slot stays open. One rune goes into your bag.", "Слот останется открытым. В сумку попадёт одна руна.",
        "L’emplacement reste ouvert. Une rune ira dans le sac.", "Lo slot resta aperto. Una runa va nella borsa.",
        "Der Platz bleibt offen. Eine Rune kommt in die Tasche.", "La ranura sigue abierta. Una runa irá a la bolsa.",
        "O espaço continua aberto. Uma runa vai para a bolsa.", "Gniazdo pozostanie otwarte. Jedna runa trafi do torby.",
        "枠は開放されたまま、ルーンが1個バッグに入ります。", "슬롯은 열린 채로 유지되고 가방에 룬 1개가 들어갑니다.",
        "槽位保持解锁，背包将获得一枚符文。", "欄位保持解鎖，背包將獲得一枚符文。");
    internal static string RemoveRune => Pick(
        "Unequip rune", "Снять руну", "Retirer la rune", "Rimuovi runa", "Rune ablegen", "Quitar runa",
        "Remover runa", "Zdejmij runę", "ルーンを外す", "룬 해제", "卸下符文", "卸下符文");
    internal static string MoveRune => Pick(
        "Move", "Перенести", "Déplacer", "Sposta", "Verschieben", "Mover",
        "Mover", "Przenieś", "移動", "이동", "移动", "移動");
    internal static string SwapRunes => Pick(
        "Swap", "Поменять", "Échanger", "Scambia", "Tauschen", "Intercambiar",
        "Trocar", "Zamień", "入れ替え", "맞바꾸기", "交换", "交換");
    internal static string RuneCost => Pick(
        "Cost", "Расход", "Coût", "Costo", "Kosten", "Coste", "Custo", "Koszt", "消費", "소모", "消耗", "消耗");
    internal static string RemoveRuneHint => Pick(
        "The rune leaves the slot. Equip it again from the catalog. No item goes into the bag.",
        "Руна не попадёт в сумку. Её можно снова установить из каталога.",
        "La rune ne va pas dans le sac. Rééquipez-la depuis le catalogue.",
        "La runa non va nella borsa. Puoi riequipaggiarla dal catalogo.",
        "Die Rune kommt nicht in die Tasche. Im Katalog kannst du sie erneut einsetzen.",
        "La runa no irá a la bolsa. Puedes volver a equiparla desde el catálogo.",
        "A runa não vai para a bolsa. Você pode equipá-la de novo pelo catálogo.",
        "Runa nie trafi do torby. Możesz ponownie założyć ją z katalogu.",
        "バッグには入りません。カタログから再装着できます。", "가방에 들어가지 않습니다. 목록에서 다시 장착할 수 있습니다.",
        "符文不会进入背包。可从目录重新装备。", "符文不會進入背包。可從目錄重新裝備。");
    internal static string InstallRune => Pick(
        "Equip rune", "Установить руну", "Équiper la rune", "Equipaggia runa", "Rune einsetzen", "Equipar runa",
        "Equipar runa", "Załóż runę", "ルーンを装着", "룬 장착", "装备符文", "裝備符文");
    internal static string ReplaceRune => Pick(
        "Replace rune", "Заменить руну", "Remplacer la rune", "Sostituisci runa", "Rune ersetzen", "Sustituir runa",
        "Substituir runa", "Zastąp runę", "ルーンを交換", "룬 교체", "替换符文", "替換符文");
    internal static string RuneGrant => Pick(
        "Equip directly. No item is consumed.", "Установка из каталога. Предметы из сумки не расходуются.",
        "Équipement direct sans consommer d’objet.", "Equipaggia direttamente senza consumare oggetti.",
        "Direkt anlegen, ohne Gegenstände zu verbrauchen.", "Equipar sin gastar objetos.",
        "Equipar sem gastar itens.", "Załóż bez zużycia przedmiotów.", "アイテム消費なしで装着。", "아이템 소모 없이 장착합니다.", "直接装备，不消耗物品。", "直接裝備，不消耗物品。");
    internal static string RuneReplace => Pick(
        "The old rune will go into your bag before the new one is equipped.", "Старая руна вернётся в сумку перед установкой новой.",
        "L’ancienne rune ira dans le sac avant d’équiper la nouvelle.", "La vecchia runa tornerà nella borsa prima di equipaggiare la nuova.",
        "Die alte Rune kommt vor dem Einsetzen der neuen in die Tasche.", "La runa anterior irá a la bolsa antes de equipar la nueva.",
        "A runa anterior vai para a bolsa antes de equipar a nova.", "Stara runa wróci do torby przed założeniem nowej.",
        "新しいルーンの装着前に古いルーンをバッグに戻します。", "새 룬을 장착하기 전에 기존 룬을 가방에 넣습니다.", "装备新符文前，旧符文会放入背包。", "裝備新符文前，舊符文會放入背包。");
    internal static string RuneReturnedOnly => Pick(
        "Old rune returned to your bag. The new rune could not be equipped.", "Старая руна в сумке. Установить новую не удалось.",
        "Ancienne rune dans le sac. Échec de l’équipement de la nouvelle.", "Vecchia runa nella borsa. Impossibile equipaggiare la nuova.",
        "Alte Rune in der Tasche. Neue Rune konnte nicht eingesetzt werden.", "La runa anterior está en la bolsa. No se pudo equipar la nueva.",
        "Runa anterior na bolsa. Não foi possível equipar a nova.", "Stara runa jest w torbie. Nie udało się założyć nowej.",
        "古いルーンはバッグに戻りました。新しいルーンを装着できませんでした。", "기존 룬은 가방에 있습니다. 새 룬을 장착하지 못했습니다.", "旧符文已放入背包。新符文装备失败。", "舊符文已放入背包。新符文裝備失敗。");
}
