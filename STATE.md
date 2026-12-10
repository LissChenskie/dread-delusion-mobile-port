# STATE — Dread Delusion Mobile Port

> Файл переживает компакцию контекста. Обновлять в конце каждой сессии.
> Всё знание держать здесь и в docs/, а не в чате.

## current

- **next:** `S18` — следующий `sharedassetsN` (по одному файлу; крупные — только манифест типов, обобщить скрипт S17)
- **done:** `S01`, `S02`, `S03`, `S04`, `S05`, `S06`, `S07`, `S08`, `S09`, `S10`, `S11`, `S12`, `S13`, `S14`, `S15`, `S16`, `S17`
- **blocked:** *(нет)*
- **last_session:** S17 (2026-12-10) — пилотный экспорт `sharedassets0/2/5` через UnityPy: 238/238 объектов в `extracted/` + `manifest.json`; найдён баг typetree у 64 MonoBehaviour → fallback `peek_name()`+head+raw → `docs/analysis/S17-sharedassets-pilot-export.md`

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

### Создано в S08

| Что | Путь |
|---|---|
| Анализ сейв-системы | `dread-delusion-mobile-port/docs/analysis/S08-save-system.md` |
| Анализ стриминга регионов | `dread-delusion-mobile-port/docs/analysis/S09-region-streaming.md` |
| Временные файлы извлечения | `tmp\S08-delusionsave-*.txt`, `tmp\S08-ISaveable-def.txt`, `tmp\S08-saveslots.txt`, `tmp\S08-charstats.txt`, `tmp\S08-invdata.txt`, `tmp\S08-userdata-*.txt`, `tmp\S08-profiles.txt` |

### Создано в S10

| Что | Путь | Размер |
|---|---|---|
| Анализ UI (DelusionGUI + DialogueTree) | `dread-delusion-mobile-port/docs/analysis/S10-ui-dialogue-gui.md` | — |
| Временный файл извлечения | `tmp/S10-ui-extract.txt` | ~740 строк |
| Скрипт извлечения | `tmp/extract_s10.ps1` | — |

### Создано в S11

| Что | Путь | Размер |
|---|---|---|
| Анализ UI (DelusionMenu + CanvasScaler + TMP) | `dread-delusion-mobile-port/docs/analysis/S11-ui-canvas-scaler-tmp.md` | ~180 строк |
| Временные файлы извлечения | `tmp/S11-delusionmenu.txt`, `tmp/S11-delusionmenu2.txt`, `tmp/S11-confirmstates.txt`, `tmp/S11-delusiongui.txt`, `tmp/S11-scaler.txt`, `tmp/S11-scaler2.txt` | — |

### Создано в S12

| Что | Путь | Размер |
|---|---|---|
| Анализ аудио (DelusionAudio / DelusionMusic) → план сжатия | `dread-delusion-mobile-port/docs/analysis/S12-audio-compression-plan.md` | ~4 KB |
| Временные файлы извлечения | `tmp/S12-audio-extract.txt`, `tmp/S12-audio-fields.txt`, `tmp/S12-music-fields.txt`, `tmp/S12-music-full.txt` | — |
| Скрипты извлечения | `tmp/extract_s12.ps1`, `tmp/extract_s12_full.ps1`, `tmp/extract_s12_more.ps1`, `tmp/extract_s12_final.ps1`, `tmp/extract_s12_last.ps1` | — |

### Создано в S13

| Что | Путь | Размер |
|---|---|---|
| Анализ нативных плагинов → чеклист удаления/замены | `dread-delusion-mobile-port/docs/analysis/S13-native-plugins-cutlist.md` | ~5 KB |

### Создано в S14

