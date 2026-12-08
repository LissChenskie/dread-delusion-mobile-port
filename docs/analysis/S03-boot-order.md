# S03: Порядок загрузки игры (DelusionPreBoot / DelusionBoot / RuntimeInitializeOnLoads)

Дата: 2026-12-08. Инструменты: `docs/index/classes.tsv`, потоковый поиск по `il2cpp-dump/dump.cs`, `stringliteral.json`, `script.json`.
Полные тела: `tmp/extract_boot.py`, результаты — `tmp/boot_bodies.txt`, `tmp/scene_body.txt` (в git не коммитятся; ключевые фрагменты приведены ниже).

## 1. Что найдено

### 1.1. RuntimeInitializeOnLoads.json — отсутствует
В `il2cpp-dump/` нет `RuntimeInitializeOnLoads.json` (только `dump.cs`, `script.json`, `stringliteral.json`, `il2cpp.h`, `config.json`, `assembly-csharp.cs`, `DummyDll/`). Вывод: Il2CppDumper не создал файл для этой сборки. Данные о рантайм-инициализации приходится искать косвенно (атрибуты + строковые литералы).

### 1.2. Класс `DelusionBoot` в дампе отсутствует
- В `classes.tsv` нет типа `DelusionBoot` (есть только enum `DelusionPreBoot.State` = 3567, строка 233427; class `DelusionPreBoot` = 3568, строка 233437).
- Строковый литерал `"DelusionBoot"` есть в `stringliteral.json` (адрес `0x24FA498`) и `script.json` (ScriptString, address 38773912), но в `ScriptMethod`/`ScriptMetadata` соответствующего метода нет.
- Вывод: `"DelusionBoot"` — вероятно, имя **сцены** (boot-уровня), а не managed-типа. Сцены в il2cpp-дампе не видны, прямую связь сцена → `DelusionBoot` из дампа установить нельзя.

### 1.3. Атрибуты `RuntimeInitializeOnLoadMethod` в дампе (4 шт.)
| Строка | Класс | Метод | Приоритет |
|---|---|---|---|
| 214012 | `CheatManager` (TypeDefIndex 3092, строка 213992) | `static void OnStartup()` | 0 |
| 246952 | Input-система (RVA 0x164C130) | `static void RunInitializeInPlayer()` | 4 |
| 246962 | Input-система (RVA 0x164C090) | `static void RunInitialUpdate()` | 1 |
| 443502 | `ScriptableRuntimeReflectionSystem` (UnityEngine.CoreModule, TypeDefIndex 718) | `static void ScriptingDirtyReflectionSystemInstance()` | 0 |

Оба Input-метода (246952/246962) рядом с `InitializeInPlayer(IInputRuntime, InputSettings)` — это Unity Input System (`unity-y-input`, `%up` в строках рядом), к игре не относятся.
Игровой: только `CheatManager.OnStartup` (приоритет 0).

## 2. Ключевые типы загрузки (Assembly-CSharp.dll)

### 2.1. DelusionPreBoot (3568, строка 233437) — MonoBehaviour
Поля: `nextScene` (string, SerializeField), `sceneLoadOp` (AsyncOperation), `state` (State), константы FixedTimestep30Hz/60Hz.
Методы: `Awake`, `Start`, `Update`, `AuxilliaryInitializationsComplete()`, `Platform_OnInitialized()`, `SetResolutionForConsoleHardware()`, `SetFixedTimeStepForPlatform()`.
Enum `DelusionPreBoot.State` (3567): `Start=0, Initialized=1, Complete=2`.
Роль: пре-бутстрап-сцена; после инициализации (включая платформенную и разрешение под консольное железо) грузит `nextScene` через `AsyncOperation` (см. `sceneLoadOp`).

### 2.2. DelusionManager (3507, строка 230349) — MonoSingleton
Ключевые методы загрузки/состояния: `Init()`, `UpdateState(GameState)`, `StartGame(string sceneName)`, `StartGame_AfterLoad()`, `NewGameStarted()`, `ReturnToTitle()`, `GameReset()`, `RepositionPlayer(...)`, `DelayedRespawn(...)` (IEnumerator).
Enum `DelusionManager.GameState` (3503, строка 230240): PREGAME=0, SCENE_SWITCH=1, RUNNING=2, CHARPANELS=3, SPEECH=4, PAUSED=5, ROLL=6, REST=7, BOOK=8, PLAYER_DISABLED=9, FORCED_LOOK=10, CINEMATIC=11, CINEMATIC_FULLSPEED=12.
Роль: центральный singleton геймплея; `Init()` — инициализация, `StartGame`/`StartGame_AfterLoad` — переход в игру.

### 2.3. DelusionSceneControl (3589, строка 234376) — MonoSingleton
Методы: `Init()`, `BootGame()`, `LoadAdditiveScene(string)`, `FadeAndLoadScene(string)`, `LoadSceneAndSetActive(string)`, `OnLoadOperationComplete(AsyncOperation)`, корутины `AfterLoadAndFade`, `FadeAndSwitchScenes`, `ActivateSceneSwitchDelay`, `DelayedAudioAdd`.
Роль: управление загрузкой/переключением сцен (fade, additive).

### 2.4. GameSettings (3590, строка 234451)
Плоский набор настроек (язык, разрешение, звук, FOV и т.д.); `DelusionLanguage` (3591): English=0, French=1, German=2, Spanish=3.

## 3. Реконструированный порядок загрузки

```
[Сцена "DelusionBoot" — boot-уровень]
  └─ DelusionPreBoot (MonoBehaviour)
       Awake → Start → Update
         state: Start → Initialized → Complete
         AuxilliaryInitializationsComplete() — проверка инициализации
         Platform_OnInitialized() — платформенная инициализация
         SetResolutionForConsoleHardware() / SetFixedTimeStepForPlatform()
       → грузит nextScene (AsyncOperation, поле sceneLoadOp)

[Следующая сцена]
  └─ DelusionManager.Init()
       GameState: PREGAME → RUNNING
       StartGame(sceneName) → StartGame_AfterLoad() → NewGameStarted()
  └─ DelusionSceneControl.Init() / BootGame()
       загрузка/переключение сцен (FadeAndLoadScene, LoadSceneAndSetActive)

[Игровая сессия]
  GameState: RUNNING / CHARPANELS / SPEECH / PAUSED / ...
```

Дополнительно: `CheatManager.OnStartup` ([RuntimeInitializeOnLoadMethod(0)]) — ранняя инициализация читов.

## 4. Выводы для портирования
- `DelusionPreBoot` — точка входа игры: его Awake/Start/Update и поле `nextScene` определяют последовательность сцен. При порте на Android нужно проверить, что boot-сцена и `nextScene` корректно мапятся на Android-пайплайн.
- `Platform_OnInitialized` / `SetResolutionForConsoleHardware` — платформенно-зависимый код; для Android-порта это главный кандидат на переиспользование/замену.
- `DelusionManager.StartGame(sceneName)` и `DelusionSceneControl.LoadSceneAndSetActive` — точки загрузки уровней; при порте важно сохранить порядок вызовов `Init → StartGame → StartGame_AfterLoad → NewGameStarted`.
- `RuntimeInitializeOnLoads.json` недоступен — порядок статических инициализаторов придётся выводить из атрибутов (как сделано выше) и, при необходимости, из бинарного анализа.