# S05 — DelusionInput + DelusionInputAsset: полный разбор действий и биндингов

> Источник: `F:\slopai\test 1\il2cpp-dump\dump.cs` (477 110 строк).
> Классы найдены по TypeDefIndex: `DelusionInputAsset` = 2800 (строка 204785), `DelusionInput` = 3488 (строка 228444).
> Вложенные интерфейсы и enum: 2796–2800, 3483–3486.
> Все RVA/Offset из дампа — для сверки, не для запуска.

---

## 1. DelusionInputAsset — структура ресурсов

### 1.1 Поля (0x10 … 0x58)

| Смещение | Поле | Тип |
|---|---|---|
| 0x10 | `asset` | `InputActionAsset` |
| 0x18 | `m_Player` | `DelusionInputAsset.Player` |
| 0x20 | `m_UI` | `DelusionInputAsset.UI` |
| 0x28 | `m_Airship` | `DelusionInputAsset.Airship` |
| 0x30 | `m_Debug` | `DelusionInputAsset.Debug` |
| 0x38 | `keyboard` | `KeyboardControl` |
| 0x40 | `controller` | `ControllerControl` |
| 0x48 | `gamepad` | `GamepadControl` |
| 0x50 | `touch` | `TouchControl` |

Класс `DelusionInputAsset` реализует интерфейсы Unity Input System: `IPlayerActions`, `IUIActions`, `IAirshipActions`, `IDebugActions` (все `OnX(InputAction.CallbackContext)`).

### 1.2 Вложенные типы

| Тип | Строки dump.cs | Callback'ов |
|---|---|---|
| `IPlayerActions` | 204569 | 20 |
| `IUIActions` | 204635 | 12 |
| `IAirshipActions` | 204677 | 17 |
| `IDebugActions` | 204734 | 15 |

---

## 2. Action maps — таблица действий

### 2.1 Player (`m_Player`, 21 действие)

| # | Действие | Callback (IPlayerActions) | Тип данных (предположительно) |
|---|---|---|---|
| 1 | Menu | `OnMenu` | Button |
| 2 | Move | `OnMove` | Vector2 |
| 3 | Look | `OnLook` | Vector2 |
| 4 | Jump | `OnJump` | Button |
| 5 | Sprint | `OnSprint` | Button |
| 6 | Crouch | `OnCrouch` | Button |
| 7 | Interact | `OnInteract` | Button |
| 8 | Inventory | `OnInventory` | Button |
| 9 | Attack | `OnAttack` | Button |
| 10 | Spell | `OnSpell` | Button |
| 11 | Item | `OnItem` | Button |
| 12 | Block | `OnBlock` | Button |
| 13 | SwitchWeapon | `OnSwitchWeapon` | Button |
| 14 | HolsterWeapon | `OnHolsterWeapon` | Button |
| 15 | SwitchSpell | `OnSwitchSpell` | Button |
| 16 | SwitchItem | `OnSwitchItem` | Button |
| 17 | KeyPresses | `OnKeyPresses` | Button |
| 18 | Map | `OnMap` | Button |
| 19 | DebugPublic | `OnDebugPublic` | Button |
| 20 | AnyGamepadButton | `OnAnyGamepadButton` | Button |
| 21 | — | — | (резерв/доп. слот) |

### 2.2 UI (`m_UI`, 12 действий)

| # | Действие | Callback (IUIActions) |
|---|---|---|
| 1 | PanelLeft | `OnPanelLeft` |
| 2 | PanelRight | `OnPanelRight` |
| 3 | PageLeft | `OnPageLeft` |
| 4 | PageRight | `OnPageRight` |
| 5 | Cancel | `OnCancel` |
| 6 | Confirm | `OnConfirm` |
| 7 | ScrollWheel | `OnScrollWheel` |
| 8 | ScrollAxis | `OnScrollAxis` |
| 9 | Inventory | `OnInventory` |
| 10 | KeyPresses | `OnKeyPresses` |
| 11 | AnyGamepadButton | `OnAnyGamepadButton` |
| 12 | ToggleLandmarks | `OnToggleLandmarks` |