| Что | Путь | Размер |
|---|---|---|
| venv + UnityPy 1.25.4 | `F:\slopai\test 1\tools\venv-unitypy\` (pip cache: `cache\pip`) | — |
| Скрипт проверки level0 | `tmp\S14_verify_level0.py` + копия в `dread-delusion-mobile-port\tools\` (локально, `tools/` в .gitignore) | — |
| Сводка level0 | `tmp\S14-level0-summary.txt` | 65 объектов |
| Анализ в репо | `dread-delusion-mobile-port/docs/analysis/S14-unitypy-level0.md` (commit `0431451`) | ~2 KB |

### Создано в S15

| Что | Путь | Размер |
|---|---|---|
| Скрипты извлечения ProjectSettings (UnityPy) | `tmp\S15_extract_settings.py`, `tmp\S15_extract_settings2.py`, `tmp\S15_extract_quality.py` | — |
| Дампы настроек | `tmp\S15-settings-dump.txt` (19 объектов), `tmp\S15-settings-dump2.txt` (PlayerSettings/TagManager/Audio/NavMesh/Phys2D), `tmp\S15-quality.txt` | ~45 KB |
| Анализ в репо | `dread-delusion-mobile-port/docs/analysis/S15-project-settings.md` | ~9 KB |

### Создано в S16

| Что | Путь | Размер |
|---|---|---|
| Скрипты анализа ресурсов (UnityPy) | `tmp\S16_analyze_resources.py`, `tmp\S16_detail.py` | — |
| Выводы анализа | `tmp\S16-resources-analysis.txt` (44 строки), `tmp\S16-detail.txt` (139 строк) | — |
| Анализ в репо | `dread-delusion-mobile-port/docs/analysis/S16-resources-shaders-fonts.md` | ~6 KB / 127 строк |

### Создано в S17

| Что | Путь | Размер |
|---|---|---|
| Скрипт пилотного экспорта | `tmp\S17_pilot_export.py` | — |
| Экспорт ассетов | `extracted\sharedassets0\`, `extracted\sharedassets2\`, `extracted\sharedassets5\` | 238 объектов (в git не коммитятся) |
| Манифест экспорта | `extracted\manifest.json` | — |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S17-sharedassets-pilot-export.md` | ~3 KB |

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

**S17 — пилотный экспорт `sharedassets0/2/5` (завершена).**
- UnityPy 1.25.4: экспортированы все 238 объектов (62 + 137 + 39) в `extracted/<stem>/` + `extracted/manifest.json`.
- Типы: sharedassets0 — 59 MonoBehaviour (квестовые сущности `01_MQ_*`), sharedassets2 — 136 AudioClip (`Dd_Sx_*`), sharedassets5 — 29 Mesh (каюты дирижаблей) + 4 AnimationClip.
- Баг UnityPy: у 64 MonoBehaviour `read_typetree()` падает (`Expected to read N, but only read M`) → fallback `peek_name()` + `parse_monobehaviour_head()` + raw `.bin`; имена читаются всегда.
- Подтверждён дубль аудио: клипы в `.assets` И FMOD-банк `resources.resource` (S16) → deduplicate при сжатии.
- Записано в `docs/analysis/S17-sharedassets-pilot-export.md`. Скрипт в `tmp/` (tools/ gitignored).

**S16 — ресурсы: `resources.assets` + unity default resources → шрифты/TMP/шейдеры/аудио (завершена).**
- `resources.assets` (7.6 MB): 1832 объекта — 758 MonoBehaviour, 348 GameObject/RectTransform (UI-преефы), 43 TextAsset (диалоги/локализация: `generalData_AllLanguages`, `Dialogue_MainQuest`…), 35 AudioMixerGroup, 26 AudioClip, 17 Texture2D (SDF-атласы + UI-иконки), 12 Material (TMP), 6 Sprite, 5 Font, 4 Shader (TMP).
- **Ключевое открытие:** `resources.resource` (158 882 496 B) = **FMOD Sound Bank FSB5** (магия `46 53 42 35`). Всё игровое аудио в FMOD-банке, не в Unity-клипах → корректирует план S12.
- Шрифты: 3 SDF (alagard, romulus, PerfectDOSVGA437 — все pix3m, FontSize 16) + 2 bitmap (Symbola, LiberationSans). TMP-атласы извлекаемы, для A51 можно уменьшить до 12–14 px.
- Шейдеры: отдельных `unity default resources`/`unity_builtin_extra` НЕТ — дефолты встроены в `globalgamemanagers.assets` (36 Shader: URP + builtin, включая `Sprites-Default`). Для Mali-G72: проверить forward vs deferred.
- Чеклист мобильной версии (6 пунктов): FSB5→compressed (выс.), FMOD Ex→Studio (ср.), URP renderer (выс.), SDF-атласы/TextAssets/материалы (низ.).
- Записано в `docs/analysis/S16-resources-shaders-fonts.md`. Скрипты в `tmp/` (tools/ gitignored).

