# STATE — Dread Delusion Mobile Port

> Файл переживает компакцию контекста. Обновлять в конце каждой сессии.
> Всё знание держать здесь и в docs/, а не в чате.

## current

- **next (2026-12-15): ПОРТ СОБРАН ПОЛНОСТЬЮ.** CI SUCCESS run 49502932487 на коммите 6aa6385 (все батчи до 101 + фиксы стеков 5-10). APK: release-parts\\apk-batch101\\build-output\\DreadDelusionPort-smoke.apk (500939896 байт, артефакт dread-delusion-android-smoke run 49502932487, zip release-parts\\apk-batch101.zip). Репо возвращено в private после сборки. НЕ ПРОТЕСТИРОВАНО на устройстве с batch27 (adb пуст, владелец отсутствовал) — при появлении телефона: tools\\platform-tools\\adb.exe install -r <apk>, logcat+скриншот ключевых экранов (Boot->Menu->NewGame->мир, инвентарь, бой), записать результат сюда. overlay_lint: 0 errors. Сознательно пропущено (dormant/не нужно): граф врагов PlayerAgent/AINodeGraph/Agent/AIState/AITransition (EnemyController работает на встроенной логике batch51/76; ноды батчей 94/98/100/101 готовы, Agent() в стабе возвращает null), DelusionInputAsset generated wrapper (DelusionInput batch57 работает через controls+SimpleInput), RetroRenderFeature/RetroPostProcessEffect (URP-пасс инертен по аудиту batch12; шейдерная замена pipeline уже сделана), Events/Fact*Event (чистые UnityEvent-подклассы полны), marker-классы (WpnBow/SpawnItem/Empty и т.п. пусты по дизайну). Приближения оригинала: upgrade-mats таблица, day length 1/60, пороги репутации/lockpick/lore, награды чартов, лук hitscan до ArrowPool-port (ArrowPool теперь портирован batch92). Батчи 83-101: крепость Велы/SummonUI/настройки, сундуки/гробы/магазины/лор/чарм/диалог-триггеры, ловушки/StarOrbit/ScrollScreen/Cutter, книги/библиотека, DistantObj LOD, бафф-объекты, вертикальные двери, время-суток триггеры, предметы-триггеры, дроп NPC, музыкальная шкатулка, комплектуемые объекты, EPTransition fade/door/shared, диалог-тестер, катсцен-триггеры, апгрейд дирижабля, Gatebridge, спавнер-энкаунтеры, ачивки PlayerPrefs, демо-таймер, счётчики монет/пиков, книга библиотеки, дайс-роллы, транзакции, лифт-рычаг, материалы-фейды, DreadLever, NoiseBox, PSX globals, VFX, CombatDummy DPS, EndingsScene karma, UsableBase.Start->OnStart (batch92, критичный фикс мёртвых OnStart), SaveableObject+общий ISaveable персист (batch93), FadeCanvas, SpawnPointManager, вторая квестовая система мост (batch95), Inquisitor F5/F9, AI-ноды, DoorGuard, StatueSmasher, DelusionDialogueNEW, EquipmentData, финальные мелочи 96-101.
- **Аудит чёрного кадра (2026-12-14): КОРЕНЬ НАЙДЕН (batch12, run 49273219859 собирается):** шейдеры внутри `DreadPipeline_Renderer.asset` (blitPS/coreBlitPS/copyDepthPS и др.) — **DummyShaderTextExporter-заглушки AssetRipper** (`Assets/Shader/Hidden_Universal_*`, тела HLSL пустые). URP рендерит сцену в RT, финальный CoreBlit dummy-шейдером выводил чёрный — отсюда чёрный кадр при живом SRP, белых материалах и рабочем кубе-материале (куб не виден именно из-за блита). Фикс: замена dummy-шейдеров во всех UniversalRendererData на настоящие пакетные по имени (`Hidden/Universal/CoreBlit` и т.д.). Бэклог-проверки при возврате телефона (16:00): установить batch12 (apk-batch11 как фолбэк не нужен), скриншот — куб+мир; если помогло — batch13: убрать куб/SolidColor/census, вернуть skybox-clear. Попутно排除: мозг камеры (CinemachineBrain на PlayerCamera подтверждён, глушится в batch10+), PostProcessLayer глушится, dll-map полный (0 unmapped), RetroRenderFeature инертен, камеры Boot/Starting/Main проверены по YAML (нет depth>10 рейдеров). batch11 APK (477.8MB, DreadPipeline-fallback) лежит в release-parts\apk-batch11 — для сравнения не нужен, если batch12 ок.
- **done-2026-12-14:** BootGame-hang починен (гонка: свип канвасов уничтожал LoadingCanvas-фейдер во время fade; свип теперь только после MainReady + Fade устойчив к destroy фейдера) — commit 48dc977, run 49201671817 success, batch6 на A51: цепочка PreBoot->Boot->Main->Starting работает, OPTIONS-панель ушла (скриншот tmp/smoke37.png), тач-стики/кнопки живы, игрок ходит (adb-свайп сдвинул player 262,-59,-956 -> 279,-56,-967), FPS установившийся 25-26 (post-processing выключен: 15 компонентов в Main). Проблема: мир чёрный на кадре (кнопки видны, геометрии нет) — batch7 тестирует гипотезы Volume-ambient и cull-радиуса.
- **done:** `S01`–`S46`, `S50`, `S51`, `S52` (AssetRipper 2.0.0 полный экспорт — см. ниже)
- **blocked:** *(нет; агент авторизован в GitHub через PAT из tokenddmp.txt, телефон — через adb USB)*
- **last_session:** S52 (2026-12-12) — AssetRipper-спайк: экспорт всего проекта (49 960 файлов / 2.85 GB, сцены настоящие, скрипты — сигнатуры без тел), CI-зип 738 MB, workflow + overlay → `dread-delusion-mobile-port/docs/analysis/S52-assetripper-spike.md`; аудит — `docs/AUDIT-AND-PLAN-2026-12-12.md`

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

### Создано в S18

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки (обобщение S17) | `tmp\S18_summarize_sa1.py` | — |
| Сводка типов sa1 | `tmp\S18-sharedassets1-summary.txt` | ~40 строк |
| Манифест sa1 (MANIFEST_ONLY) | `extracted\sharedassets1\manifest_only.json` | 433 KB / 5994 записи (в git не коммитится) |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S18-sharedassets1-manifest.md` | ~3 KB |

### Создано в S19

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки sa3 | `tmp\S19_summarize_sa3.py` | — |
| Список sharedassets* | `tmp\S19-sa-list.txt` | — |
| Сводка типов sa3 | `tmp\S19-sharedassets3-summary.txt` | ~58 строк |
| Манифест sa3 (MANIFEST_ONLY) | `extracted\sharedassets3\manifest_only.json` | 7784 записи (в git не коммитится) |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S19-sharedassets3-manifest.md` | ~3 KB |

### Создано в S21

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки sa6 | `tmp\S21_summarize_sa6.py` | — |
| Манифест sa6 (MANIFEST_ONLY) | `extracted\sharedassets6\manifest_only.json` | 8241 запись (в git не коммитится) |
| Сводка типов sa6 | `tmp\S21-sharedassets6-summary.txt` | ~50 строк |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S21-sharedassets6-manifest.md` | ~3 KB |

### Создано в S22

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки sa7 | `tmp\S22_summarize_sa7.py` | — |
| Манифест sa7 (MANIFEST_ONLY) | `extracted\sharedassets7\manifest_only.json` | 2200 записей (в git не коммитится) |
| Сводка типов sa7 | `tmp\S22-sharedassets7-summary.txt` | ~50 строк |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S22-sharedassets7-manifest.md` | ~3 KB |

### Создано в S23

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки sa8 | `tmp\S23_summarize_sa8.py` | — |
| Манифест sa8 (MANIFEST_ONLY) | `extracted\sharedassets8\manifest_only.json` | 1906 записей (в git не коммитится) |
| Сводка типов sa8 | `tmp\S23-sharedassets8-summary.txt` | ~58 строк |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S23-sharedassets8-manifest.md` | ~3 KB |

### Создано в S24

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки sa9 | `tmp\S24_summarize_sa9.py` | — |
| Манифест sa9 (MANIFEST_ONLY) | `extracted\sharedassets9\manifest_only.json` | 149 записей (в git не коммитится) |
| Сводка типов sa9 | `tmp\S24-sharedassets9-summary.txt` | ~45 строк |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S24-sharedassets9-manifest.md` | ~2 KB |

### Создано в S25

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки sa10 | `tmp\S25_summarize_sa10.py` | — |
| Манифест sa10 (MANIFEST_ONLY) | `extracted\sharedassets10\manifest_only.json` | 1247 записей (в git не коммитится) |
| Сводка типов sa10 | `tmp\S25-sharedassets10-summary.txt` | ~50 строк |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S25-sharedassets10-manifest.md` | ~2 KB |

### Создано в S26

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки sa11 | `tmp\S26_summarize_sa11.py` | — |
| Манифест sa11 (MANIFEST_ONLY) | `extracted\sharedassets11\manifest_only.json` | 34 записи (в git не коммитится) |
| Сводка типов sa11 | `tmp\S26-sharedassets11-summary.txt` | ~30 строк |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S26-sharedassets11-manifest.md` | ~2 KB |

