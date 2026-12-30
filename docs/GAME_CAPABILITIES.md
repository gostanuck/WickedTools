# WickedTools gameplay tools

## Using the editors

[Back up your saves](../README.md#install-or-update) and enter a local single-player world. Press **F10** to open the No Rest for the Wicked cheat menu added by WickedTools. You can change this shortcut in **Settings**.

### Add an item or edit an existing one

The No Rest for the Wicked item spawner creates a new item. To keep the runes and enchantments on a weapon you already own, select it in **Spawn Item** and choose **Show in inventory**. If you own several copies, check which one is equipped before opening **Item Editor**.

To add a new item instead, choose its quantity and, where available, its rarity. Review the selection before choosing **Add to inventory**. Some catalog entries are for viewing only.

### Preview a build

Open **Character Editor → Attributes** and allocate points. Compare the current values with the preview before choosing **Apply**. For example, increasing equip load can change your weight class without changing what you wear.

### Check construction materials

Select a builder and project level in **Construction**. The **Missing** column accounts for previous deliveries and materials in your bag and personal chests. **Get missing only** requests the remaining quantities and leaves stored materials in place.

## Карта возможностей внутренней сборки 1.1.0

Документ относится к архивной сборке. [Текущая версия и установка](../README.md#install-or-update) · [Релизы](https://github.com/gostanuck/WickedTools/releases)

Язык текста берётся из `Core.SettingsData.Language.GetValue()`. Версия 29466 содержит 12 вариантов. Названия предметов, описания и эффекты при наличии загружаются из игры. При отсутствии игрового текста может отображаться внутреннее название или ID.

Steam 1371980, публичная сборка 22928553, Unity 6000.1.15f1m1, IL2CPP v31. Проверены обёртки Il2Cpp__forsaken, Il2Cppmoon.quantum.forsaken, Il2CppQuantum.Engine и Il2CppQuantum.Deterministic. Наличие метода само по себе не подтверждает эффект при игре.

| Данные и операция | Одиночная | Кооператив | Источник и границы |
|---|---|---|---|
| Легендарная экипировка | Requires Testing | Read Only | ItemTypeExtensions.IsUpgradable и CanHaveGems, GetGemSlotCount, CanAddGem и TrySetGemSlot. Доступны уровень до 30, существующие гнёзда и временные правки базы. Родные эффекты и редкость защищены |
| Групповая правка свойств | Needs Testing | Unsupported | ItemsAPI.SetLevel, TryChangeItemRarity и ItemStatsSystem.UpdateItemStats. Уровень до 30. Временные прибавки зависят от последующих пересчётов |
| Эффекты и комплект | Read Only | Read Only | EnchantmentDataAsset.Icon, ModifierDataAsset.KeywordDataAssets и фактические гнёзда при доступности данных. Комплект определяется по совпадению имён или путей |
| Выравнивание текста | Локально | Локально | UI.Text.GetGenerationSettings, TextGenerator.Populate и GetVertices. При недоступности геометрии используется приближённый отступ |
| Назначения клавиш | Локально | Локально | Unity Input.GetKeyDown и GetKey. Действуют только для управления модом. Клавиши самой игры не меняются |
| Контекст | Supported | Read Only | ViewFrame.Active, GetQtnVerified, локальный PlayerRef, GetPlayerHero, Exists. Запись только в Local, IsOffline и одном локальном игроке |
| Каталог | Read Only | Read Only | Core.AssetCtx, HeroItemData, HeroItemDataAsset.GetName, ItemIcon. Базовый лимит определения может отличаться от лимита героя |
| Подсказки и примеры | Read Only | Read Only | Описания из игры, требования при выпадении и по экземпляру, значения ItemStatsComponent и эффекты гнёзд. При недоступной локализации возможны имя или ID. Внешний вид требует проверки |
| Редкость при выдаче | Requires Testing | Unsupported | ItemsAPI.Create с White, Blue или Purple для выбранных типов обычного оружия и брони. Уникальная редкость только из определения |
| Прогресс героя | Requires Testing | Read Only | Понижение с максимума, обнуление шкалы и сброс до уровня 1. Пороги LevelSystem и очки GetHeroAttributesPerLevel. При понижении проверяются LevelComponent и AttributeComponent, при несовпадении редактор пытается восстановить оба компонента |
| Личные предметы | Read Only | Read Only | InventoryAPI.GetInventoryItems без склада, ItemsAPI, EquipmentAPI. В меню только копия CharacterContents.Inventory |
| Выдача | Supported | Unsupported | HasRoomForItem, ItemsAPI.Create, TransferAll. Проверка суммы по GUID. В 0.5.2 проверена выдача при заполненном первом стеке |
| Количество, объединение | Supported | Unsupported | AddToStack, RemoveCountFromStack, MatchesData, RemoveItem. Подтверждённый кадр StartOfFrameSystem.Update. В 0.5.2 проверены пакет из двух стеков, возврат и объединение |
| Удаление | Requires Testing | Unsupported | CommodityAPI.CanBeDiscarded, IsKeyItem, VendorAPI.DiscardItem. Только выбранные полные стеки и экземпляры из личной сумки. Права, владелец и состояние проверяются заново |
| Перестановка | Unsupported | Unsupported | Сортировка меняет только отображение |
| Прочность | Requires Testing | Read Only | DurabilityAPI.GetAmount, GetMax, IsRepairable, RepairFull. Чтение 6 предметов подтверждено в 0.5.2. В 0.5.3 проверены фильтр и сверка результата на тестовых данных. Все предметы целые, запись не проверена |
| Misc | Requires Testing | Unsupported | В диагностической версии проверены выдача FallenEmber и сохранение при перезаходе. Для ключей и сюжетных предметов требуется подтверждение. Проверена отмена. Для предметов мира используются GetRealmItems и RealmInventoryAPI.AwardItem. Саму выдачу сюжетных предметов не проверяли |
| Зачарования | Requires Testing | Read Only | Усиление и случайная замена проверялись в предыдущих версиях. Выбор, добавление, точная замена, удаление, ползунок качества и совместное применение ещё не проверялись в игре |
| Особенность | Requires Testing | Read Only | TryGetTrait и ReplaceEnchantment с флагом replaceTrait. Изменение существующей особенности, если есть варианты |
| Гнёзда | Requires Testing | Read Only | Установка и очистка проверены ранее на двух вещах. Прогноз бонуса TryGetGemEnchantment и фактическое описание из GemEnchantment требуют сверки |
| Уровень и редкость предметов | Supported | Read Only | SetLevel, TryChangeItemRarity и RequestStatsUpdate. Проверены изменения и отмена на мече и доспехе |
| Прокачка оружия | Requires Testing | Read Only | Урон и вес после SetLevel рассчитывает ItemStatsSystem.UpdateItemStats. Предпросмотр использует копию данных и сверку текущих значений |
| Временные характеристики | Requires Testing | Read Only | Ручной ввод сохранён для брони и отдельных дополнительных параметров. Пересчёт может сбросить изменения |
| Герой | Requires Testing | Read Only | Свободные очки распределяет SpendAttributes. Перенос готовится на копии AttributeComponent с проверкой бюджета и повторным чтением |
| Руны оружия | Requires Testing | Unsupported | «Редактор вещей» → «Руны». Установка, замена и возврат в сумку, включая встроенные руны. Перенос и обмен через RunesAPI.Weapon.SwapRunes, открытие через CanUnlockSlot и UnlockSlot. Мод сверяет экземпляр оружия, слоты и количество возвращённых рун |
| Вспомогательные руны | Requires Testing | Unsupported | Установка, замена, снятие, извлечение в сумку через ExtractRune с проверкой количества, перенос и обмен. Открытие слотов №3 и №4 через CanUnlockSlot и UnlockSlot. При наведении видны описание, расход ресурсов и номер занятого слота |
| Опыт и износ | Requires Testing | Unsupported | LevelSystem.AddXP и DurabilityAPI.TryApplyDamage. Только события локального героя. В 0.5.2 обработчики вызваны с тестовыми аргументами. В 0.5.3 проверены расчёт серии ударов и счётчики вне игры. Бой не проверен |
| Добыча | Requires Testing | Unsupported | InventoryAPI.NotifyItemAdded с источником Farming. Только неизменившийся персональный обычный стек в следующем кадре. Другие источники не затронуты |
| Крафт | Requires Testing | Unsupported | EconomyAPI.GetCraftingIngredients. Изменяется копия списка для героя. Списание и отображение стоимости нужно сравнить в игре |
| Здоровье | Requires Testing | Unsupported | DamageResolverSystem.ResolveDamage и PayloadsSystem.HealthPayloadSystem.ResolveRequest. Только входящий урон и положительные эффекты для локального героя |
| Выносливость | Requires Testing | Unsupported | StatsSystem.Hero.GetStaminaCost и StaminaSystem.GetActionStaminaRecoveryMultiplier. Ситуации, в которых игра обходит эти методы, не охвачены |
| Сохранение | Read Only | Read Only | Сохранениями и автосохранением управляет игра. Мод не перезаписывает DataStore и не отправляет сетевые команды |
| Установка | Requires Permission | Requires Permission | Сначала локальная резервная копия, затем только Mods/WickedTools.dll |