**S15 — ProjectSettings из `globalgamemanagers` (завершена).**
- UnityPy 1.25.4: извлечены все 19 settings-объектов без ошибок (`globalgamemanagers`, ~500 KB).
- QualitySettings: 3 уровня Low/Medium/High (Low: shadows off, lodBias 0.4; High: Hard2 shadows, reflProbes+softVegetation, dist 40).
- GraphicsSettings: URP (`m_CustomRenderPipeline` → FileID=1/PathID=2364), Tier1–3: useHDR=True, cascaded shadows, LPPV; 37 always-included shaders.
- TagManager: 19 тегов (RayTrig*, Combatant, AirshipDock…) и 32 слоя (RegionPlayer, Invisible, DamageDetection, Agent…) — матрица коллизий 3D есть, переносится 1:1.
- Physics: gravity -9.81, solver 6/1; Physics2D: 8/3 iterations; NavMesh Humanoid (r0.5/h2.0/slope45, areas Walkable/Jump(×2)/Door); Time 60 Гц.
- InputManager: legacy-оси (Horizontal/Vertical/Fire1-3/Jump + Mouse + Gamepad), `UsePhysicalKeys=True` — для Android добавится touch-слоем.
- AudioManager: 32 real / 512 virtual voices → для A51 рекомендовано 32/256.
- BuildSettings: Unity **2022.3.60f1**, точный порядок **26 сцен** (DelusionPreBoot → DelusionBoot → … → REGION_DemoIsle) — зафиксировано для S51.
- Рекомендации A51: Quality Low→Medium, Vulkan/GLES3, sustained performance mode on.
- Записано в `docs/analysis/S15-project-settings.md`. Скрипты в `tmp/` (tools/ gitignored).

**S14 — venv на F: + UnityPy → проверка на level0 (завершена).**
- Создан venv `F:\slopai\test 1\tools\venv-unitypy`, установлен UnityPy 1.25.4 (pip cache на F:, диск C: не тронут).
- Проверка на самом мелком level-файле `level0` (8 940 B): открывается без ошибок, 65 объектов (18 GameObject, 14 RectTransform, 14 MonoBehaviour, Canvas/Camera/AudioListener и settings-типы).
- Имена объектов читаются корректно (StatusDisplay, Time of Day, Master Region, AchievementsInterface и т.д.) — level0 похож на служебную UI-сцену статуса.
- Вывод: UnityPy подтверждён как инструмент для S15–S45; `.resS` пока не трогали.
- Скрипт: `tmp\S14_verify_level0.py`; сводка: `tmp\S14-level0-summary.txt`.
- Записано в `docs/analysis/S14-unitypy-level0.md`, commit `0431451`, push в main.

