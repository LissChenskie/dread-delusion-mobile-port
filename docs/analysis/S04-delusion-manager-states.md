# S04 — DelusionManager: состояния игры и точки входа

> Источник: `il2cpp-dump\dump.cs`, строки 230349–230632.
> Assembly-CSharp.dll (Image 2, firstTypeDefIndex=2790).

## 1. Базовый класс MonoSingleton<T>

```csharp
public abstract class MonoSingleton<T> : MonoBehaviour // TypeDefIndex: 3433
```

- `public static T instance;` — глобальный экземпляр.
- `public static T Instance { get; }` — ленивый геттер (generic instantiation).
- `protected void Awake()` — стандартная инициализация синглтона.
- `public virtual void Init()` — виртуальный инициализатор (DelusionManager переопределяет, RVA 0x3E1C30).
- `public virtual void OnDestroy()`, `protected void .ctor()`.

**Вывод:** DelusionManager — классический Unity-синглтон. Инициализация через `Init()`, которую вызывает `DelusionPreBoot` (S03).

## 2. DelusionManager — ключевые поля

| Поле | Тип | Offset | Назначение |
|---|---|---|---|
| `currentGameState` | `GameState` | 0x20 | Текущее состояние игры |
| `OnGameStateChanged` | `Events.EventGameState` | 0x28 | Событие смены состояния (UnityEvent) |
| `OnWorldStateChange` | `Action` | 0x30 | Смена состояния мира |
| `OnNewGame` | `Action` | 0x38 | Новая игра |
| `OnGameReset` | `Action` | 0x40 | Сброс игры |
| `OnDemoTimerDisabled` | `Action` | 0x48 | Таймер демо отключён |
| `gameSpeedWhenPaused` | `float` | 0x50 | Скорость на паузе |
| `gameSpeedCharPanels` | `float` | 0x54 | Скорость в панелях персонажа |
| `gameInputEnabled` | `bool` | 0x58 | Ввод включён |
| `player` | `GameObject` | 0x60 | Игрок |
| `playerCamera` | `Camera` | 0x70 | Камера игрока |
| `cc` | `CharacterController` | 0x78 | Компонент движения |
| `playerMove` | `PlayerMove` | 0x80 | Скрипт перемещения |
| `playerLook` | `PlayerLook` | 0x88 | Скрипт обзора |
| `debugCheatMode` | `bool` | 0x98 | Режим читов |
| `noGravityCheat` | `bool` | 0x99 | Нет гравитации |
| `godMode` | `bool` | 0x9A | Бессмертие |
| `quickStartingGame` | `bool` | 0x9B | Быстрый старт |
| `screenshotMode` | `bool` | 0x9C | Режим скриншотов |
| `debugMode` | `bool` | 0x9D | Отладка |
| `demoMode` | `bool` | 0x9E | Демо |
| `hardMode` | `bool` | 0x9F | Харткор |
| `simulateLowFramerate` | `bool` | 0xA0 | Эмуляция низкого FPS |
| `minFramerate` | `int` | 0xA4 | Мин. FPS |
| `maxFramerate` | `int` | 0xA8 | Макс. FPS |
| `altStart` | `bool` | 0xAC | Альтернативный старт |
| `demoLevel` | `DemoLevel` | 0xB0 | Уровень демо |
| `waitingForGameToStart` | `bool` | 0xB8 | Ожидание старта игры |
| `savingDisabled` | `bool` | 0xB9 | Сохранения отключены |
| `sceneryCamera` | `Camera` | 0xC0 | Камера пейзажа |
| `zoomOverTime` | `bool` | 0xD0 | Плавный зум |
| `zoomOverTimeTgt` | `float` | 0xD4 | Цель зума |
| `zoomVel` | `float` | 0xD8 | Скорость зума |
| `TestingFrameRate` | `static bool` | 0x0 | Тест FPS |
| `PlayerRepositionCompleted` | `static Action` | 0x8 | Событие завершения перемещения игрока |

**Свойство:** `public DelusionManager.GameState CurrentGameState { get; set; }` — публичная обёртка над приватным полем.

