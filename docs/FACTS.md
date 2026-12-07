# ФАКТЫ — Dread Delusion Mobile Port

> Не перепроверять. Уже установлено. Источник истины для всех сессий.
> Если факт противоречит — сначала проверить, потом править этот файл и записать в STATE.md.

## Корни

- `ROOT  = F:\slopai\test 1`
- `REPO  = <ROOT>\dread-delusion-mobile-port`  (github.com/LissChenskie/dread-delusion-mobile-port, ветка `main`, пока только LICENSE)
- `GAME  = F:\SteamLibrary\steamapps\common\Dread Delusion\windows_content`
- `DATA  = <GAME>\Dread Delusion_Data`  (~1.6 GB, 128 файлов)
- `TOOLS = <ROOT>\tools`  (`gh\bin\gh.exe` v2.65.0 — **НЕ авторизован**; `Il2CppDumper\Il2CppDumper.exe` v6.7.46)
- `DUMP  = <ROOT>\il2cpp-dump`  (`dump.cs` 21.8 MB / 477 110 строк, `il2cpp.h` 31.6 MB, `script.json` 66 MB, `stringliteral.json` 1.4 MB, `DummyDll\`) — **ГОТОВ**

## Игра / бинарник

- Unity **2022.3.60f1**, IL2CPP, metadata v31, magic `0xFAB11BAF` (**не** зашифровано).
- `GameAssembly.dll` 42 596 352 B, x64.
- Дамп прошёл с `CodeRegistration=0x181e1ceb0`, `MetadataRegistration=0x182190490`.
- Стек: URP, новый InputSystem, Cinemachine, TextMeshPro, XNode (диалоги), Burst, uGUI, Facepunch.Steamworks.Win64.
- Вырезать под Android: `Plugins\x86_64\steam_api64.dll`, `lib_burst_generated`, `Unity.Microsoft.GDK`, `XblPCSandbox`.

## Ключевые классы (TypeDefIndex)

| Класс | TypeDefIndex |
|---|---|
| DelusionInputAsset | 2800 |
| PlayerLook | 2881 |
| PlayerMove | 2884 |
| PlayerRaycast | 2886 |
| RegionSceneManager | 3006 |
| EnemyController | 3032 |
| DialogueTree | 2982 |
| DelusionInput | 3488 |
| DelusionManager | 3507 |
| DelusionPreBoot | 3568 |
| GameSettings | 3590 |
| DelusionSteam | 3597 |
| Kittehface.Framework20: Platform | 9687 |
| Kittehface.Framework20: Profiles | 9694 |
| Kittehface.Framework20: UserData | 9725 |
| Kittehface.Framework20: UserInput | 9734 |
| Kittehface.Build: AndroidSKUInfo | 9759 |
| Kittehface.Build: SupportedPlatformUtil | 9767 |

Kittehface.Build: Android-хуки уже есть.

## Steamworks

Изолирован: `dump.cs` строки **444092+** (`SteamAPI_Init` / `Shutdown` / `RestartAppIfNecessary`).

## Сцены

26 сцен в `Assets/__Scenes/`: `DelusionPreBoot`, `DelusionBoot`, `DelusionAudio`, `DelusionMain`, `DelusionMenu`,
`DelusionCombatTest`, `DelusionCredits` + 19 `REGION_`:
`Starting`, `Hallowshire`, `Clockwork`, `Cradle`, `CreatureIsland`, `DesertIsland`, `DemoIsle`,
`DungeonEmberian`, `DungeonEndless`, `Endless`, `GodWarIsland`, `MinesEndless`, `MinesHallow`,
`MushroomIsle`, `ObservatoryIsle`, `PlayerHouse`, `TinyIslands`, `Underlands`, `WikkanIsle`.

Стриминг регионов уже реализован (`RegionSceneManager` / `RegionSceneLoader`).

## Целевое устройство

Samsung Galaxy A51 (**SM-A515F**): Exynos 9611, Mali-G72 MP3, 4 GB RAM, Android 13, GLES 3.2 / Vulkan 1.1, 1080x2400.

### Бюджет

- стабильные **30 fps**
- render scale **0.6–0.75**
- RAM процесса **≤ 1.2 GB**
- **ASTC 6x6**
- **ARM64-only** + IL2CPP
- managed stripping **High**
- без HDR / MSAA / тяжёлого постпроцесса
- тени low/off
- учитывать троттлинг

## Схема порта

Ассеты + `ProjectSettings` восстанавливаются (AssetRipper / UnityPy), логика переписывается по дампу;
тела критичных методов при необходимости — точечно Ghidra / Cpp2IL.

> **ВАЖНО:** IL2CPP **не** отдаёт тела методов — только сигнатуры, поля, RVA. Компилируемого C# из дампа нет.
> Не обещать «декомпилировать игру целиком».

## Правила среды

1. Диск `C:` **НЕ ТРОГАТЬ**. Ничего не скачивать/распаковывать/ставить/кэшировать на `C:`. Всё только под `F:\slopai\test 1\`.
   Перед любой загрузкой проверить, что путь начинается с `F:`. Python-пакеты — только в venv на `F:` + `pip --cache-dir` на `F:`.
2. Первым делом: `. 'F:\slopai\test 1\env.ps1'`
3. Unity и .NET SDK локально **НЕ ставить**. APK собирается **ТОЛЬКО** через GitHub Actions.
4. **НЕ** запускать `gh auth login` (висит и падает). `git push` работает через сохранённый Windows-credential. Для API — PAT / `GH_TOKEN`.
5. **НЕ** запускать Il2CppDumper повторно — дамп уже готов.
6. **НЕ** делать `Get-ChildItem -Recurse` по папке игры. **НЕ** читать `dump.cs` / `script.json` / `il2cpp.h` целиком.
   Только `Select-String` с фильтром + `Select-Object -First 40`, либо потоковый скрипт, пишущий результат в файл.
7. Вывод любой команды в чат **≤ 50 строк**. Длинное — сначала в файл, потом читать только нужные строки.
8. `websearch` не работает (пусто). Использовать `fetch`/`webfetch` к `api.github.com` и `raw.githubusercontent.com`.
9. Не ждать и не поллить фоновые задачи, не запускать дубликаты процессов.
10. Ассеты игры (`*.assets`, `*.resS`, `*.resource`, `level*`, текстуры, звук) в git **НЕ коммитить**.
    Репо — только код, доки, манифесты, workflow.
11. Готовые open-source решения с GitHub предпочтительнее самописных
    (тач: `yasirkula/SimpleInput` или InputSystem OnScreen samples; ассеты: UnityPy / AssetRipper / AssetStudioModCLI).
12. Пути с пробелами всегда в кавычках. Ответы — по-русски, коротко.
13. Лимит сессии: **≤ 20 вызовов инструментов**. Если контекст кончается — сразу записать `STATE.md` и завершиться.