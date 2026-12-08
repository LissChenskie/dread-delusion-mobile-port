# STATE — Dread Delusion Mobile Port

> Файл переживает компакцию контекста. Обновлять в конце каждой сессии.
> Всё знание держать здесь и в docs/, а не в чате.

## current

- **next:** `S08` — Сейвы: `ISaveable`, `SaveSlot`, `UserData`, `Profiles` → формат и пути (`persistentDataPath`)
- **done:** `S01`, `S02`, `S03`, `S04`, `S05`, `S06`, `S07`
- **blocked:** *(нет)*

## artifacts

### Готовое (не пересоздавать)

| Что | Путь | Размер |
|---|---|---|
| `dump.cs` | `F:\slopai\test 1\il2cpp-dump\dump.cs` | 21.8 MB / 477 110 строк |
| `il2cpp.h` | `F:\slopai\test 1\il2cpp-dump\il2cpp.h` | 31.6 MB |
| `script.json` | `F:\slopai\test 1\il2cpp-dump\script.json` | 66 MB |
| `stringliteral.json` | `F:\slopai\test 1\il2cpp-dump\stringliteral.json` | 1.4 MB |
| `DummyDll\` | `F:\slopai\test 1\il2cpp-dump\DummyDll\` | — |
| `gh.exe` v2.65.0 | `F:\slopai\test 1\tools\gh\bin\gh.exe` | — |
| `Il2CppDumper.exe` v6.7.46 | `F:\slopai\test 1\tools\Il2CppDumper\Il2CppDumper.exe` | — |

### Создано в S01

| Что | Путь |
|---|---|
| Скрипт окружения | `F:\slopai\test 1\env.ps1` |
| Факты | `F:\slopai\test 1\FACTS.md` |
| Роадмап | `F:\slopai\test 1\ROADMAP.md` |
| Состояние | `F:\slopai\test 1\STATE.md` |
| Кэш/папки F: | `tmp\`, `cache\`, `config\`, `data\`, `extracted\`, `docs\` |
| Репо: доки | `F:\slopai\test 1\dread-delusion-mobile-port\docs\` (`analysis\`, `index\`) |
| Репо: tools | `F:\slopai\test 1\dread-delusion-mobile-port\tools\` |
| Репо: gitignore | `F:\slopai\test 1\dread-delusion-mobile-port\.gitignore` |

### Создано в S02

| Что | Путь | Размер |
|---|---|---|
| `classes.tsv` | `F:\slopai\test 1\docs\index\classes.tsv` | 10662 строки |
| `assemblies.md` | `F:\slopai\test 1\docs\index\assemblies.md` | 63 сборки |
| `build_index.py` | `F:\slopai\test 1\tools\build_index.py` | — |
| Копии в репо | `dread-delusion-mobile-port\docs\index\` | — |

### Создано в S03

| Что | Путь |
|---|---|
| Анализ загрузки | `F:\slopai\test 1\tmp\S03-boot-order.md` |
| Копия в репо | `dread-delusion-mobile-port\docs\analysis\S03-boot-order.md` (commit `0b57a28`) |
| Скрипт извлечения тел | `F:\slopai\test 1\tmp\extract_boot.py` |
| Тела типов | `F:\slopai\test 1\tmp\boot_bodies.txt`, `tmp\scene_body.txt`, `tmp\settings_body.txt` |

### Создано в S04

| Что | Путь |
|---|---|
| Анализ DelusionManager | `F:\slopai\test 1\dread-delusion-mobile-port\docs\analysis\S04-delusion-manager-states.md` (commit `5b94826`) |
| Полный вывод DelusionManager | `F:\slopai\test 1\tmp\S04-delusionmanager-full.md` (284 строки) |
| Скрипт извлечения | `F:\slopai\test 1\tmp\extract_dm_full.py` |

### Создано в S05

| Что | Путь |
|---|---|
| Анализ DelusionInput + DelusionInputAsset | `dread-delusion-mobile-port\docs\analysis\S05-delusion-input-actions.md` |

### Создано в S06

| Что | Путь |
|---|---|
| Анализ Steam & Android hooks | `dread-delusion-mobile-port/docs/analysis/S06-steam-android-hooks.md` |

### Создано в S07

| Что | Путь | Размер |
|---|---|---|
| Анализ GameSettings + URP/quality | `dread-delusion-mobile-port/docs/analysis/S07-gamesettings-urp-quality.md` | — |
| Временный файл извлечения | `F:\slopai\test 1\tmp\S07-gamesettings.txt` | 190 строк |
| Скрипт извлечения | `F:\slopai\test 1\tmp\extract_gamesettings.py` | — |

## notes

- `gh` **не авторизован**. `gh auth login` **не запускать** — висит и падает.
- `git push` работает через сохранённый Windows-credential (remote `origin` = `https://github.com/LissChenskie/dread-delusion-mobile-port.git`).
- Для GitHub API — PAT / `GH_TOKEN` через `Invoke-RestMethod`, не через `gh api`.
- `websearch` не работает (пустой ответ). Только `webfetch` к `api.github.com` / `raw.githubusercontent.com`.
- Диск `C:` не трогать. Всё состояние на `F:\slopai\test 1\`.
- Unity / .NET SDK локально не ставить; APK — только GitHub Actions.
- `dump.cs` / `script.json` / `il2cpp.h` **не читать целиком** — только `Select-String` с фильтром или потоковый скрипт в файл.
- IL2CPP не отдаёт тела методов: только сигнатуры, поля, RVA.
- Лимит сессии ≤ 20 вызовов инструментов; при нехватке контекста — сразу обновить этот файл и завершиться.

## last_session

**S07 — GameSettings + URP/quality (завершена).**
- Извлечён класс `GameSettings` (234451): 18 полей конфигурации (язык, разрешение, FPS, яркость, громкость, ретро-режимы).
- Проанализирован `QualitySettings` Unity: shadowmask, vSync, antiAliasing, ColorSpace.
- Извлечён `UniversalRenderPipelineAsset`: 50+ параметров URP (render scale, shadows, lights, HDR, MSAA).
- Созданы рекомендации для Samsung A51: render scale 0.6–0.75, HDR off, shadows off/low, SRP Batcher on.
- Записано в `docs/analysis/S07-gamesettings-urp-quality.md`.

**S06 — Steam & Android hooks analysis (завершена).**
- Изучен `DelusionSteam` (TypeDefIndex 3597): `Init()`, `CheckSteamAchievement`, `OnDestroy`. Требуется стаб на Android.
- Подтверждена поддержка Android в `Kittehface.Framework20` (`SupportedPlatform.Android = 12`).
- Обнаружен класс `AndroidSKUInfo` (TypeDefIndex 9759) в `Kittehface.Build`, содержащий `apkName`.
- `AchievementData` содержит поле `androidID`, что позволяет маппить ачивки нативно.
- Записано в `docs/analysis/S06-steam-android-hooks.md`.

**S05 — DelusionInput + DelusionInputAsset (завершена).**
- Извлечены все 4 action maps из `DelusionInputAsset`: Player (21 действие), UI (12), Airship (17), Debug (15).
- Поля `DelusionInput`: `controls`, `defaultNavControls`, `playerInput`, `actionMapState`, `ControlOverridesKey`, `ps4ActionOverrides`/`ps4SubmitButtonOverrides`.
- Enum `ActionMapState`: `Player=0`, `UI=1`, `Airship=2`.
- ~60 событий add/remove (бой, магия, дирижабль, UI, отладка), ключевые методы: `SwitchActionMap`, `OnMove`/`OnLook`, `OnShip*`, `OnZoom`, `CheckGamepadInput`, `CheckCurrentControlType`, `ApplyBindingOverrides`.
- Схемы: `m_KeyboardMouseSchemeIndex`, `m_ControllerSchemeIndex`.
- Заметки для тач-управления: 8 пунктов (виртуальные стики, TouchControl-поле, оверрайды, DelayedInteract).
- Записано в `docs/analysis/S05-delusion-input-actions.md`, закоммичено и запушено.

**S04 — DelusionManager (завершена).**
- Извлечён полный класс `DelusionManager` (строки 230349–230632, 284 строки): 30+ полей, 50+ методов, свойство `CurrentGameState`.
- `GameState` — 13 состояний (PREGAME=0 … CINEMATIC_FULLSPEED=12). Событие `OnGameStateChanged` = `UnityEvent<GameState, GameState>`.
- `CharWorldState` — 8 состояний мира (NewGame=0 … GameComplete=7). Методы `ChangeWorldState()`/`GetWorldState()`.
- `DemoLevel` — 2 уровня демо (OpenWorldDemo, PlayerHouseDemo).
- Точки входа: `Init()` (переопределён из MonoSingleton), `StartGame(string)`/`StartGame_AfterLoad()`, `UpdateState()`, `ReturnToTitle()`.
- Базовый класс `MonoSingleton<T>` (TypeDefIndex 3433): static `instance`, ленивый `Instance`, виртуальный `Init()`.
- Записано в `docs/analysis/S04-delusion-manager-states.md`, push (HEAD == origin/main, commit `5b94826`).

**S03 — порядок загрузки игры (завершена).**
- `RuntimeInitializeOnLoads.json` отсутствует; порядок инициализации восстановлен по атрибутам: `CheatManager.OnStartup` (RuntimeInitializeOnLoadMethod(0), строка 214012) — единственный игровой.
- `DelusionBoot` — не тип, а строковый литерал (вероятно имя boot-сцены); в дампе нет.
- Ключевые типы: `DelusionPreBoot` (3568, Awake/Start/Update, `nextScene`, state Start→Initialized→Complete), `DelusionManager` (3507, Init/StartGame/StartGame_AfterLoad, GameState 13 состояний), `DelusionSceneControl` (3589, BootGame/LoadSceneAndSetActive), `GameSettings` (3590), `DelusionLanguage` (3591).
- Реконструирован порядок загрузки, записан в `docs/analysis/S03-boot-order.md`, push (HEAD == origin/main, commit `0b57a28`).

**S02 — индекс дампа (завершена).**
Создан `tools/build_index.py` — потоковый скрипт для индексации `dump.cs`.
Извлечено 10662 типа из 63 сборок. `Assembly-CSharp.dll` содержит 957 типов (firstTypeDefIndex=2790).
Ключевые типы: `DelusionInputAsset` (2800, строка 204785), `PlayerLook` (2881), `PlayerMove` (2884), `DialogueTree` (2982), `DelusionInput` (3488), `DelusionManager` (3507), `DelusionPreBoot` (3568).
Файлы `classes.tsv` и `assemblies.md` скопированы в репо, закоммичено и запушено (commit `9bc7aa3`).

**S01 — bootstrap (завершена).**
Создан `env.ps1` (все TEMP/TMP/XDG/NUGET/DOTNET/PIP/npm пути на `F:`, `GIT_TERMINAL_PROMPT=0`, `GH_PROMPT_DISABLED=1`, телеметрия off, `tools\gh\bin` в PATH).
Записаны `FACTS.md` и `ROADMAP.md`. В репо созданы `docs/`, `docs/analysis/`, `docs/index/`, `tools/` и `.gitignore`.
Документы скопированы в `docs/`, закоммичено и запушено в `main`.

## changelog

| Дата | Сессия | Результат |
|---|---|---|
| 2026-12-08 | S07 | GameSettings (18 полей) + URP Pipeline Asset (50+ параметров) + рекомендации A51 (render scale 0.6–0.75, shadows off, SRP Batcher) — `docs/analysis/S07-gamesettings-urp-quality.md` |
| 2026-12-08 | S05 | DelusionInput/DelusionInputAsset: 4 action maps (Player 21 / UI 12 / Airship 17 / Debug 15), поля, события, методы, тач-заметки — `docs/analysis/S05-delusion-input-actions.md` |
| 2026-12-08 | S04 | DelusionManager: состояния (GameState 13, CharWorldState 8), методы, точки входа — `docs/analysis/S04-delusion-manager-states.md`, push (commit `5b94826`) |
| 2026-12-08 | S03 | Анализ порядка загрузки: `docs/analysis/S03-boot-order.md` в репо, push (commit `0b57a28`) |
| 2026-12-08 | S02 | Индекс дампа: `classes.tsv` (10662 типа), `assemblies.md` (63 сборки), `build_index.py`, push в main |
| 2026-12-08 | S01 | Bootstrap окружения, STATE, ROADMAP, FACTS, скелет репо + .gitignore, push в main |