## 3. GameState — состояния игры

```csharp
public enum DelusionManager.GameState // TypeDefIndex: 3503
```

| Значение | Число | Описание |
|---|---|---|
| `PREGAME` | 0 | До начала игры (меню, загрузка) |
| `SCENE_SWITCH` | 1 | Переход между сценами |
| `RUNNING` | 2 | Игра запущена, активный геймплей |
| `CHARPANELS` | 3 | Открыты панели персонажа (инвентарь, квесты) |
| `SPEECH` | 4 | Диалог/разговор |
| `PAUSED` | 5 | Пауза |
| `ROLL` | 6 | Анимация переката |
| `REST` | 7 | Отдых (восстановление) |
| `BOOK` | 8 | Чтение книги |
| `PLAYER_DISABLED` | 9 | Игрок отключён (скриптовый контроль) |
| `FORCED_LOOK` | 10 | Принудительный взгляд (камера управляется скриптом) |
| `CINEMATIC` | 11 | Кинематографический режим |
| `CINEMATIC_FULLSPEED` | 12 | Кинематограф на полной скорости |

**Событие смены состояния:**
```csharp
public Events.EventGameState OnGameStateChanged; // 0x28
```
`Events.EventGameState : UnityEvent<DelusionManager.GameState, DelusionManager.GameState>` (TypeDefIndex 3473) — передаёт текущее и предыдущее состояние. Связан метод `GameStateChanged(...)` (строка 225876, в `DelusionInput` или другом слушателе).

## 4. DemoLevel — уровни демо

```csharp
public enum DelusionManager.DemoLevel // TypeDefIndex: 3504
```

| Значение | Число |
|---|---|
| `OpenWorldDemo` | 0 |
| `PlayerHouseDemo` | 1 |

## 5. CharWorldState — состояния мира

```csharp
public enum CharWorldState // TypeDefIndex: 3630
```

| Значение | Число |
|---|---|
| `NewGame` | 0 |
| `InqCell` | 1 |
| `Tutorial` | 2 |
| `CharQuests` | 3 |
| `MidGame` | 4 |
| `LateGame` | 5 |
| `Ending` | 6 |
| `GameComplete` | 7 |

**Событие смены:** `public Action OnWorldStateChange;` (0x30). Методы: `ChangeWorldState(CharWorldState)`, `GetWorldState()`.

## 6. Ключевые методы DelusionManager

### 6.1. Инициализация и жизненный цикл

| Метод | RVA | Назначение |
|---|---|---|
| `Init()` | 0x3E1C30 | Переопределённый `Init()` из MonoSingleton. Точка входа для настройки менеджера |
| `Update()` | 0x3E44E0 | Ежекадровый тик (zoom, пауза, демо-таймер) |
| `OnDestroy()` | 0x3E21E0 | Очистка при уничтожении |
| `.ctor()` | 0x3E4610 | Конструктор |
| `get_CurrentGameState()` | 0x388480 | Геттер свойства |
| `set_CurrentGameState(value)` | 0x3E4830 | Сеттер (инкапсулирует логику смены состояния) |

### 6.2. Смена состояния игры

| Метод | RVA | Назначение |
|---|---|---|
| `UpdateState(DelusionManager.GameState state)` | 0x3E4410 | Смена текущего состояния игры |
| `GameReset()` | 0x3DF740 | Сброс игры |
| `ReturnToTitle()` | 0x3E2F30 | Возврат в титульное меню |

### 6.3. Запуск игры

| Метод | RVA | Назначение |
|---|---|---|
| `StartGame(string sceneName)` | 0x3E3760 | Запуск игры с загрузкой сцены |
| `StartGame_AfterLoad()` | 0x3E3690 | Продолжение запуска после загрузки сцены |
| `NewGameStarted()` | 0x3E21C0 | Уведомление о начале новой игры (событие `OnNewGame`) |
| `DelayedDataRefresh()` | 0x3DF070 | Отложенное обновление данных (ивент-стейт машина `<DelayedRespawn>d__83`) |
| `RepositionPlayer(Transform newPos, bool lockPlayerDuringLoad)` | 0x3E2AE0 | Перемещение игрока (ивент-стейт машина `<DelayedRespawn>d__83`) |