**S13 — firstpass: native plugins → чеклист удаления/замены (завершена).**
- Инвентаризированы нативные плагины в `Plugins/x86_64/`: `steam_api64.dll` (262944 B) и `lib_burst_generated.dll` (91136 B) — оба удаляются для Android.
- Проанализированы managed-зависимости: `Facepunch.Steamworks.Win64.dll` (662 типа, TDI 7695–8356), `Unity.Burst.dll` (93 типа), `Unity.Burst.Unsafe.dll` (3 типа), `__Generated` (5 IL2CPP internals — сохранить).
- Обнаружено 13 `[BurstCompile]` атрибутов и 24 `BurstLike` ссылок в дампе — все требуют обёртки или удаления.
- `DelusionSteam` (TDI 3597) — заглушить через `#if UNITY_ANDROID`; `AchievementData.androidID` использовать для маппинга на Google Play.
- `Assembly-CSharp-firstpass.dll` (135 типов) — сохранить, содержит игровую логику и `Kittehface.Build.AndroidSKUInfo` (TDI 9759).
- Составлен чеклист из 15 пунктов: 5 удалить, 3 заглушить/заменить, 5 сохранить + оптимизации.
- Записано в `docs/analysis/S13-native-plugins-cutlist.md`.

**S12 — Audio: DelusionAudio / DelusionMusic → план сжатия (завершена).**
- Извлечены и проанализированы аудио-классы из dump.cs: `DelusionAudio` (3438, MonoSingleton, 30+ AudioClipBox полей: player SFX, menu SFX, voiceOverAudio, spellCast loop), `DelusionMusic` (3512, MonoSingleton, методы UI громкости), `AudioClipBox` (3437), `EnemyAudio` (3014), `MusicBox` (3204), `AtmosphereAudio` (3231), `MusicMommy` (3258), `MusicMommyAudioPool` (3260), `MusicMommyRegionData` (3262, ScriptableObject), `MusicSubregionTrigger` (3264), `MusicHallowTown` (3364), `AudioSilencer` (3382), `AudioComparisonTester` (3255, dev-only).
- Архитектура: `DelusionAudio` — центральный менеджер с пулом AudioSource и обёртками AudioClipBox; `DelusionMusic` — UI-контроль громкости; музыка через `MusicBox`/`MusicMommy` state machine; атмосфера через `AtmosphereAudio` + triggers.
- План сжатия для A51: Vorbis (уже в оригинале), mono для UI/voice SFX (~30-40% экономии), stereo для spell/ambient; битрейты: music 96-128 kbps (было 160-192), SFX 48-96 kbps; streaming для музыки и voice, CompressedInMemory для SFX.
- Бюджет памяти: ~30 MB music buffer + ~2.5 MB SFX + ~600 KB ambient = ~33 MB (далеко под лимитом 200 MB).
- Инструменты: oggenc/vorbis-tools, ffmpeg для downmix; Unity AudioImporter profiles (Music/SFX/Voice).
- Рекомендации: strip `AudioComparisonTester` и `SteamMusic` из mobile build; Load In Background = true для музыки.
- Записано в `docs/analysis/S12-audio-compression-plan.md`.

**S11 — UI: DelusionMenu / CanvasScaler / TMP (завершена).**
- Извлечён класс `DelusionMenu` (TypeDefIndex 3511): MonoSingleton, 6 панелей меню (root/load/options/controls/resolution/difficulty), 6 панелей переназначения клавиш (menus/movement/actions/selection/airship1/airship2).
- Enum `ActiveMenuPanel` (3509) и `ActiveBindingPanel` (3510).
- Подтверждения через абстрактный `ConfirmPanelStates` (3656) с потомками: QuitGame (3657), ResetControls (3658), ChangeResolution (3659), ReturnToTitle (3660), EraseData (3661).
- CanvasScaler (UnityEngine.UI, 9448): 3 режима масштабирования (ConstantPixelSize/ScaleWithScreenSize/ConstantPhysicalSize), параметры referenceResolution, screenMatchMode, matchWidthOrHeight, fallbackScreenDPI.
- TextMeshPro: библиотека Unity.TextMeshPro.dll (8868 типов), TextMeshProUGUI используется в UI.
- Рекомендации для A51 (1080x2400): CanvasScaler.ScaleWithScreenSize, referenceResolution 1080x2400, matchWidthOrHeight 0.5, fallbackScreenDPI 480, safe area для notch/статус-бара.
- Записано в `docs/analysis/S11-ui-canvas-scaler-tmp.md`.

