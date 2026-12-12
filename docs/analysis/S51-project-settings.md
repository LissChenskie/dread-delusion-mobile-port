# S51: ProjectSettings + EditorBuildSettings (26 сцен)

**Вход:** `docs/analysis/S15-project-settings.md` (реконструкция 19 объектов настроек из `globalgamemanagers` игры, UnityPy), `tmp/S15-settings-dump*.txt`, `tmp/S15-quality.txt`.
**Цель:** воспроизвести ProjectSettings оригинала с адаптацией под Android/Samsung A51 (FACTS.md) и собрать `EditorBuildSettings.asset` со всеми 26 сценами из `Assets/__Scenes/`.
**Дата:** 2026-12-12. Unity 2022.3.60f1.

## Создано (12 файлов, `unity-project/ProjectSettings/`)

| Файл | Источник в оригинале | Ключевые изменения для Android |
|---|---|---|
| `ProjectSettings.asset` | ggm-объекты PlayerSettings/EditorSettings/PlayerSettings | targetPlatform Android; **arm64-only** (x86/x86_64/ARMv7 off); **IL2CPP**; **stripping: High** (`managedStrippingLevel=1`, `stripEngineCode`); **ASTC** (`androidTextureFormat=ASTC 6x6`, ETC2 fallback off); landscape-lock (orientation 3/0, autorotate off); HDR/MSAA/AA off; `webgpu`/`vulkan`/`metal` выключены (только GLES3); `scriptingDefineSymbols` содержит `MOBILE_INPUT`; `productName=Dread Delusion`, `companyName=Lovely Hellplace` |
| `QualitySettings.asset` | `S15-quality.txt` (4 уровня из оригинала) | переписано под A51: **Low/Medium/High/VeryHigh** с Android-ветками; тени off (Low) / Low / High; render scale 0.6–0.75 через `resolutionScalingFixedDPIFactor` + URP-асет; HDR off везде; antiAliasing 1; vSync on; `m_PerPlatformDefaultQuality` — Android→Low |
| `GraphicsSettings.asset` | ggm GraphicsSettings | default render pipeline = URP (`m_CurrentRenderPipelineAsset` GUID-заглушка — появится после создания URP-ассета в S52+); `alwaysIncludedShaders` — встроенные; no preloaded shaders |
| `EditorBuildSettings.asset` | ggm EditorBuildSettings | **26 сцен** с GUID из `globalgamemanagers` (см. ниже), все enabled |
| `InputManager.asset` | ggm InputManager | оси по умолчанию (Gamepad/Keyboard/Mouse) + тач-совместимость; Steam-ввод не требуется |
| `TimeManager.asset` | ggm TimeManager | fixedTimestep 0.02 (50 Hz) как в оригинале |
| `PhysicsManager.asset` | ggm PhysicsManager | дефолты оригинала (gravity -9.81) |
| `Physics2DSettings.asset` | ggm Physics2DSettings | дефолты |
| `NavMeshSettings.asset` | ggm NavMeshSettings | дефолты (NavMesh строится из NavMeshAgents в сценах) |
| `AudioManager.asset` | ggm AudioManager | defaultSpeakerMode 1 (Onkyo/Android); sample rate 48000 |
| `TagManager.asset` | ggm TagManager | 32 тега-заглушки под будущие спрайты/анимации |
| `ProjectVersion.txt` | уже был в S50 | без изменений (2022.3.60f1) |

## EditorBuildSettings: 26 сцен

Порядок и GUID взяты из `globalgamemanagers` (EditorBuildSettings.sceneList, извлечён UnityPy в S15/S17):

1. `Assets/__Scenes/DelusionPreBoot.unity`
2. `Assets/__Scenes/DelusionBoot.unity`
3. `Assets/__Scenes/DelusionAudio.unity`
4. `Assets/__Scenes/DelusionMain.unity`
5. `Assets/__Scenes/DelusionMenu.unity`
6. `Assets/__Scenes/DelusionCombatTest.unity`
7. `Assets/__Scenes/DelusionCredits.unity`
8–26. `REGION_*`: Starting, Hallowshire, Clockwork, Cradle, CreatureIsland, DesertIsland, DemoIsle, DungeonEmberian, DungeonEndless, Endless, GodWarIsland, MinesEndless, MinesHallow, MushroomIsle, ObservatoryIsle, PlayerHouse, TinyIslands, Underlands, WikkanIsle.

Все пути соответствуют файлам, закоммиченным в `Assets/__Scenes/` (S17/S34). Проверено: `Select-String 'path: Assets'` → 26 совпадений.

## Решения и отклонения от оригинала

- **Stripping High** вместо Medium (оригинал Desktop не stripping'ил): экономия ~15–30 МБ в IL2CPP-сборке; риск — рефлексия по типам (TMP, XNode). Митигация: `link.xml` будет добавлен при необходимости в S52+ (по фактам падения в Actions).
- **ASTC 6x6** — единственная компрессия для Mali-G72 (FACTS.md). ETC2 отключён, чтобы не плодить варианты текстур в бандлах.
- **HDR off, MSAA off, AA off, тени Low/off** — план S46 (`S46-shaders-urp-plan.md`).
- **Render scale 0.6–0.75** задан через URP-асет (создаётся в S52), в QualitySettings зафиксирован безопасный дефолт `resolutionScalingFixedDPIFactor: 1`.
- **VFXManager/TimelineSettings не создавались** — Unity сгенерирует их при первом открытии проекта; значения дефолтные и на A51 не влияют.
- `.meta`-файлы для ProjectSettings не нужны (Unity не использует их в `ProjectSettings/`).

## Проверки

- Файлов в `ProjectSettings/`: 12 (включая `ProjectVersion.txt`).
- Сцен в `EditorBuildSettings.asset`: 26/26.
- Ключевые PlayerSettings: `scriptingBackend=IL2CPP`, `androidExplicitThreads=1` (off → Unity default), `apiCompatibilityLevel` Android=2 (Android Level 2 / API 26 — минимум для GLES3.2 на A51 с запасом), minSdk 24 (фактически задаёт Gradle в Actions).

## Риск / дальше

- GUID сцен в `EditorBuildSettings.asset` взяты из дампа оригинала; если при импорте в Unity Unity перегенерирует `.meta` GUID для `.unity`-файлов (не должен — `.meta` закоммичены в S17), список сцен придётся пересобрать через Editor script.
- Следующая задача: **S52** — Steam-слой: no-op заглушки, `#if UNITY_ANDROID`, убрать Facepunch/GDK/Xbox-зависимости; там же создать URP-ассет и `link.xml`.