### 6.4. Управление состоянием мира

| Метод | RVA | Назначение |
|---|---|---|
| `ChangeWorldState(CharWorldState newState)` | 0x3DE130 | Смена состояния мира |
| `GetWorldState()` | 0x3DFEE0 | Получение текущего состояния мира |
| `ChangeWorldState` → `OnWorldStateChange` | — | Событие оповещает слушателей |

### 6.5. Управление игроком

| Метод | RVA | Назначение |
|---|---|---|
| `GetPlayer(bool getCamera)` | 0x3DFB50 | Получить игрока (опционально с камерой) |
| `RefreshPlayer()` | 0x3E2A30 | Обновить ссылки на игрока |
| `PlayerForcedLook(Transform lookAt)` | 0x3E2920 | Принудительный взгляд на цель |
| `CancelPlayerForcedLook()` | 0x3DDEF0 | Отменить принудительный взгляд |
| `DisablePlayerDamageTrig()` | 0x3DF2E0 | Отключить триггер урона игрока |
| `EnablePlayerDamageTrig()` | 0x3DF380 | Включить триггер урона игрока |
| `PlayerCameraZoom(float multiplier, bool returnToDefault, bool overTime)` | 0x3E2790 | Зум камеры игрока |

### 6.6. Камера и кинематографики

| Метод | RVA | Назначение |
|---|---|---|
| `EnableWorldCinematics(bool cinemaIsActive, bool gameSpeedFull, bool blocksRegionLoading)` | 0x3DF420 | Включение кинематографического режима |
| `ChangeCameraFOV()` | 0x3DE050 | Изменение угла обзора |
| `ReturnFOVToDefault()` | 0x3E2DB0 | Сброс FOV к значению по умолчанию |
| `SetPlayerFOV(float fov)` | 0x3E34A0 | Установить FOV игрока |
| `ReturnSceneryCamera()` | 0x3E2E50 | Вернуть камеру пейзажа |
| `UpdateFOVZoomOverTime()` | 0x3E4370 | Плавное изменение FOV/зума |

### 6.7. Демо-режим

| Метод | RVA | Назначение |
|---|---|---|
| `DisableDemoTimer()` | 0x3DF2C0 | Отключить таймер демо (событие `OnDemoTimerDisabled`) |
| `DemoComplete()` | 0x3DF1F0 | Завершение демо |
| `DemoCompleteTimer()` | 0x3DF180 | Ивент-стейт машина `<DemoCompleteTimer>d__112` |

### 6.8. Ачивки Steam

| Метод | RVA | Назначение |
|---|---|---|
| `CheckSteamAchievement(string achievementId)` | 0x3DE5B0 | Проверка ачивки |
| `TriggerSteamAchievement(string achievementId)` | 0x3E4220 | Триггер ачивки Steam |
| `ClearSteamAchievements()` | 0x3DE8A0 | Очистка ачивок |
| `CheckItemIsAchievement(ItemInstance itemToCheck)` | 0x3DE440 | Проверка предмета как ачивки |
| `CheckUpgradeIsAchievement(ItemInstance itemToCheck)` | 0x3DE6B0 | Проверка улучшения как ачивки |
| `TriggerSteamAchievement_OnceOnly(string achieveID, string correspondingFact)` | 0x3E4140 | Ачивка только один раз + факт |
| `TriggerSteamAchievement_AndFact(string achieveID, string correspondingFact)` | 0x3E4010 | Ачивка + факт |
| `TriggerSteamAchievement_IfFact(string achieveID, string factToCheck, bool factValueNeeded)` | 0x3E4090 | Ачивка при наличии факта |
| `TriggerAchievement(string achieveID)` | 0x3E3E20 | Внутренний триггер ачивки |
| `AchieveHardMode()` | 0x3DDEA0 | Ачивка за хардкор |