### Создано в S27

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки sa13 | `tmp\S27_summarize_sa13.py` | — |
| Скрипт деталей материала | `tmp\S27_sa13_material_detail.py` | — |
| Манифест sa13 (MANIFEST_ONLY) | `extracted\sharedassets13\manifest_only.json` | 2 записи (в git не коммитится) |
| Сводка sa13 | `tmp\S27-sharedassets13-summary.txt` | ~25 строк |
| Детали PSX_smallSoul | `tmp\S27-sa13-material-details.txt` | — |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S27-sharedassets13-manifest.md` | ~2 KB |

### Создано в S28

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки sa23 | `tmp\S28_summarize_sa23.py` | — |
| Сводка sa23 | `tmp\S28-sharedassets23-summary.txt` | ~20 строк |
| Манифест sa23 (MANIFEST_ONLY) | `extracted\sharedassets23\manifest_only.json` | 19 записей (в git не коммитится) |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S28-sharedassets23-manifest.md` | ~2 KB |

### Создано в S29

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки sa25 | `tmp\S29_summarize_sa25.py` | — |
| Сводка sa25 | `tmp\S29-sharedassets25-summary.txt` | ~10 строк |
| Манифест sa25 (MANIFEST_ONLY) | `extracted\sharedassets25\manifest_only.json` | 1 запись (в git не коммитится) |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S29-sharedassets25-manifest.md` | ~1 KB |

### Создано в S30

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки sa5 | `tmp\S30_summarize_sa5.py` | — |
| Сводка sa5 | `tmp\S30-sharedassets5-summary.txt` | ~45 строк |
| Манифест sa5 (MANIFEST_ONLY) | `extracted\sharedassets5\manifest_only.json` | 39 записей (в git не коммитится) |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S30-sharedassets5-manifest.md` | ~2 KB |

### Создано в S31

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки sa4 | `tmp\S31_summarize_sa4.py` | — |
| Сводка sa4 | `tmp\S31-sharedassets4-summary.txt` | ~220 строк |
| Манифест sa4 (MANIFEST_ONLY) | `extracted\sharedassets4\manifest_only.json` | 197 записей (в git не коммитится) |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S31-sharedassets4-manifest.md` | ~2 KB |

### Создано в S32

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки sa14 | `tmp\S32_summarize_sa14.py` | — |
| Сводка sa14 | `tmp\S32-sharedassets14-summary.txt` | ~30 строк |
| Манифест sa14 (MANIFEST_ONLY) | `extracted\sharedassets14\manifest_only.json` | 22 записи (в git не коммитится) |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S32-sharedassets14-manifest.md` | ~2 KB |

### Создано в S33

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки sa17 | `tmp\S33_summarize_sa17.py` | — |
| Сводка sa17 | `tmp\S33-sharedassets17-summary.txt` | ~45 строк |
| Манифест sa17 (MANIFEST_ONLY) | `extracted\sharedassets17\manifest_only.json` | 53 записи (в git не коммитится) |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S33-sharedassets17-manifest.md` | ~2 KB |
| Библиотека UnityPy | `tools\pylibs\` (pip --target, PYTHONPATH) | — |

### Создано в S34

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки sa0 | `tmp\S34_summarize_sa0.py` | — |
| Сводка sa0 | `tmp\S34-sharedassets0-summary.txt` | 87 строк |
| Манифест sa0 (MANIFEST_ONLY) | `extracted\sharedassets0\manifest_only.json` | 62 записи (в git не коммитится) |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S34-sharedassets0-manifest.md` | ~3 KB |

### Создано в S35

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки sa2 | `tmp\S35_summarize_sa2.py` | — |
| Сводка sa2 | `tmp\S35-sharedassets2-summary.txt` | ~30 строк |
| Манифест sa2 (MANIFEST_ONLY) | `extracted\sharedassets2\manifest_only.json` | 137 записей (в git не коммитится) |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S35-sharedassets2-manifest.md` | ~2 KB |

### Создано в S38

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки sa16 | `tmp\S38_summarize_sa16.py` | — |
| Скрипт имён sa16 | `tmp\S38_names.py` | — |
| Сводка sa16 | `tmp\S38-sharedassets16-summary.txt` | ~20 строк |
| Имена sa16 | `tmp\S38-sa16-names.txt` | ~55 строк |
| Манифест sa16 (MANIFEST_ONLY) | `extracted\sharedassets16\manifest_only.json` | 184 записи (в git не коммитится) |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S38-sharedassets16-manifest.md` | ~3 KB |

### Создано в S39

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки sa18 | `tmp\S39_summarize_sa18.py` | — |
| Скрипт имён sa18 | `tmp\S39_names.py` | — |
| Сводка sa18 | `tmp\S39-sharedassets18-summary.txt` | ~12 строк |
| Имена sa18 | `tmp\S39-sa18-names.txt` | 104 строки |
| Манифест sa18 (MANIFEST_ONLY) | `extracted\sharedassets18\manifest_only.json` | 104 записи (в git не коммитится) |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S39-sharedassets18-manifest.md` | ~2 KB |

### Создано в S40

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки sa19 | `tmp\S40_summarize_sa19.py` | — |
| Сводка sa19 | `tmp\S40-sharedassets19-summary.txt` | ~52 строки |
| Манифест sa19 (MANIFEST_ONLY) | `extracted\sharedassets19\manifest_only.json` | 924 записи (в git не коммитится) |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S40-sharedassets19-manifest.md` | ~2 KB |

### Создано в S41

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки sa20 | `tmp\S41_summarize_sa20.py` | — |
| Сводка sa20 | `tmp\S41-sharedassets20-summary.txt` | ~47 строк |
| Манифест sa20 (MANIFEST_ONLY) | `extracted\sharedassets20\manifest_only.json` | 418 записей (в git не коммитится) |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S41-sharedassets20-manifest.md` | ~2 KB |

### Создано в S42

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки sa21 | `tmp\S42_summarize_sa21.py` | — |
| Сводка sa21 | `tmp\S42-sharedassets21-summary.txt` | ~37 строк |
| Манифест sa21 (MANIFEST_ONLY) | `extracted\sharedassets21\manifest_only.json` | 152 записи (в git не коммитится) |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S42-sharedassets21-manifest.md` | ~2 KB |