### 2.3 Airship (`m_Airship`, 17 действий)

| # | Действие | Callback (IAirshipActions) |
|---|---|---|
| 1 | Move | `OnShipMove` |
| 2 | Look | `OnShipLook` |
| 3 | Boost | `OnShipBoost` |
| 4 | Exit | `OnShipExit` |
| 5 | Ascend | `OnShipAscend` |
| 6 | Descend | `OnShipDescend` |
| 7 | TiltUp | `OnShipTiltUp` |
| 8 | TiltDown | `OnShipTiltDown` |
| 9 | Interact | `OnShipInteract` |
| 10 | Reverse | `OnShipReverse` |
| 11 | RecenterCamera | `OnShipRecenterCamera` |
| 12 | KeyPresses | `OnShipKeyPresses` |
| 13 | Map | `OnShipMap` |
| 14 | DebugPublic | `OnDebugPublic` |
| 15 | Zoom | `OnZoom` |
| 16 | ScrollZoom | `OnScrollZoom` |
| 17 | AnyGamepadButton | `OnAnyGamepadButton` |

### 2.4 Debug (`m_Debug`, 15 действий)

| # | Действие | Callback (IDebugActions) |
|---|---|---|
| 1 | Debug1 | `OnDebug1` |
| 2 | Debug2 | `OnDebug2` |
| 3 | Debug3 | `OnDebug3` |
| 4 | Debug4 | `OnDebug4` |
| 5 | Debug5 | `OnDebug5` |
| 6 | Debug6 | `OnDebug6` |
| 7 | Debug7 | `OnDebug7` |
| 8 | Debug8 | `OnDebug8` |
| 9 | Debug9 | `OnDebug9` |
| 10 | Debug10 | `OnDebug10` |
| 11 | DebugSave | `OnDebugSave` |
| 12 | DebugFly | `OnDebugFly` |
| 13 | DebugPublic | `OnDebugPublic` |
| 14 | TestKeyF5 | `OnTestKeyF5` |
| 15 | TestKeyF9 | `OnTestKeyF9` |

---

## 3. DelusionInput — основной класс (MonoSingleton)

### 3.1 Ключевые публичные поля

| Поле | Тип | Назначение |
|---|---|---|
| `controls` | `InputActionAsset` | Активная asset-карта (меняется при переключении схемы) |
| `defaultNavControls` | `InputActionAsset` | Дефолтная карта для навигации |
| `playerInput` | `PlayerInput` | Основной PlayerInput (UnityEngine.InputSystem) |
| `actionMapState` | `DelusionInput.ActionMapState` | Текущее состояние карт: `Player`/`UI`/`Airship` |
| `ControlOverridesKey` | `const string = "ControlOverrides"` | Ключ PlayerPrefs для сохранения оверрайдов |
| `ps4ActionOverrides` | `List<ConsoleBindingOverride>` | Оверрайды кнопок PS4 |
| `ps4SubmitButtonOverrides` | `List<ConsoleBindingOverride>` | Оверрайды Submit на PS4 |

### 3.2 Enum `ActionMapState` (строка 228354)

```csharp
public enum ActionMapState { Player = 0, UI = 1, Airship = 2 }
```

### 3.3 Вспомогательные типы

| Тип | Строка | Поля |
|---|---|---|
| `BindingWrapperClass` | 228365 | `List<BindingSerializable> bindingList` |
| `BindingSerializable` | 228378 | `string id`, `string path`; ctor `(bindingId, bindingPath)` |
| `ConsoleBindingOverride` | 228392 | `inputAction`, `controlPath` |

### 3.4 Приватные события (~60 пар add/remove)