**S10 — UI/UX: DelusionGUI + DialogueTree (завершена).**
- Извлечены и проанализированы классы `DialogueTree` (TypeDefIndex 2982) и `DelusionGUI` (3482), а также enum'ы `MenuState` (3479) и `GamePanelState` (3480).
- `DialogueTree` наследуется от `NodeGraph` (XNode) — граф-based диалоги с методом `GetRootNode()`.
- `DelusionGUI` — MonoSingleton, управляет тремя canvas: `menuCanvas`, `gamePanelCanvas`, `hudCanvas`.
- Состояния меню: `inactive`, `pause`, `title`, `cinematic`.
- Состояния панелей: 14 значений (activePanel, activeSpeech, activeChoice, activeShop, activeCraft и т.д.).
- Ключевые поля: `delusionCinematics`, `controls` (DelusionInputAsset), события `OnGUIExit/OnGUIChange/OnScreenFadeComplete`.
- Методы: `ToggleMenuCanvas()`, `MenuInput()`, `TriggerInventory()`, `ScreenFadeCompleted()`.
- Есть корутина `<DelayedGUIChange>d__47` для отложенной смены GUI с задержкой в кадрах.
- Мобильные импликации: CanvasScaler под 1080x2400, тач-ввод, safe area, производительность canvas.
- Записано в `docs/analysis/S10-ui-dialogue-gui.md`.

**S09 — Region streaming (завершена).**
- Извлечены и проанализированы классы `RegionSceneManager` (TypeDefIndex 3006), `RegionSceneLoader` (3002), вложенный `RegionScene` (3004) и enum `RegionLoadingState` (3003).
- Enum `DreadMasterRegions` (25 значений) и `DreadSubRegions` (23 значения) отображают карту мира на сцены Unity.
- Логика: асинхронная подгрузка (`AsyncOperation`) регионов по мере приближения игрока; `RegionSceneManager` управляет списками `regions`, флагами `needsLoading/needsUnloading`.
- Есть механизм блокировки подгрузки (`AllowLoadingRegions`) и исключений (`exceptionallyAllowedRegion`) — важно для кат-сцен и боя.
- Записано в `docs/analysis/S09-region-streaming.md`.