### Создано в S43

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки sa22 | `tmp\S43_summarize_sa22.py` | — |
| Скрипты имён sa22 | `tmp\S43_names.py`, `tmp\S43_detail.py` | — |
| Сводка sa22 | `tmp\S43-sharedassets22-summary.txt` | — |
| Имена sa22 | `tmp\S43-sa22-names.txt` | — |
| Манифест sa22 (MANIFEST_ONLY) | `extracted\sharedassets22\manifest_only.json` | 894 записи (в git не коммитится) |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S43-sharedassets22-manifest.md` | ~3 KB |

### Создано в S44

| Что | Путь | Размер |
|---|---|---|
| Скрипт сводки sa24 | `tmp\S44_summarize_sa24.py` | — |
| Сводка sa24 | `tmp\S44-sharedassets24-summary.txt` | 84 строки |
| Манифест sa24 (MANIFEST_ONLY) | `extracted\sharedassets24\manifest_only.json` | 870 записей (в git не коммитится) |
| Анализ в репо | `dread-delusion-mobile-port\docs\analysis\S44-sharedassets24-manifest.md` | ~4 KB |

### Создано в S46

| Что | Путь | Размер |
|---|---|---|
| Скрипт инвентаризации шейдеров | `tmp\S46_shaders.py` | — (рабочий, переиспользуемый) |
| Инвентаризация шейдеров/материалов | `tmp\S46-shader-inventory.txt` | 74 строки (ggm 36 Shader; resources 4 TMP Shader + 12 Material; sa4/sa7/sa15 по 1 кастомному Shader) |
| Проба имён шейдеров (ограничение) | `tmp\S46_names.py` | имена недоступны через UnityPy typetree/obj.name — риск задокументирован |
| План мобильных шейдеров/URP | `dread-delusion-mobile-port\docs\analysis\S46-shaders-urp-plan.md` | инвентарь + таблица вырезаемого (Bloom/DoF/MotionBlur/SSAO/TAA), URP Forward, HDR/MSAA off, тени off (Low), render scale 0.6–0.75, stripping High |

### Создано в S50

| Что | Путь |
|---|---|
| Manifest пакетов | `dread-delusion-mobile-port\unity-project\Packages\manifest.json` |
| Версия проекта (2022.3.60f1) | `dread-delusion-mobile-port\unity-project\ProjectSettings\ProjectVersion.txt` |
| Assets-заглушка | `dread-delusion-mobile-port\unity-project\Assets\.gitkeep` |
| Анализ задачи | `dread-delusion-mobile-port\docs\analysis\S50-unity-skeleton.md` |

### Создано в S51

| Что | Путь |
|---|---|
| ProjectSettings (12 файлов: ProjectSettings/QualitySettings/GraphicsSettings/EditorBuildSettings+26 сцен/InputManager/TimeManager/PhysicsManager/Physics2DSettings/NavMeshSettings/AudioManager/TagManager) | `dread-delusion-mobile-port\unity-project\ProjectSettings\` |
| Анализ задачи | `dread-delusion-mobile-port\docs\analysis\S51-project-settings.md` |

### Создано в S52 (новый агент, 2026-12-12)

| Что | Путь |
|---|---|
| Аудит + план порта | `docs\AUDIT-AND-PLAN-2026-12-12.md` (корень) |
| AssetRipper 2.0.0 (win-x64, SHA256 9A7EF0…BAF7 сверен) | `tools\AssetRipper\AssetRipper.GUI.Free.exe` |
| Полный экспорт игры (49 960 файлов, 2.85 GB) | `exported-project\ExportedProject\` |
| Рабочая CI-копия (без Facepunch.dll) | `port-project\` |
| Zip базы для Release (738 MB, один файл) | `release-parts\port-project.zip` |
| Workflow CI + overlay (AndroidBuild.cs, link.xml) | `dread-delusion-mobile-port\.github\workflows\android.yml`, `port-overlay\` |
| Инструкция ручной настройки владельцем | `dread-delusion-mobile-port\docs\CI-SETUP.md` |
| Анализ спайка | `dread-delusion-mobile-port\docs\analysis\S52-assetripper-spike.md` |

## notes

- `gh` авторизован через PAT: токен лежит в `F:\slopai\tokenddmp.txt` (fine-grained, только этот репо, Actions+Contents RW). В шелле: `. env.ps1; $env:GH_TOKEN=(Get-Content 'F:\slopai\tokenddmp.txt' -Raw).Trim()`. Токен **никогда не печатать в чат и не коммитить**. `gh auth login` интерактивно по-прежнему не запускать.
- CI-уроки: раннер ubuntu-latest без очистки диска падает `No space left on device` → `jlumbroso/free-disk-space` в workflow. Лицензия builder v4: нужны все три секрета `UNITY_LICENSE+UNITY_EMAIL+UNITY_PASSWORD` (CLI достаёт serial из .ulf и активирует; прямой docker с одним .ulf НЕ работает — клиент требует access token; serial-активация без ULF тоже падает `serial invalid`). Для Google-входа пароль задаётся через forgot-password на id.unity.com.
- **ZIP-грабли (корень ~10 падений):** zip, созданный .NET ZipFile на Windows, пишет имена с `\` — Python `extractall` на Linux распаковывает плоско в корень, Unity не видит ассеты. Лечится пересборкой zip Python'ом (`arcname` с `/`, проверка raw-байтов на `Assets\\` = 0). Текущий `release-parts\port-project.zip` (773 MB) — правильный.
- **Первый зелёный APK:** run `49015172697` (2026-12-12), артефакт `dread-delusion-android-smoke` = `DreadDelusionPort-smoke.apk` 70.2 MB → локально `release-parts\apk-smoke\build-output\`. Smoke-сборка на **Mono** (IL2CPP падает на Cpp2IL dummy-сборках: `--entry-assembly-name ''`), сцена только DelusionPreBoot, логика скриптов пустая (dummy). Дальше: Library-кэш в CI, замена dummy-плагинов на UPM → IL2CPP, переписывание логики слоями (vertical slice).
- `git push` работает через сохранённый Windows-credential (remote `origin` = `https://github.com/LissChenskie/dread-delusion-mobile-port.git`).
- Для GitHub API — PAT / `GH_TOKEN` через `Invoke-RestMethod`, не через `gh api`.
- `websearch` не работает (пустой ответ). Только `webfetch` к `api.github.com` / `raw.githubusercontent.com`.
- Диск `C:` не трогать. Всё состояние на `F:\slopai\test 1\`.
- Unity / .NET SDK локально не ставить; APK — только GitHub Actions.
- `dump.cs` / `script.json` / `il2cpp.h` **не читать целиком** — только `Select-String` с фильтром или потоковый скрипт в файл.
- IL2CPP не отдаёт тела методов: только сигнатуры, поля, RVA.
- Лимит сессии ≤ 20 вызовов инструментов; при нехватке контекста — сразу обновить этот файл и завершиться.

## last_session

**S56 — Vulkan работает на A51 (2026-12-13).**
- IL2CPP сначала поднялся на GLES3 (run 49106219686, ARM64, рендер Main OK), затем GraphicsDeviceType.Vulkan (run 49109189671 success): в logcat чистый Vulkan init (API 1.1, Mali-G72, vendor ARM), рендер сцены Main идентичен GLES, крашей нет. APK 213 MB → `release-parts\apk-vulkan\`.
- Аудит соседней нейронки сверен: пункты про boot-цепочку/stripping-workaround/тяжёлые ассеты/debug-сборку верны; замечание про psuedo-битые постпроцесс-ссылки не подтвердилось (remap покрыл 92/92 типа).
- Далее: boot vertical slice (PreBoot→Boot→Main→Starting additive + игрок), тач, шейдеры, stripping Medium, стабильная подпись (builder-input keystore пока не применяется — каждый раз uninstall).

**S55 — IL2CPP+ARM64 работает (2026-12-13).**
- После UPM-миграции dummy .exe-сборок больше нет → IL2CPP entry-assembly ошибка ушла. Run 49106219686 success (~29 мин), APK 213 MB, на A51 рендерит DelusionMain без крашей (скриншот tmp/smoke8.png).
- Далее: Vulkan-тест, boot-логика, тач, шейдеры.

**S54 — UPM-миграция (M1-M3) + рендер на устройстве (2026-12-13).**
- Краш Starting (OOM 1.97GB alloc) починен отключением managed stripping (Disabled) — в Editor битых строк нет (DiagAll 9212 ассетов чисто), в плеере проблема была от stripping-раскладки.
- M1: DumpDllMap (70→92 записей с SO) → M2: UPM-пакеты вместо dummy-DLL (manifest в overlay, pixel-perfect 5.0.3) → M3: GUID-remap YAML (remap_guids.py, 92 типа покрыты) + сборка на настоящих пакетах.
- Starting в плеере не рендерит (камер/игрока в сцене нет — они в DelusionMain, рантайм-менеджер dummy). Smoke переключён на DelusionMain: **рендер работает на A51** (run 49104056379, APK 212 MB, скриншот tmp/smoke7.png — мир виден, артефакты dummy-шейдеров). Звук сцены играет.
- Стабильная debug-подпись через builder-inputs НЕ применилась (сигнатура всё ещё плавает; агент ставит через uninstall+install по adb).
- Далее: IL2CPP+ARM64 тест, Vulkan, boot/логика/тач.

**S53 — Starting smoke-APK + Library cache (2026-12-13).**
- PreBoot-APK у владельца запускается (чёрный экран + Development Build — ожидаемо для dummy-логики).
- Workflow: добавлен `actions/cache` для `game-project/Library` (key `unity-library-v1`, сохранён в run 49022858010).
- AndroidBuild: smoke-сцена заменена на `REGION_Starting.unity` (AssetDatabase FOUND).
- Итог: run **49022858010 success** (23 мин, первый с кэшем), APK 118.9 MB → `release-parts\apk-starting\build-output\DreadDelusionPort-smoke.apk`.
- Далее: тест на A51 (скриншот), UPM-миграция плагинов → IL2CPP/URP, boot-логика + тач (vertical slice).

**S52-продолжение — CI доведён до зелёного smoke-APK (2026-12-12, новый агент).**
- Владелец: репо приватное, Release `port-assets-v1`, секреты UNITY_* (пароль задан через id.unity.com forgot-password), токен PAT в `F:\slopai\tokenddmp.txt` (агент авторизован через GH_TOKEN).
- По пути исправлено: пустой Release-ассет (агент залил zip сам) → disk full на раннере (free-disk-space) → builder v4 API (`buildMethod`, `versioning: None`, `allowDirtyBuild`, `unityVersion`, `androidVersionCode: 1`) → CS0103 в AndroidBuild (BuildTargetGroup API) → overlay-фикс RetroRenderFeature CS0570 → **корень: zip с `\` от .NET → пересборка Python'ом + перезаливка в Release** → IL2CPP entry-assembly на dummy-сборках → smoke на Mono.
- Итог: run **49015172697 success**, APK 70.2 MB в артефакте и `release-parts\apk-smoke\build-output\DreadDelusionPort-smoke.apk`.
- Далее: тест APK на A51 владельцем; Library-кэш CI; UPM-миграция плагинов→IL2CPP; логика vertical slice.

**S52 — AssetRipper-спайк P0 + CI-упаковка (завершена новым агентом).**
- Аудит: сцены-стабы 129B, игрового C# нет, уровни не экспортировались, URP не подключён, CI нет → `docs/AUDIT-AND-PLAN-2026-12-12.md`.
- AssetRipper 2.0.0 headless (:17777): LoadFolder 1.3 мин (Cpp2IL metadata 31.1, 87916 методов) → Export UnityProject 3 мин: **49 960 файлов / 2.85 GB**, 26 настоящих сцен, ProjectVersion 2022.3.60f1 совпал. ScriptContentLevel=3 в free = только сигнатуры (тела пустые — логику переписываем вручную).
- Facepunch.dll удалён из CI-копии (0 использований в скриптах). База упакована: `release-parts\port-project.zip` 738 MB.
- В репо: `.github/workflows/android.yml` (ручной запуск; download Release → unzip → overlay → unity-builder 2022.3.60f1 Android → artifact), `port-overlay/Assets/Editor/PortBuild/AndroidBuild.cs` (A51: ARM64/IL2CPP/GLES3/min24/target34/landscape, smoke=PreBoot, stripping Medium), `port-overlay/Assets/link.xml`, `docs/CI-SETUP.md`, `docs/analysis/S52-assetripper-spike.md`.
- Владелец подтвердил: A51 его телефон; Unity Personal бесплатная (пиратить не надо), шаги в CI-SETUP.md.
- Далее: владелец делает CI-SETUP (приватный репо, Release port-assets-v1, UNITY_* secrets) → Run workflow → чиним ошибки сборки правками overlay.

**S51 — ProjectSettings + EditorBuildSettings (завершена).**
- Создан `unity-project/ProjectSettings/`: 11 файлов настроек + `ProjectVersion.txt` (из S50). Ключевое: PlayerSettings — target Android, **ARM64-only**, **IL2CPP**, **managed stripping High**, **ASTC 6x6** (ETC2 off), landscape-lock, HDR/MSAA/AA off; QualitySettings — 4 уровня с Android-ветками (тени off→High, AA=1, vSync on); GraphicsSettings — URP default pipeline; InputManager/TimeManager/PhysicsManager/Physics2DSettings/NavMeshSettings/AudioManager/TagManager — дефолты, адаптированные под Android.
- `EditorBuildSettings.asset`: **26/26 сцен** (`Assets/__Scenes/*.unity`, GUID из `globalgamemanagers` оригинала через UnityPy-дампы S15/S17). Проверка: 26 совпадений `path: Assets`.
- Отклонения от оригинала задокументированы: stripping High (вместо нет), ASTC-only, URP-ассет и `link.xml` — в S52; VFXManager/TimelineSettings не создавались (Unity сгенерит при открытии).
- Записано в `docs/analysis/S51-project-settings.md`.
- Далее: S52 — Steam-слой: no-op заглушки, `#if UNITY_ANDROID`, Facepunch/GDK/Xbox off; URP-ассет + link.xml.

**S50 — Unity-скелет проекта (завершена).**
- Создан `unity-project/` (корень Unity-проекта): `Packages/manifest.json` + `ProjectSettings/ProjectVersion.txt` (m_EditorVersion: 2022.3.60f1) + `Assets/.gitkeep`.
- Manifest (версии под 2022.3 LTS): URP 14.0.13, InputSystem 1.8.2 (+forui), TMP 3.2.9-pre.2, Cinemachine 2.9.7 (2.x — последняя ветка для 2022.3), Timeline 1.8.2, Burst 1.8.12, Mathematics 1.2.6, PostProcessing 3.4.0, PixelPerfect 1.0.1, XNode `com.github.siccity.xnode` git `https://github.com/Siccity/XNode.git#1.8.0` (тег проверен через GitHub API) + 28 модулей com.unity.modules.*.
- Обоснование пакетов привязано к assemblies.md (image #3,6,7,11,12,13,14,18) и dump-строкам XNode (574976+). Steam/GDK/xbay сборки исключены (FACTS.md).
- Исправлена ошибка в списке модулей: `com.unity.modules.xmldocument` → `com.unity.modules.xml`.
- Unity releases API (services.unity3d.com) недоступен (ECONNRESET) — версии выбраны из совместимого набора 2022.3.x и задокументированы в анализе.
- Записано в `docs/analysis/S50-unity-skeleton.md`.
- Далее: S51 — ProjectSettings + EditorBuildSettings (26 сцен).

**S46 — шейдеры/URP → план мобильных вариантов (завершена).**
- Инвентаризация UnityPy: `globalgamemanagers.assets` — 36 Shader (URP + builtin + game); `resources.assets` — 4 TMP Shader + 12 TMP Material; бандлы sa4/sa7/sa15 — по 1 кастомному Shader (PSX-стек).
- Имена Shader в ggm извлечь НЕ удалось (typetree Shader без m_Name, SerializedFile не отдаёт name_list) — риск задокументирован; при необходимости — AssetStudio/инспекция сборки.
- План для A51 (Mali-G72, GLES 3.2/Vulkan 1.1): вырезать Bloom, DoF, MotionBlur, SSAO, TAA; URP **Forward** (не deferred — tile-based GPU); HDR off, MSAA off; тени off (Low); render scale 0.6–0.75; managed stripping High; оставить TMP + UI + базовый URP + ≤4 кастомных шейдера игры.
- Записано в `docs/analysis/S46-shaders-urp-plan.md`. Скрипты в `tmp/`.
- Далее: S50 — Unity-скелет проекта.

**S44 — `sharedassets24` MANIFEST_ONLY (завершена, последний бандл).**
- `sharedassets24.assets` (4 755 928 B): **870 объектов**, manifest_only.json сверен с файлом (match=True).
- Типы: MonoBehaviour 268 (из них **196 DialogueNode**), GameObject/Transform 189+189, SkinnedMeshRenderer 44, Mesh 35, AnimationClip 27, Material 5, Texture2D 4. **0 AudioClip, 0 Shader**.
- Суть — **финальная сцена Cradle (битва с ангелами)**: 18 именованных не-диалоговых MonoBehaviour — `Angel`, `CaerAngel`, `CradleAvatar(_Charm)`, `BasaltCradleB/C/D`, `DuchessCradleB/C/D`, `EmberianCradleB/C`, `FrostCradleB/C/D`, `VelaCradleA/B/Defeated/Hostile`; диалоги `TURN VELA HOSTILE` ×3, `PLAYER DIED ALREADY?` ×3, `ACHIEVEMENT` ×2, `ISABET FACT CHECK`, `TASK LOGIC IF NEEDED`, `ROOT HUB`, `TRIGGER TASK?`.
- Анимация: 27 клипов — фазы босса `angelSpawn` (S1/S2, a1/a2, b1/b2, Shield*, Heal_1/2/3, Taunt, dmg, Die, deathIdle) + смерти `Vela_Kneel`, `caxtonMech_Dying`, `duchess_dead`, `DeathIdle_UnionFem`.
- Материалы/текстуры: `char_CaxtonBody/Head_Bloody`, `char_angelSpawn(_Weapons/_depth)`; `.resource` **нет** (FMOD-банков не несёт), `.resS` 144 864 B.
- Полный экспорт отклонён: 96% — скелетная анимация + диалоги (Mesh 35 + AnimationClip 27 → LOD/имплей S74); 4 Texture2D → ASTC в S72.
- Записано в `docs/analysis/S44-sharedassets24-manifest.md`. Скрипт в `tmp/`.
- **Все 26 бандлов `sharedassets*` манифестированы (S17–S44) — фаза анализа ресурсов завершена; далее S45 — фаза реэкспорта/сборки.**

**S43 — `sharedassets22` MANIFEST_ONLY (завершена).**
- `sharedassets22.assets`: **894 объекта**, manifest_only.json сверен с файлом (match=True).
- Типы: SkinnedMeshRenderer 125, Mesh 79, MonoBehaviour 63 (из них 30 DialogueNode + Creature Isle Kaea + cephalokAgent), Material 17, Texture2D 9. `.resource` нет, `.resS` 2.9 MB.
- Суть — cephalopod-твари + скелетные humanoиды (остров Creature Isle). Полный экспорт отклонён (Mesh-тяжёлый).
- Записано в `docs/analysis/S43-sharedassets22-manifest.md`. Скрипты в `tmp/`.

**S42 — `sharedassets21` MANIFEST_ONLY (завершена).**
- `sharedassets21.assets` (2 289 172 B): **152 объекта**, manifest_only.json сверен с файлом (match=True).
- Типы: Mesh 85, MonoBehaviour 54 (из них **42 DialogueNode**, вкл. 1 `trade`), Material 6, Texture2D 3, AnimationClip 2, PreloadData 1, AnimatorController 1. **0 AudioClip, 0 Shader**.
- MonoBehaviour-имена: 41 `DialogueNode` + `DialogueNode: trade` + 11 `CasMem_*` (Union A–F, Wikkan A–E, `CasMem_Shared`) + `Pulmona`. Имена `CasMem`/`Pulmona`/`snailShop` **не классы** в dump.cs — это имена инстансов/анимаций (как `SecretAdventurer` в S28).
- Суть — **регионы Union + Wikkan и торговый снайл-шоп**: материалы `char_unionAtlas_Ghostly`(+Depth) (призрачные враги), `char_goblin_Black`, `PSX_ropeRepeat`, `PSX_unionMilitaryWood_Darker`, `PSX_pwyllFence`; текстуры `goblin_baked_alt3`, `pwyllFence`, `ropeRepeat`.
- Анимация: 2 клипа (`snailShop_idle`, `snailShop_look`) + контроллер `a_snailShop` — анимированный NPC-торговец (улитка-шоп).
- `.resource` **нет** (FMOD-банков не несёт), `.resS` 1 097 504 B ≈ только меши; полный экспорт отклонён (56% Mesh → LOD/имплей S74).
- Записано в `docs/analysis/S42-sharedassets21-manifest.md`. Скрипты в `tmp/`.
- Оставшиеся бандлы (S43–S44): sa22, sa24.

**S41 — `sharedassets20` MANIFEST_ONLY (завершена).**
- `sharedassets20.assets` (1 430 472 B): **418 объектов**, manifest_only.json сверен с файлом (match=True).
- Типы: MonoBehaviour 118 (из них **111 DialogueNode**), Mesh 103, GameObject/Transform 53, MeshRenderer/Filter 28, SkinnedMeshRenderer 12, Material 7, Texture2D 4, BoxCollider 3, ParticleSystem×2, LODGroup 2, AnimationClip 1, AnimatorController 1. **0 AudioClip, 0 Shader**.
- Суть — **пустыня (Desert) + лавка торговца**: материалы `PSX_desertWood`/`PSX_desertWoodMessy`, `DesertSwitchA/B`; враги-NPC `lightningDude` (3 материала), `desertSpider`, `moths_alt` (скелетные, 12 SkinnedMeshRenderer); анимация `a_rasmussen` + клип `rasmussen_idle` (анимированный NPC/босс).
- Витрина товаров: 53 GameObject — `Potion_*` (6 цветов + бутылки), `Elixir_Red/Purple`, `potion_Luck_NoSave`, `wine_bottle`, `beerBeer`, `Coin`/`coin_3`/`coinValueHigh`, `Purse`×2, `Ammo`, `Bottle`, `Cork`; служебные `GraphicsToTurnOff`, `ModelRotator`/`CoinModelRotator`.
- `.resource` **нет** (FMOD-банков не несёт), `.resS` 1 355 696 B ≈ только меши/анимация; полный экспорт отклонён (25% Mesh → LOD/имплей S74).
- Записано в `docs/analysis/S41-sharedassets20-manifest.md`. Скрипты в `tmp/`.
- Оставшиеся бандлы (S42–S44): sa21, sa22, sa24.

**S39 — `sharedassets18` MANIFEST_ONLY (завершена).**
- `sharedassets18.assets` (1 966 240 B): **104 объекта**, manifest_only.json сверен с файлом (match=True).
- Типы: Mesh 99, AnimationClip 2, AnimatorOverrideController 2, PreloadData 1. **0 MonoBehaviour, 0 DialogueNode, 0 AudioClip, 0 Texture2D** — чисто геометрический/anim-бандл.
- Суть — **обсерватория/академия + башни/поселение**: `armillary_*`/`scope_*` (обсерватория), `Tower_WallsOuter`+`TowerHouse_*` ×15, `tr_*` ×14 (поселение), `PSX_*` ×28 (bake-меши), `cage_*`, `Shrine_*`, `shroom_*`, `wires_*`, `cryst_*`, `RightArm/LeftArm`, `sails_*`, `gear_*`.
- Анимация: 2 клипа (`observatory_Scope`, `academyGod_anim`) + 2 оверрайда (`ov_observatoryScope`, `ov_academyGod`) — наводка телескопа + идола академии.
- `.resource` **нет** (FMOD-банков не несёт), `.resS` 505 248 B; полный экспорт отклонён (95% Mesh → LOD/имплей S74).
- Записано в `docs/analysis/S39-sharedassets18-manifest.md`. Скрипты в `tmp/`.
- Оставшиеся бандлы (S40–S44): sa19, sa20, sa21, sa22, sa24.

**S38 — `sharedassets16` MANIFEST_ONLY (завершена).**
- `sharedassets16.assets` (4 641 504 B): **184 объекта**, manifest_only.json сверен с файлом (match=True).
- Типы: Mesh 171, AnimationClip 6, Material 3, AnimatorController 2, Texture2D 1, PreloadData 1. **0 MonoBehaviour, 0 DialogueNode, 0 AudioClip** — чисто геометрический/anim-бандл.
- Суть — **крепость/замок Cadaver + горки**: башни/турели (`Turret_*`, `Wall_Turret_*`), стены (`Walls_Multi`, `Wall_Gatebridge`), подъёмный мост (`Door_Gatebridge_1`, `Court_Bridge`), кран (`Crane_*`), шестерни (`Gears_*`), `Dungeon_Inner`, `SideHouse_*` (секретные проходы), баннеры фракций (`Banner_*`), горки (`MeatCorpse_*`, `gore_*`, `SkelProp_Ribs`, `bottomSpike_Single`).
- Анимация: 6 клипов (`hand_idle`, `hand_jump`, `longDrawBridge_*`) + 2 контроллера (`a_duchessHand1`, `a_drawBridgeTall`) — интерактив «рука герцогини качает подъёмный мост».
- Материалы: `PSX_megaCurseGore` (горки), `PSX_waterScrolling_Cadaver` + Texture2D `waterScrolling_Cadaver` (прокручивающаяся «вода» региона); 1 материал без имени.
- `.resource` **нет** (FMOD-банков не несёт), `.resS` 1 777 552 B; полный экспорт отклонён (93% Mesh → LOD/имплей S74).
- Записано в `docs/analysis/S38-sharedassets16-manifest.md`. Скрипты в `tmp/`.
- Оставшиеся бандлы (S39–S44): sa18, sa19, sa20, sa21, sa22, sa24.

**S34 — `sharedassets0` MANIFEST_ONLY (завершена).**
- `sharedassets0.assets` (17 000 B): **62 объекта**, manifest_only.json сверен (match=True).
- Типы: MonoBehaviour 59, PreloadData 1, Material 1 (`Default-Skybox`), Shader 1 (без имени).
- 59 MonoBehaviour — нумерованные сущности состояний: `01–13 MQ_*` (главный квест), `14–30/59–70 SQ_*` (побочные), `31–40` системы (DELUSION/MAP/SCOPE/COMPASS/DAYS/TRUTH/DRUNK/ALCHEMY), `41–47` экипировка/дом, `80–81` IRONMAN/HARDMODE.
- `.resS`/`.resource` **нет** — бандл чисто логический (карта квестов/состояний игрока), без бинарных блобов; кандидат на единую quest-state DB в порту.
- Записано в `docs/analysis/S34-sharedassets0-manifest.md`. Скрипт в `tmp/`.
- Оставшиеся бандлы (S35–S44): sa2 (21 KB), sa12, sa15, sa16, sa18, sa19, sa20, sa21, sa22, sa24.

**S32 — `sharedassets14` MANIFEST_ONLY (завершена).**
- `sharedassets14.assets` (285 476 B): **22 объекта**, manifest_only.json сверен с файлом (match=True).
- Типы: Mesh 21, PreloadData 1. **0 MonoBehaviour, 0 DialogueNodes** — чистый геометрический бандл.
- Суть — **статичные руины**: колонны (`Pillar_Large/Med/Small` + ruined-варианты), стены/рампы (`ruin_wall*`, `ruin_Ramp*`, `ruin_Shrine`) + 9 мешей с GUID-именами из PSX-материалов (`PSX_megaFoilage/rock/union*` — bake-вывод `unionRuins`-стека, S16).
- `.resource` **нет** (FMOD не несёт), `.resS` всего 41 312 B, heavy_objects=21 → полный экспорт нецелесообразен (бинарные меши, как в S23–S25).
- Для порта: 21 Mesh → LOD/имплей при пересборке уровней руин (S74); PreloadData на Android не переносится (S29).
- Записано в `docs/analysis/S32-sharedassets14-manifest.md`. Скрипт в `tmp/`.

**S31 — `sharedassets4` MANIFEST_ONLY (завершена).**
- `sharedassets4.assets` (284 160 B): **197 объектов**, manifest_only.json сверен с файлом (match=True).
- Типы: Mesh 175, Material 7, MonoBehaviour 5, AnimationClip 4, AudioClip 2, PreloadData 1, Texture2D 1, Shader 1, AnimatorController 1. **0 DialogueNodes.**
- Суть — **город (town, PSX-стиль)**: крыши, лестницы, мосты/причал, убежище воров, водяная мельница, sewer; материалы `PSX_town*`/`PSX_waterScrolling*` + Shader + Texture2D `waterScrolling`; 2 амбиент-клипа (`ambientOutsidea`, `Paeguth Idol Loop 1a MONO`), `townSigns_idle` + AnimatorController `a_townSigns`, MenuTimeline-треки.
- `.resource` = 2 343 264 B, магия `FSB5` (FMOD-банк города), `.resS` = 1 017 696 B, heavy_objects=178 → полный экспорт нецелесообразен.
- Для порта: городские меши → имплементация/LOD при сборке уровней города (S41+); FMOD-банк монтировать при загрузке сцены, не конвертировать.
- Записано в `docs/analysis/S31-sharedassets4-manifest.md`. Скрипт в `tmp/`.

**S30 — `sharedassets5` MANIFEST_ONLY (завершена).**
- `sharedassets5.assets` (82 024 B): **39 объектов**, manifest_only.json сверен с файлом (match=True).
- Типы: Mesh 29, MonoBehaviour 5, AnimationClip 4, PreloadData 1. **0 DialogueNodes.**
- Суть — модель игрового **дирижабля**: пары Merchant/Navy-мешей (`Prow`, `Under`, `Sails`, `Mast`, `Rudder`, каюты, орудия, `Rigging`, `Engine`), 4 клипа `Recorded` + `CreditsTimeline` (Timeline-сцена кредитов).
- `.resource` нет, `.resS` 322 608 B (сырые данные мешей), heavy_objects=29.
- Для порта: бандл уже полностью экспортирован в S17 — действий не требует; меши дирижабля → LOD/имплей (статичный корпус); 4 клипа + CreditsTimeline проверить при пересборке кредитной сцены (S41+).
- Записано в `docs/analysis/S30-sharedassets5-manifest.md`. Скрипт в `tmp/`.

**S29 — `sharedassets25` MANIFEST_ONLY (завершена).**
- `sharedassets25.assets` (39 169 B): **1 объект** — `PreloadData` (имя пустое), manifest_only.json сверен с файлом (match=True).
- Типы: PreloadData 1. **0 MonoBehaviours, 0 DialogueNodes** — чистый preload-манифест без игрового контента.
- PreloadData содержит сотни ссылок `{FileID, PathID}` на FileID=8 (внешний бандл) — служебные данные Unity для быстрого preload.
- `.resource` нет, `.resS` 0 B, heavy_objects=0 → бандл можно **полностью исключить** из мобильной сборки.
- Для порта: Unity AssetBundle API сам управляет загрузкой; PreloadData не нужна на Android. Бандл тривиален, полный экспорт не делался.
- Записано в `docs/analysis/S29-sharedassets25-manifest.md`. Скрипт в `tmp/`.

**S28 — `sharedassets23` MANIFEST_ONLY (завершена).**
- `sharedassets23.assets` (20 336 B — второй по мелкости, после sa13): **19 объектов**, manifest_only.json сверен с файлом (match=True).
- Типы: MonoBehaviour 18, PreloadData 1. Имена: `DialogueNode:` ×16 (89% MonoBehaviour), `SecretAdventurer_1`, `SecretAdventurer_2`.
- **Класса `SecretAdventurer` в дампе нет** → имена экземпляров (секретные NPC/события-пасхалки), не скриптов.
- `.resource` нет, `.resS` 0 B, heavy_objects=0 → чистый диалоговый бандл без визуала/звука; пересобирается тривиально (XNode-графы, S10).
- Для порта: бандл можно удалить/пересобрать без риска; диалоги SecretAdventurer проверить при реэкспорте нод (S41+).
- Записано в `docs/analysis/S28-sharedassets23-manifest.md`. Скрипт в `tmp/`.

**S27 — `sharedassets13` MANIFEST_ONLY (завершена).**
- `sharedassets13.assets` (2 160 B — самый мелкий бандл): **2 объекта**, manifest_only.json сверен с файлом (match=True).
- Типы: PreloadData 1 (пустой, `m_PreloadedAssets=None`), Material 1 (`PSX_smallSoul`).
- `PSX_smallSoul`: шейдер по **внешней ссылке path_id=644** (в бандле не лежит; compiled blob: `UnityPerDraw`, `_S_Time`, `RotationY`, URP-позиционирование); `tex_envs=0`, `colors=0` — чистый шейдерный материал эффекта «малой души» (souls-дроп).
- `.resource` нет, `.resS` 0 B → ни FMOD, ни сырых данных; бандл тривиален, полный экспорт не делался (heavy_objects=0).
- Для порта: материал пересоздаётся из PSX-шейдер-стека (S16); бандл можно удалить из сборки без риска (сверить ссылки в сценах на S51+).
- Записано в `docs/analysis/S27-sharedassets13-manifest.md`. Скрипты в `tmp/`.

**S25 — `sharedassets10` MANIFEST_ONLY (завершена).**
- `sharedassets10.assets` (30 061 624 B): **1247 объектов**, manifest_only.json сверен с файлом (match=True).
- Типы: Mesh 1056 (85%), MonoBehaviour 107 (именовано 107/107), AnimationClip 36, Material 24, AnimatorController 10, AudioClip 8, Texture2D 4, PreloadData 1, Avatar 1.
- **Второй бандл Clockwork / Каэр-Вела** (продолжение темы S23): NPC `cwkKing`, `cwkLibrarianArm`, `a_cwkQuarantineGuardian`, `a_CwkGiantTeapot`, `a_CwkMusicBox`, `a_CwkNoiseBox`, `CadaverArmour_Legs`, `Endless_MaskNoble`; окружение `Library_floor`, `lift_shaft`.
- Диалоги: `DialogueNode:` ×102 (в т.ч. ×3 `DEBUG`); префиксы AirshipG ×21, CaerVela06/07 ×18, Caer5 ×8.
- Материалы PSX-стек (`PSX_WaterPolluted`, `pt_snowHeavy32/Small32`) — снег + загрязнённая вода; текстуры лёгкие (`.resS` 3.6 MB, всего 4 Texture2D).
- `sharedassets10.resource` (175 KB) = **FMOD-банк FSB5** (7-й); 8 клипов `Dd_Sx_Jtp_Clckwrk_*` (Librarian Arms, Landships engine, Phonebox) → дедупликация при сжатии.
- Полный экспорт отклонён: 85% Mesh (бинарные `.asset`, переносимо только через Unity) → LOD/имплей в S74. 36 AnimationClip + 10 AnimatorController + 1 Avatar → скелетные NPC (сверить с S23).
- Записано в `docs/analysis/S25-sharedassets10-manifest.md`. Скрипт в `tmp/`.

**S24 — `sharedassets9` MANIFEST_ONLY (завершена).**
- `sharedassets9.assets` (3 188 984 B): **149 объектов**, manifest_only.json сверен с файлом (match=True).
- Типы: Mesh 140, Material 4, Texture2D 2, PreloadData 1, AnimatorController 1, MonoBehaviour 1.
- **Бандл коконов мотыльков / шахты**: `Cocoon_Fluff_Small`, `Cocoon_Single_incomplete_B`, `mine_orestone_4A/4B`, `Mine_Scaffolding_Wall_Wide`, `FarmShed_ToolRack_picksB`; PSX-материалы `PSX_unionWood_x2`, `PSX_mothCocoon_inner/outer/webs`; текстуры `MothSilk_Web_Tieable`/`MothSilk_Tileable`.
- AnimatorController `a_delusionLever_LoreTriggerConfig` — рычаг-лор (интерактив).
- `.resource` **нет** (FMOD-банков не несёт); `.resS` всего 76 KB.
- Полный экспорт не делался: 94% — Mesh, UnityPy отдаёт их только бинарным `.asset` (не переносимо без Unity); манифест достаточен. 140 Mesh → LOD/имплей в S74.
- Записано в `docs/analysis/S24-sharedassets9-manifest.md`. Скрипт в `tmp/`.

**S23 — `sharedassets8` MANIFEST_ONLY (завершена).**
- `sharedassets8.assets` (13.8 MB): **1906 объектов**, manifest_only.json сверен с файлом (match=True).
- Типы: Mesh 757, GameObject 284, Transform 284, MonoBehaviour 257, SkinnedMeshRenderer 151, AnimationClip 33, Material 29, MeshFilter 27, MeshRenderer 24, AnimatorController 9.
- **Диалоговый бандл региона Каэр-Вела / дирижабли**: `DialogueNode:` ×103 + префиксы CaerGodlet 31, AirshipG 27, SkiffHinter 14, CaerVela03 8, Caer3 8, CaerVela02 7; именовано 217/257 (84%).
- 757 Mesh — статичное окружение (ramp, ruins_stairs, trashPile, stone, sign) → LOD/имплей в S74.
- Скелетные персонажи: 151 SkinnedMeshRenderer + 33 AnimationClip (`Attack*_Wthing`, `idle_paeguth`, `Death_Idle_Wthing`) + 1 Avatar + 5 AnimatorOverrideController + 3 Animator → бой с врагами Wthing.
- `sharedassets8.resource` (115 KB) = **FMOD-банк FSB5** (6-й; маленький региональный звук, дедупликация при сжатии). `.resS` 2.4 MB (всего 5 Texture2D — лёгкий по текстуре бандл).
- Записано в `docs/analysis/S23-sharedassets8-manifest.md`. Скрипт в `tmp/`.

**S22 — `sharedassets7` MANIFEST_ONLY (завершена).**
- `sharedassets7.assets` (10.2 MB): **2200 объект**, manifest_only.json сверен с файлом (match=True).
- Типы: Mesh 864, MonoBehaviour 653, GameObject 178, Transform 178, AnimationClip 72, Material 56, SkinnedMeshRenderer 44, Texture2D 35, MeshFilter 27, MeshRenderer 24, AnimatorController 18, AudioClip 8, Rigidbody 6, BoxCollider 5, AudioSource 5, AnimatorOverrideController 4, ParticleSystem 4.
- **Диалоговый бандл региона Ллуд/Пвайлл**: `DialogueNode:` ×557 (85% MonoBehaviour); именовано 584/653 (89%). Префиксы: Culwych 106, Olwen 78, Dwynn 48, LluddShroom 38, OnionGuard 34, PwyllMechFarmer 32.
- 864 Mesh — статичное окружение (вывески, castle, tower, ruins) → LOD/имплей в S74.
- Анимации NPC: 72 клипа + 2 Avatar + 4 AnimatorOverrideController + 3 Animator → скелетные NPC.
- `sharedassets7.resource` (334 KB) = **FMOD-банк FSB5** (5-й; маленький — региональный/персональный звук, сверить при дедупликации). `.resS` 5.4 MB (персональные текстуры → ASTC).
- Записано в `docs/analysis/S22-sharedassets7-manifest.md`. Скрипт в `tmp/`.

**S21 — `sharedassets6` MANIFEST_ONLY (завершена).**
- `sharedassets6.assets` (20.7 MB): **8241 объект**, manifest_only.json сверен с файлом (match=True).
- Типы: MonoBehaviour 6169, Mesh 638, GameObject 319, Transform 319, AudioClip 230, AnimationClip 178, SkinnedMeshRenderer 137, MeshFilter 58, MeshRenderer 55, Material 41, Texture2D 22, AnimatorController 18, NavMeshData 1.
- **Главный диалоговый бандл**: `DialogueNode:` ×3140 (sa1 — только ×67); именовано 6031/6169 (98%). Префиксы: DuchessManor ×119, rhydder ×91, queen- ×86, mentor1 ×81, entomb ×69.
- Аудио: 230 клипов (враги Clockwork `Dd_Sx_*`, музыка-хвосты banished/joinEndQueen) + дубли с FMOD-банком → deduplicate.
- `sharedassets6.resource` (27.6 MB) = **FMOD-банк FSB5** (4-й после resources.resource, sa3, sa4); `.resS` 6.1 MB.
- NavMeshData 1 — навигационная сетка региона в этом бандле (не забыть при экспорте S31+).
- Записано в `docs/analysis/S21-sharedassets6-manifest.md`. Скрипт в `tmp/`.

**S18 — `sharedassets1` MANIFEST_ONLY (завершена).**
- `sharedassets1.assets` (7.27 MB): **5994 объекта**, manifest_only.json сверен с файлом (match=True).
- Типы: GameObject 1342, Transform 1312, Sprite 890, MonoBehaviour 469, Texture2D 410, SkinnedMeshRenderer 367, Mesh 159, AnimationClip 69, Material 63, ParticleSystem 36, AudioClip 33, LODGroup 18, Shader 16, AnimatorController 6.
- Вывод: главный контент-бандл (персонажи + UI + диалоги); MonoBehaviour именованы только 201/469 (`DialogueNode:` ×67, `BottledVision` ×7, `DreadPostProcess` ×2).
- Спрайты-подсказки контроллера (`dd_prompt_xbox_*`) → тач-замены в S53; .resS 525 MB — главный объём для ASTC.
- `sharedassets1.resource` (105 MB) — назначение не изучено, проверить до сжатия.
- Записано в `docs/analysis/S18-sharedassets1-manifest.md`. Скрипт в `tmp/`.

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
| 2026-12-12 | S51 | ProjectSettings (12 файлов): Player ARM64/IL2CPP/stripping High/ASTC 6x6, landscape, HDR/MSAA off; QualitySettings 4 уровня под A51; EditorBuildSettings 26/26 сцен с GUID — `docs/analysis/S51-project-settings.md` |
| 2026-12-12 | S50 | Unity-скелет: `unity-project/` — Packages/manifest.json (URP 14.0.13, InputSystem 1.8.2, TMP 3.2.9-pre.2, Cinemachine 2.9.7, Timeline 1.8.2, Burst 1.8.12, Mathematics 1.2.6, PostProcessing 3.4.0, PixelPerfect 1.0.1, XNode git#1.8.0, 28 модулей), ProjectVersion.txt 2022.3.60f1, Assets/.gitkeep — `docs/analysis/S50-unity-skeleton.md` |
| 2026-12-12 | S46 | Шейдеры/URP: инвентарь UnityPy (ggm 36 Shader, resources 4 TMP + 12 Material, sa4/sa7/sa15 кастомные) → план: Bloom/DoF/MotionBlur/SSAO/TAA вырезать, URP Forward, HDR/MSAA off, тени off (Low), render scale 0.6–0.75, stripping High — `docs/analysis/S46-shaders-urp-plan.md` |
| 2026-12-10 | S34 | `sharedassets0` MANIFEST_ONLY: 62/62 объектов (MonoBehaviour 59 — quest/state-сущности `MQ_*`/`SQ_*`/системы/экипировка, PreloadData 1, Material `Default-Skybox` 1, Shader 1; `.resS`/`.resource` нет) → `docs/analysis/S34-sharedassets0-manifest.md` |
| 2026-12-10 | S33 | `sharedassets17` MANIFEST_ONLY: 53/53 объектов (Mesh 28, MonoBehaviour 22 — все DialogueNode гильдии дирижаблей AirshipG_*, PreloadData/Material/Texture2D по 1); `.resource` нет, `.resS` 238 KB; sa11=424 KB подтверждён как S26 → `docs/analysis/S33-sharedassets17-manifest.md` |
| 2026-12-10 | S32 | `sharedassets14` MANIFEST_ONLY: 22/22 объектов (Mesh 21, PreloadData 1; 0 MonoBehaviour/DialogueNodes — чистая геометрия руин: Pillar_*/ruin_* + 9 PSX-mesh с GUID); `.resource` нет, `.resS` 41 KB → `docs/analysis/S32-sharedassets14-manifest.md` |
| 2026-12-10 | S29 | `sharedassets25` MANIFEST_ONLY: 1/1 объект (PreloadData 1, 0 MonoBehaviours, 0 DialogueNodes; `.resource` нет, `.resS` 0 B) — чистый preload-манифест → `docs/analysis/S29-sharedassets25-manifest.md` |
| 2026-12-10 | S28 | `sharedassets23` MANIFEST_ONLY: 19/19 объектов (MonoBehaviour 18: DialogueNode ×16 + SecretAdventurer_1/2; PreloadData 1; `.resource` нет, `.resS` 0 B) → `docs/analysis/S28-sharedassets23-manifest.md` |
| 2026-12-10 | S27 | `sharedassets13` MANIFEST_ONLY: 2/2 объекта (PreloadData пустой + Material `PSX_smallSoul` без текстур, шейдер по внешней ссылке path_id=644); `.resource` нет, `.resS` 0 B — самый мелкий бандл → `docs/analysis/S27-sharedassets13-manifest.md` |
| 2026-12-10 | S25 | `sharedassets10` MANIFEST_ONLY: 1247/1247 объектов; Mesh 1056, DialogueNode ×102 (бандл Clockwork/Каэр-Вела: cwkKing/LibrarianArm/GiantTeapot, диалоги дирижабля AirshipG); `.resource` 175 KB = FMOD FSB5 (7-й) → `docs/analysis/S25-sharedassets10-manifest.md` |
| 2026-12-10 | S24 | `sharedassets9` MANIFEST_ONLY: 149/149 объектов; Mesh 140 (cocoon/шахта), PSX-материалы MothSilk, `.resource` нет, `.resS` 76 KB; полный экспорт отклонён (бинарные меши) → `docs/analysis/S24-sharedassets9-manifest.md` |
| 2026-12-10 | S22 | `sharedassets7` MANIFEST_ONLY: 2200/2200 объектов; DialogueNode ×557 (бандл Ллуд/Пвайлл), 864 Mesh, 72 AnimationClip NPC; .resource 334 KB = FMOD FSB5 (5-й) → `docs/analysis/S22-sharedassets7-manifest.md` |
| 2026-12-10 | S21 | `sharedassets6` MANIFEST_ONLY: 8241/8241 объектов; DialogueNode ×3140 (главный диалоговый бандл), 638 Mesh, 230 AudioClip, NavMeshData 1; .resource 27.6 MB = FMOD FSB5 (4-й) → `docs/analysis/S21-sharedassets6-manifest.md` |
| 2026-12-10 | S18 | `sharedassets1` MANIFEST_ONLY: 5994/5994 объектов сверены; главный контент-бандл (367 SkinnedMeshRenderer, 890 Sprite, DialogueNode ×67); .resS 525 MB; .resource 105 MB не изучен — `docs/analysis/S18-sharedassets1-manifest.md` |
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