Основные группы событий (каждая пара `add_X`/`remove_X`):

| Событие | Группы |
|---|---|
| `Attack`, `AttackPress`, `PowerAttack`, `AttackCancelled` | бой |
| `SpellCancelled`, `BlockCancelled` | магия/защита |
| `MapToggleLandmarks` | карта |
| `GamepadDirectionsMoved`, `DirectionMovedUp/Down/Left/Right` | навигация геймпада |
| `UI*Instant` (много) | мгновенные UI-события |
| `GamepadUIStick` | стик UI |
| `Ship_*` набор | все действия дирижабля |
| `Debug1`…`Debug10`, `DebugSave` | отладка |
| `TestF5`, `TestF9` (static) | тестовые клавиши |

### 3.5 Ключевые методы

| Метод | Строка | Описание |
|---|---|---|
| `SwitchActionMap(ActionMapState)` | 229249 | Переключение между Player/UI/Airship |
| `OnMove`, `OnLook` | 229252–229255 | Обработчики движения/взгляда |
| `OnGamepadUIStick` | 229258 | Стик UI на геймпаде |
| `OnDebugPublic` | 229261 | Публичная отладка |
| `OnAnyGamepadButton` | 229264 | Любой клик геймпада |
| `OnJump`, `OnSprint` | 229267, 229270 | Прыжок/бег |
| `OnShip*` (весь набор) | 229367+ | Все действия дирижабля |
| `OnZoom`, `OnScrollZoom` | 229382, 229385 | Зум камеры дирижабля |
| `CheckGamepadInput()` | 229388 | Проверка ввода геймпада |
| `CheckCurrentControlType()` | 229391 | Определение текущего типа управления |
| `GetInputString`/`GetInputSprite` | — |Человекочитаемые строки/иконки для биндингов |
| `StoreControlOverrides`/`LoadControlOverrides`/`ResetAllOverrides` | — | Сохранение/загрузка/сброс оверрайдов |
| `SpecialInventoryUIBind`/`SpecialInventoryUIReset` | — | Особые бинды инвентаря |
| `DelayedInteract` (iterator `<DelayedInteract>d__276`) | 228406 | Отложенное взаимодействие |
| `ApplyBindingOverrides(Dictionary<Guid,string>)` | — | Применение оверрайдов к биндингам |

### 3.6 Схемы управления

- `m_KeyboardMouseSchemeIndex` — индекс текущей клавиатурно-мышечной схемы
- `m_ControllerSchemeIndex` — индекс текущей контроллерной схемы

Переключение между ними меняет активный `InputActionAsset` через `controls`.

---

## 4. Заметки для тач-управления

1. **4 action maps** — чёткая граница: `Player` (основное), `UI` (меню/инвентарь), `Airship` (дирижабль), `Debug`.
2. **`ActionMapState`** переключается методом `SwitchActionMap` — для тач-режима можно оставить `Player` по умолчанию и переключать на `UI` при открытии меню.
3. **Поля `moveInput`, `shipMoveInput`, `lookValue`, `shipLookValue`, `gamepadUIStickInput`** — это те, что заполняются из тач-жестов (виртуальный стик).
4. **`ps4ActionOverrides` / `ps4SubmitButtonOverrides`** — уже есть механизм оверрайдов кнопок; для тач-кнопок можно использовать аналогичный паттерн.
5. **`TouchControl`** поле в `DelusionInputAsset` (0x50) — уже зарезервировано под тач-ввод; вероятно, содержит отдельный набор биндингов.
6. **`CheckCurrentControlType()`** — определяет текущий тип ввода; для мобильного нужно добавить ветку `Touch`.
7. **`ControlOverridesKey = "ControlOverrides"`** — PlayerPrefs-ключ; тач-раскладку можно сохранять отдельно.
8. **`DelayedInteract`** — итератор с задержкой; для тач-тапов по объектам может пригодиться аналогичный механизм.