### 6.9. Отладка и читы

| Метод | RVA | Назначение |
|---|---|---|
| `ToggleCheatMode()` | 0x3E3A40 | Вкл/выкл режим читов |
| `ToggleDebugMode()` | 0x3E3BE0 | Вкл/выкл режим отладки |
| `ToggleAltStart()` | 0x3E38D0 | Вкл/выкл альтернативный старт |
| `ResetCheatModes()` | 0x3E2D60 | Сброс читов |
| `ResetAllAchievements()` | 0x3E2CD0 | Сброс всех ачивок |
| `GodMode()` | 0x3E1B00 | Вкл/выкл бессмертия |
| `DebugNoGravity()` | 0x3DEC30 | Чит: нет гравитации |
| `DebugSpawn()` | 0x3DEF50 | Отладочный спавн |
| `DebugConsole()` | 0x3DE8C0 | Отладочная консоль |
| `DebugSave()` | 0x3DEE50 | Отладочное сохранение |
| `DebugCharCreate()` | 0x355980 | Отладочная генерация персонажа |
| `GiveQuestCheat()` | 0x3E17E0 | Выдать квест-чит |
| `GiveAllItemCheats()` | 0x3DFF30 | Выдать все предметы |
| `GiveItemCheat(string itemID, ItemRarity rarity, int amt, bool rarityMatters)` | 0x3E16F0 | Выдать предмет |
| `ScreenshotDebugMode()` | 0x3E2FB0 | Режим скриншотов |
| `CheckFactsInLog()` | 0x3DE2A0 | Проверка фактов в логе |
| `SetBasicFact()` | 0x3E30B0 | Установить базовый факт |
| `SetPlayTestStats(CharacterStats stats)` | 0x3E3280 | Установить тестовые статы |
| `ToggleObjectArray(GameObject[] array, bool isOn)` | 0x3E3D50 | Вкл/выкл массив объектов |

### 6.10. Прочее

| Метод | RVA | Назначение |
|---|---|---|
| `PassTime()` | 0x3E2740 | Пропустить время |
| `FramerateTestLocation()` | 0x3DF650 | Тестовая локация для проверки FPS |
| `ReturnSavingDisabled()` | 0x3E2E40 | Вернуть статус отключения сохранений |
| `CheckHardMode()` | 0x3DE390 | Проверить хардкор |
| `SetHardMode(DifficultyMode difficulty)` | 0x3E31B0 | Установить уровень сложности |
| `add_PlayerRepositionCompleted(Action value)` | 0x3E46B0 | Подписка на событие перемещения |
| `remove_PlayerRepositionCompleted(Action value)` | 0x3E4770 | Отписка от события перемещения |

## 7. Выводы

1. **DelusionManager** — центральный синглтон игры (MonoSingleton), управляющий состояниями игры (GameState), состоянием мира (CharWorldState), игроком, камерой, демо-режимом и ачивками Steam.

2. **GameState (13 состояний)** определяет, что активно в игре: от PREGAME до CINEMATIC_FULLSPEED. Смена состояния проходит через `UpdateState()`, которая инкапсулирована в сеттере `CurrentGameState`.

3. **Точки входа:**
   - `Init()` — инициализация синглтона (вызывается из DelusionPreBoot).
   - `StartGame(string sceneName)` / `StartGame_AfterLoad()` — запуск игры.
   - `UpdateState(GameState)` — смена состояния.
   - `ReturnToTitle()` — выход в меню.

4. **События** (Action/UnityEvent) позволяют другим системам реагировать на изменения: `OnGameStateChanged`, `OnWorldStateChange`, `OnNewGame`, `OnGameReset`, `OnDemoTimerDisabled`, `PlayerRepositionCompleted`.

5. **Для мобильной порты критично:** `Update()` (кадровый цикл), `UpdateState()` (смена состояний), `StartGame()`/`StartGame_AfterLoad()` (запуск), `GetPlayer()`/`RefreshPlayer()` (ссылки на игрока), `RepositionPlayer()` (перемещение).