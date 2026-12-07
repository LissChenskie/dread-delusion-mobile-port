# ROADMAP — Dread Delusion Mobile Port

> Одна строка = одна будущая сессия. **ОДНА сессия = ОДНА задача.**
> Готовые open-source решения с GitHub предпочтительнее самописных.
> Ассеты в git не коммитить. Всё состояние — на `F:`, диск `C:` не трогать.

| # | Задача |
|---|---|
| S01 | Bootstrap: `env.ps1`, `FACTS.md`, `ROADMAP.md`, `STATE.md`, скелет репо + `.gitignore` |
| S02 | Индекс дампа: потоковым скриптом `docs/index/classes.tsv` (typeDefIndex, namespace, class, startLine, endLine) + `assemblies.md` |
| S03 | `DelusionPreBoot` + `DelusionBoot` + `RuntimeInitializeOnLoads.json` → порядок загрузки |
| S04 | `DelusionManager` → состояния игры, точки входа |
| S05 | `DelusionInput` + `DelusionInputAsset` → все action maps/bindings таблицей (основа тач-управления) |
| S06 | `DelusionSteam` + `Kittehface.Platform` / `AndroidSKUInfo` → что заглушить, какие Android-хуки есть |
| S07 | `GameSettings` + URP/quality → параметры под A51 |
| S08 | Сейвы: `ISaveable`, `SaveSlot`, `UserData`, `Profiles` → формат и пути (`persistentDataPath`) |
| S09 | `RegionSceneManager` + `RegionSceneLoader` → схема стриминга |
| S10 | `PlayerMove` / `PlayerLook` / `PlayerRaycast` → оси, чувствительность, маппинг на тач |
| S11 | UI: `DelusionGUI` / `DelusionMenu` / `CanvasScaler` / TMP → safe area, DPI, масштаб 2400x1080 |
| S12 | Audio: `DelusionAudio` / `DelusionMusic` → план сжатия (Vorbis, mono, стриминг) |
| S13 | firstpass + нативные плагины → список вырезаемого |
| S14 | venv на `F:` + UnityPy или AssetRipper CLI в `tools/`, проверка на `level0` (8 KB) |
| S15 | `globalgamemanagers` → реконструкция `ProjectSettings` (Quality, Graphics, Input, Tags, Layers, Time, Physics) |
| S16 | `resources.assets` + unity default resources + `unity_builtin_extra` → шрифты/TMP/базовые шейдеры |
| S17 | `sharedassets0/2/5` (мелкие) → пилотный экспорт в `extracted/` + `manifest.json` |
| S18..S30 | по одному файлу: остальные `sharedassetsN` (крупные — только манифест типов, без дампа в чат) |
| S31..S45 | по одному: `level0..level25` (сцены, префабы, террейны) |
| S46 | Шейдеры/URP → план мобильных вариантов, что вырезать (Bloom/DoF/MotionBlur/SSAO) |
| S50 | Unity-скелет: `Packages/manifest.json` (URP, InputSystem, TMP, Cinemachine, XNode, Burst) под доступную 2022.3 LTS |
| S51 | `ProjectSettings` из S15 + `EditorBuildSettings` со списком 26 сцен |
| S52 | Steam-шим: no-op заглушки, `#if UNITY_ANDROID`, удаление Facepunch/GDK/Xbl |
| S53 | Тач-управление: SimpleInput (MIT) или InputSystem OnScreen + мост по таблице S05 |
| S54 | URP-пресеты A51: Low/Med/High, render scale, тени, LOD, dynamic resolution |
| S55 | Android `PlayerSettings`: ARM64, IL2CPP, minSdk 24, targetSdk 34, ASTC, stripping High, Incremental GC, GLES3 затем Vulkan |
| S56 | GitHub Actions: `.github/workflows/android.yml` (game-ci/unity-builder, секреты лицензии, artifact APK/AAB, кэш Library) |
| S57 | Keystore + подпись через секреты (не в репо) |
| S58 | Первый прогон CI → лог в `docs/ci/`. Дальше **ОДНА ошибка = ОДНА сессия** (S59, S60...) |
| S70 | `adb logcat`: baseline fps/RAM |
| S71 | render scale |
| S72 | текстурный бюджет |
| S73 | тени/свет |
| S74 | батчинг/окклюзия |
| S75 | GC-аллокации в `Update` |
| S76 | время загрузки региона |
| S77 | троттлинг (10+ мин) |
| S78 | размер APK/AAB |

---

## Правила ведения

- После каждой сессии обновлять `STATE.md` (`done` / `next` / `blocked` / `artifacts` / `notes` / `last_session`).
- Длинный результат — в файл под `docs/`, в чат только ≤ 50 строк.
- Не начинать следующую задачу без явного указания.