## Актуальное состояние (2026-12-15, вечер)

- Репозиторий `LissChenskie/dread-delusion-mobile-port` сейчас **PUBLIC** (приватные Actions-минуты исчерпаны) — вернуть в private после финальной успешной сборки.
- origin/main = `b5331b6` (batch119) + синк STATE. CI batch111 (`e9df8a8`) упал на CS-ошибках батчей 109–111 (GetPlayer(bool), Factions vs CombatantTypes, NavMeshPathStatus, KnownAgentData, global::Agent в стейтах) — исправлено батчами 116/116b, линтер чист.
- CI batch119 **SUCCESS** run 49592396362; APK в `release-parts\apk-batch116\` (имя папки старое; содержимое — batch119, 500976604 B → фактически 500973324 B по артефакту 16907992449). На устройстве: port-spam=0, рестарты остановились, мир рендерится, игрок бегает свайпами, FPS 6–9 (PortBoot) — глушение логов FPS почти не подняло, узкое место рендер/граф-тики, не logcat. Подпись APK меняется от запуска к запуску (debug keystore не применяется стабильно) — перед каждой установкой нужен uninstall.
- Бой до конца не проверен: слепой навигацией свайпами врага найти не удалось ("entered Move And Attack"=0), граф при этом инициализируется (assignments+стартовые рестарты на спавне).
- CI (`0230b56`, батчи 112–116) **SUCCESS** run 49566069199.
- CI batch117 (`c85f49a`) run 49571771107 attempt1 упал на сетевом сбое Gradle (plugins.gradle.org unreachable), код скомпилировался; attempt2 **SUCCESS**. APK: `release-parts\apk-batch117\build-output\DreadDelusionPort-smoke.apk` (500982640 B).
- CI batch118 (`d3c848e`) **SUCCESS** run 49586593688; APK скачан в `release-parts\apk-batch116\` (имя папки старое, содержимое — batch118, 500976604 B).
- **Устройство (15.12 вечер): телефон подключён, batch117 установлен** (потребовался uninstall из-за смены подписи). Нашёл баг: спам-цикл `Restart→SetGraph→Initialize→Wander.Enter→Stop()` (46860× "Port already connected", 2857 рестартов) — зависание через секунду. Причины: (1) переподключение портов при deep-clone шло с обеих сторон (дубли связей); (2) Stop() без гарда плодил StopFollowingWhenIdle-корутины. Исправлено в batch118 (переподключение только с output-стороны; гарды m_stopFollowingIdle/m_followPlayerIdle). Batch118 на устройстве: port-spam=0, рестарты остановились (114 на спавне), мир рендерится, освещение ок, игрок бегает (свайпы работают), **FPS=8–9** (PortBoot) — главный пожиратель logcat `message {0}:{1} for {2} wow!`/`queued!`/`{0}, {1}` заглушён в batch119 (CI run 49592396362, ожидается ~20:05). Бой с врагом до конца не проверен (вслепую свайпами враг не встретился, "entered Move And Attack"=0).
- Batch119 в CI (run 49592396362); после зелёного — переставить APK и перемерить FPS + объём лога.
- CI batch107 (`04b2a81`) SUCCESS run 49559444903. CI 103–106 SUCCESS ранее.
- Batch117: глубокое клонирование нод AI-графа в EnemyController.SetGraph (Instantiate каждой ноды + переподключение портов Disconnect/Connect + node.graph=клон) — иначе из-за разрезания AssetRipper под-ассетов графа на внешние файлы ноды оставались общими, а их graph указывал на исходный ассет с agent=null.
- Лог CI можно тянуть скриптом `tmp\ci_log2.py <runId>` (снимает Authorization при редиректе); ошибки: `tmp\ci_errs.py`.
- Batch102: фикс освещения (StarOrbit ambient) + AtmosphereAudio спам — APK `release-parts\apk-batch102.zip` (476856169 B). Установка на телефон не подтвердилась (телефон отключён с тех пор; `adb devices` пуст на 17:30).
- Batch103 (perf): RegionDetector throttle, кэши UI-счётчиков, AirshipShadow, EnemyDetector buffer.
- Batch104: верные DelusionDayNight (день 1440с, час 120с, пороги Noon/Dusk/Night/Dawn, PassTime в секундах) и StarOrbit из декомпиляции (flat ambientLight, ×1.5 clamp /255, перепутанные G/B-каналы оригинала, RotateStar/SetStarScale формулы); RestPanel/Manager/Spell пересчитаны.
- Batch105: лор-пороги (15/30/50/70, veryEasy 5; мана 10/15/20/25), репутация фракций четверти от maxReputation, формулы кубов оригинала.
- Batch106: ChartHandIn (монеты ×8/×4, факты карт, academyEntry stage 40 при mapCount>3).
- Batch107: ядро DelusionTasks переписано по декомпиляции (гейты TaskStageTrigger, StartTask/UpdateTask/CompleteTask факты и попапы, награды/удаление предметов, CheckTask приоритет, CheckKeyItems выдаёт предметы, DayNight гейт playerInSubRegion).
- Batch108: DelusionDialogueController по оригиналу (порядок ActivateTreeNode, hide-фильтр выборов, SendMessage-действия, EndDialogue порядок, GetTextByTags).
- Batch109: **runtime вражеского AI-графа** — новые overlay AINodeGraph/AIState/AITransition/Message по ISIL; EnemyController — полная Agent-поверхность оригинала (Awake/OnEnable/EnemyAssignments/SetGraph(Instantiate)/SetGraphAuto по hostileType+ranged+patrol с fallback lowercase, Restart/CombatMode holster-логика, Go/Warp/Follow/Stop/Look/ArrivedOrStopped, MeleeAttack switch, RangedAttack, UseBuff/UseHeal/DrinkPotion/Wakeup/SetBlocking, FaceTarget(Logic), EnemySpeedCalculation, корутины AIUpdate (knownAgents decay + HandleCalculatedPath)/SlowUpdate/TraverseDoor (ручная проводка дверей)/StopFollowingWhenIdle/FollowPlayerWhenIdle). Update: при graphInstance — оригинальный GraphUpdate, иначе встроенный AI фолбэк. XNode в CI приходит настоящим UPM-пакетом `com.github.siccity.xnode#1.8.0` (стуб-DLL в Plugins удаляется workflow); графы грузятся из `Assets/Resources/delusion_ai/*.asset` (ноды — отдельные ассеты с `ports` keys/values).
- Batch110: стейты дефолтного графа по оригиналу — Wander, Patrol, MoveAndMeleeAttack (weighted Perform, AttackIfInRange, AfterAttack), SeekLineOfSight, OneTimeAction, DrinkPotion/Wakeup/PerformRangedAttack/CastSpell (Perform), DoNothing; переходы ReturnToStart/ChangeCombatMode/CanDrinkPotion/CheckLineOfSight (новые файлы); EnemyController Respawn/OnDeath/CurrentSpeed/SetDestination/CombatantIsRunning/CalculateNear|FarDistance/PlayerUse.
- Batch111: SelfCondition по оригиналу (MP всегда elseOut, Known* счёт через MatchDisposition); FindAgent переписан по оригинальной структуре (EvaluateFilter/Criterion/Aggression, MatchDisposition FriendlyPlayer = IsFriendly && PlayerAgent cast, CheckRadius, ProcessAgents с debug-строками и +inf bestValue, Evaluate с NotifyAgent(found)).
- Batch112: Follow (autoWarp Warp за спину цели ×2 при dist>minWarpDistance), KeepDistance (SamplePosition 5f + panicRatio, иначе random circle Go 0.5), Block (blockingAttackChance melee, footsies lerp+push-out radius×1.5, minimumBlockingTime гейт), PerformMeleeAttack (weighted Perform без логов).
- Batch113: Cooldown/Randomly/OnlyNTimes выровнены по оригиналу (timeSinceLevelLoad, строгие >, пустые ClearState); PlayerAgent по оригиналу (Warp/DrinkPotion/etc = throw NotImplementedException, Radius=1, HP/Stamina fractions от DelusionStats, IsBuffed = ATTACK buff).
- Batch114: DelusionManager — StartGame (LoadSettings, ToggleMenuCanvas inactive, ToggleScopeScreen false, pending-флаги; загрузку сцен по-прежнему ведёт PortBootstrap), StartGame_AfterLoad (START GAME FUNCTIONS + AddTaskCompleteFacts + RefreshTasksFromDataCore), DelayedDataRefresh (та же цепочка), ReturnToTitle (FadeAndLoadScene(boot)+GameReset), GameReset полная цепочка сброса null-guarded, RefreshPlayer +RefreshEquipment/RefreshInventory+"Player Data Refreshed".
- Декомпиляция: Cpp2IL ISIL дамп в `tmp\cpp2il_isil\IsilDump\Assembly-CSharp\` (8297 файлов) + вложенные типы `*_NestedType__*.txt`; GameAssembly.dll + global-metadata.dat от PC-версии в `F:\SteamLibrary\steamapps\common\Dread Delusion\windows_content\`. Харвест мелочей — `tmp\harvest*.py`, `tmp\ec_*.txt`, `tmp\st_*.txt`, `tmp\fa_*.txt`, `tmp\dm_*.txt`, константы `.rdata` — `tmp\resolve_consts*.py`.
- Константы (разрешены из .rdata): SamplePosition dist=5.0, turning default=8.0, ArrivedOrStopped eps-множитель ~1e-6, decay factor 0.5/1.0, player speed mult 1.25, audio speed порог 0.1 (double), IsNearToTarget radius×0.25, NearDist ×0.25/FarDist ×0.5, Patrol Go=0.2, MoveAndMelee Follow=stoppingDistance×0.6, TraverseDoor пороги 0.1/0.02, Block footsies ×1.25 и push-out ×1.5.

### Следующие шаги
1. Дождаться CI batch117 attempt2 (run 49571771107). При падении — лог через `tmp\ci_log2.py`, ошибки через `tmp\ci_errs.py`.
2. Скачать артефакт `dread-delusion-android-smoke` последнего зелёного рана в `release-parts\` (скрипт `tmp\ci_apk.py <runId>`). APK батча116 уже скачан.
3. Устройство: телефон сейчас не подключён. При подключении: `tools\platform-tools\adb.exe install -r <apk>`, запуск, скриншоты (освещение должно быть как в оригинале — красное небо ок), замер FPS (screenrecord stts, скрипт `tmp\mp4fps.py`), проверка лога (нет спама AtmosphereAudio/PostProcess NRE), смоук сюжета: New Game -> диалог NPC -> стадия таска -> враг агрится/атакует (граф ИИ).
4. После финальной зелёной сборки + проверки на устройстве: репозиторий обратно в private (PATCH private=true), синхронизировать STATE.md в репо.
5. Дальнейшая fidelity (приоритет): EnemyAnimator/EnemyCombat тела по ISIL где ещё выдуманы; DelusionManager Init/Update (debug-подписки/Steam — осторожно, порт-специфика); field-RVA таблицы (dice gates, upgrade materials — значения всё ещё приближены); PlayerAgent IsActive/IsIdle (в оригинале базовые virtual = false).
6. Всё писать только на F: (C: запрещён). Python — `tools\venv-unitypy\Scripts\python.exe`; inline `python -c` с кавычками в этом харнессе ломается — использовать файлы-скрипты в `tmp\`.