**S08 — Save system (завершена).**
- `DelusionSave` (TypeDefIndex 3581): MonoSingleton, центральный менеджер сейвов. Поля: `saveSlot`, `saveGameName`, `loadedState`, `m_facts`. Методы: `Save()`, `Load()`, `CaptureState()`, `RestoreState()`, `GetPathFromSaveFile()`, `ChangeSaveSlot()`, `EraseData()`, `CheckFile()`, `CheckDataIsCorrupt_Error()`.
- `ISaveable` (TypeDefIndex 3121): `CaptureState()` / `RestoreState(object)`. Реализуется ~15+ MonoBehaviour (AirshipController, EnemySpawner, PlayerHouse, etc.).
- `SaveSlot` enum (TypeDefIndex 3578): None=0, Save1=1, Save2=2, Save3=3.
- `PlayerData`: private class с `dataSaveSlot`, `savedStats`, `savedInventory`.
- `FactDB` (TypeDefIndex 3583): `m_boolFacts`, `m_intFacts`; сериализация через `FactSaveData` (параллельные списки).
- `CharacterStats` (ScriptableObject): might/guile/wisdom/persona, health/mana/stamina, inventory, buffs, alchemy, world state, days played, difficulty.
- `InventoryData` (ScriptableObject): `List<ItemInstance>`.
- `UserData` (Kittehface.Framework20): async I/O, encryption, cloud sync, `SAVE_SUBDIRECTORY_SEPARATOR = "KFSUBDIR"`, `PersistentDataPath`, `MountedUserDataFiles`, `RegisteredDataTypes`.
- `Profiles.Profile`: `isEmulated`, `isDummy`, `LoginJoystickSystemID` (Nullable<long>).
- Мобильные импликации: keep architecture, standalone profile, JSON serialization, local-only saves, verify encryption.
- Записано в `docs/analysis/S08-save-system.md`.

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
| 2026-12-10 | S17 | Пилотный экспорт `sharedassets0/2/5`: 238/238 объектов → `extracted/` + `manifest.json`; баг typetree у 64 MonoBehaviour → fallback peek_name+head+raw — `docs/analysis/S17-sharedassets-pilot-export.md` |
| 2026-12-10 | S16 | `resources.assets` (1832 объекта: 5 шрифтов SDF, 17 текстур, 12 TMP-материалов, 43 TextAsset) + FMOD FSB5 158 MB в `resources.resource` → чеклист мобильной версии — `docs/analysis/S16-resources-shaders-fonts.md` |
| 2026-12-10 | S15 | ProjectSettings из `globalgamemanagers`: Quality×3, URP, 19 тегов/32 слоя, Physics/2D/NavMesh, Time, Input, Audio, 26 сцен — `docs/analysis/S15-project-settings.md` |
| 2026-12-09 | S14 | venv на F: + UnityPy 1.25.4, проверка level0 (8940 B → 65 объектов, чтение OK) — `docs/analysis/S14-unitypy-level0.md`, commit `0431451` |
| 2026-12-09 | S13 | firstpass: нативные плагины (steam_api64, lib_burst_generated) + managed (Steamworks 662, Burst 93+3, __Generated 5) → чеклист 15 пунктов (5 удалить, 3 заглушить, 5 сохранить) — `docs/analysis/S13-native-plugins-cutlist.md` |
| 2026-12-09 | S12 | Audio: DelusionAudio (30+ SFX полей, MonoSingleton), DelusionMusic (UI volume), MusicMommy state machine, AtmosphereAudio, план сжатия Vorbis/mono/streaming для A51 — `docs/analysis/S12-audio-compression-plan.md` |
| 2026-12-09 | S11 | UI: DelusionMenu (MonoSingleton, 6 панелей меню, 6 переназначений), ConfirmPanelStates (абстрактный, 5 потомков), CanvasScaler (3 режима, параметры), TMP, рекомендации A51 — `docs/analysis/S11-ui-canvas-scaler-tmp.md` |
| 2026-12-08 | S10 | UI/UX: DelusionGUI (MonoSingleton, 3 canvas, MenuState/GamePanelState enums), DialogueTree (XNode NodeGraph), события, методы, мобильные импликации — `docs/analysis/S10-ui-dialogue-gui.md` |
| 2026-12-08 | S08 | Save system: DelusionSave (MonoSingleton), ISaveable, SaveSlot enum, FactDB/FactSaveData, CharacterStats, InventoryData, UserData backend — `docs/analysis/S08-save-system.md` |
| 2026-12-08 | S07 | GameSettings (18 полей) + URP Pipeline Asset (50+ параметров) + рекомендации A51 (render scale 0.6–0.75, shadows off, SRP Batcher) — `docs/analysis/S07-gamesettings-urp-quality.md` |
| 2026-12-08 | S05 | DelusionInput/DelusionInputAsset: 4 action maps (Player 21 / UI 12 / Airship 17 / Debug 15), поля, события, методы, тач-заметки — `docs/analysis/S05-delusion-input-actions.md` |
| 2026-12-08 | S04 | DelusionManager: состояния (GameState 13, CharWorldState 8), методы, точки входа — `docs/analysis/S04-delusion-manager-states.md`, push (commit `5b94826`) |
| 2026-12-08 | S03 | Анализ порядка загрузки: `docs/analysis/S03-boot-order.md` в репо, push (commit `0b57a28`) |
| 2026-12-08 | S02 | Индекс дампа: `classes.tsv` (10662 типа), `assemblies.md` (63 сборки), `build_index.py`, push в main |
| 2026-12-08 | S01 | Bootstrap окружения, STATE, ROADMAP, FACTS, скелет репо + .gitignore, push в main |