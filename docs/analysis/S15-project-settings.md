# S15: Реконструкция ProjectSettings из `globalgamemanagers`

**Источник:** `F:\SteamLibrary\steamapps\common\Dread Delusion\windows_content\Dread Delusion_Data\globalgamemanagers`
**Инструмент:** UnityPy 1.25.4 (`tools/` игнорируется git → скрипты в `tmp/`: `S15_extract_settings.py`, `S15_extract_settings2.py`, `S15_extract_quality.py`; дампы: `tmp/S15-settings-dump.txt`, `S15-settings-dump2.txt`, `S15-quality.txt`)
**Дата:** 2026-12-10

Все 19 объектов-настроек получены без ошибок.

## 1. Движок и базовые настройки

| Параметр | Значение | Примечание для порта |
|---|---|---|
| Версия Unity | **2022.3.60f1** | целевая версия сборки |
| productName | `Dread Delusion` | |
| companyName | `Lovely Hellplace` | |
| targetDevice | 2 (Desktop) | → Android (1) |
| defaultScreenOrientation | 4 (Landscape Right) | на A51 оставить Landscape (обе стороны разрешены) |
| allowedAutorotateTo* | все 4 = True | ограничить landscape для мобильных |
| runInBackground | True | оставить |
| usePlayerLog | True | на релизе выключить |
| AndroidEnableSustainedPerformanceMode | False | **включить** для A51 (стабильный троттлинг) |
| m_GraphicsAPIs (BuildSettings) | [2] | в списке билда; для Android → Vulkan(2)/GLES3(7) по бюджету |

## 2. QualitySettings (3 уровня, текущий = 0 "Low")

| Уровень | shadows | shadowRes | shadowDist | vSync | AA | aniso | pixelLights | lodBias | reflProbes | softVegetation |
|---|---|---|---|---|---|---|---|---|---|---|
| 0 Low | Off | – | 20 | 0 | 0 | 0 | 0 | 0.4 | нет | нет |
| 1 Medium | Soft | Low | 20 | 1 | 0 | 1 | 1 | 0.7 | нет | нет |
| 2 High | Hard2 | Medium | 40 | 1 | 0 | 1 | 2 | 1.0 | да | да |

- `customRenderPipeline` у всех уровней = null → единый URP-пайплайн в GraphicsSettings.
- `globalTextureMipmapLimit = 0`, `maximumLODLevel = 0`, `realtimeGICPUUsage = 25` на всех.
- **A51:** старт с Low, целевой — Medium; High не предлагать (Adreno 618).

## 3. GraphicsSettings (URP)

- `m_CustomRenderPipeline` → PPtr(FileID=1, PathID=2364) — внешний URP-ассет; **URP подтверждён**.
- TierSettings Tier1–3: `renderingPath=1` (Volumetric/Forward), `useCascadedShadowMaps=True`, `enableLPPV=True`, `hdrMode=1`, `useHDR=True`; Tier3 с realtimeGICPUUsage=50.
- `m_AlwaysIncludedShaders` — 37 шейдеров всегда в сборке (URP core + post).
- `m_TierSettings` (legacy) и `m_GraphicsAPIs=[2]` из BuildSettings: мобильная сборка должна явно задавать API.

## 4. TagManager — Tags и Layers

**Tags (19):** `EnemyElite, Destructible, Enemy, RayTrig, NPC, PlayerDamage, Smashable, RayTrigLore, RayTrigPick, RayTrigTalk, RayTrigBed, RayTrigParent, RayTrigDoor, RegionTrigger, RayTrigTeleport, BlocksRaycast, Combatant, CombatDummy, AirshipDock`
→ все нужны для логики (RayTrig* — интерактивные триггеры, AirshipDock — космолёт). Переносим 1:1.

**Layers (32, пустые на индексах 6,7):**
`0 Default, 1 TransparentFX, 2 Ignore Raycast, 3 RegionPlayer, 4 Water, 5 UI, 6–7 (пусто), 8 Invisible, 9 Terrain, 10 PostProcess, 11 RaycastLayer, 12 ItemCamera, 13 NPC, 14 ProximityTrigger, 15 Illusion, 16 DamageDetection, 17 LoreSpecs, 18 Arrow, 19 SkyboxLayer, 20 RegionLayer, 21 EditorOnly, 22 PlayerClipsThrough, 23 Player, 24 Agent, 25 AirshipHull, 26 EditorVisibleOnly, 27 PlayerVisibility, 28 PlayerDamageDetection, 29 IgnoreActors, 30 OnlyAirshipCollides, 31 IgnoreAirship`
→ критично для коллизий/рейкастов; матрица столкновений PhysicsManager восстанавливается по индексам. SortingLayers: только `Default(0)`.

## 5. TimeManager, PhysicsManager, Physics2D

**Time:** `Fixed_Timestep = 0.0166667` (60 Гц), MaximumAllowedTimestep — стандарт. На A51 можно поднять до 0.02 (50 Гц) только если потребует S-задача.

**Physics 3D:** gravity `(0, -9.81, 0)`, `DefaultSolverIterations = 6`, `VelocityIterations = 1`, world bounds ±250 м, subdivisions 8, cloth gravity -9.81. Полная матрица layer-collision есть в дампе (`m_LayerCollisionMatrix`, 32 значения) — переносим 1:1.

**Physics 2D:** gravity `(0, -9.81)`, velocityIterations 8, positionIterations 3, default contact offset 0.01, sleep tolerance 0.01/2.0, timeToSleep 0.5. Матрица — все 1 (2D физика почти не используется в 3D-игре).

**NavMesh:** агент `Humanoid`: radius 0.5, height 2.0, slope 45°, stepHeight/climb 0.75, cellSize 0.1667, tileSize 256. Areas: `Walkable(1), Not Walkable(1), Jump(2), Door(1)` — Jump с удвоенной стоимостью (прыжки через пропасти).

## 6. InputManager

Оси (legacy Input Manager):
- **Keyboard:** `Horizontal`(a/d, стрелки, dead 0.001, gravity 3), `Vertical`(w/s), `Fire1`(mouse 0 / left ctrl), `Fire2`(mouse 1 / left alt), `Fire3`(mouse 2 / left shift), `Jump`(space)
- **Mouse:** `Mouse X/Y/ScrollWheel` (axis 0/1/2, type=1, sensitivity 0.1)
- **Gamepad:** `Horizontal/Vertical`(axis 0/1, dead 0.19, type=2), `Fire1/2/3`(joystick button 0/1/2), `Jump`, `Mouse X/Y`
- `m_UsePhysicalKeys = True`

**Для Android:** это legacy-ин Axis-набор под мышь/клавиатуру. Мобильное управление будет добавляться new Input System / touch-слоем (см. S16); legacy-оси сохраняем для совместимости с уже портированным кодом (`Input.GetAxis`). `ClusterInputManager.m_Inputs = []` — пусто, не нужен.

## 7. AudioManager

`m_Volume = 1.0`, `m_DSPBufferSize = 1024`, `m_RealVoiceCount = 32`, `m_VirtualVoiceCount = 512`, `m_VirtualizeEffects = True`, Doppler 1.0, Rolloff scale 1.0. → для A51 снизить VirtualVoiceCount до ~256 и RealVoiceCount до 32 (экономия CPU/audio-heap).

## 8. BuildSettings — порядок сцен (для S51 EditorBuildSettings)

`hasAdvancedVersion=True`, `hasPROVersion=True` (URP-пакет), `hasShadows/hasLocalLightShadows/hasSoftShadows=True`, `enableDynamicBatching=False`, `hasClusterRendering=True`.

**26 сцен в точном порядке загрузки:**
1. `DelusionPreBoot.unity`
2. `DelusionBoot.unity`
3. `DelusionAudio.unity`
4. `DelusionMain.unity`
5. `DelusionMenu.unity`
6. `DelusionCredits.unity`
7. `DelusionCombatTest.unity`
8. `REGION_Starting.unity`
9. `REGION_Hallowshire.unity`
10. `REGION_MinesHallow.unity`
11. `REGION_Clockwork.unity`
12. `REGION_DungeonEmberian.unity`
13. `REGION_Endless.unity`
14. `REGION_MushroomIsle.unity`
15. `REGION_WikkanIsle.unity`
16. `REGION_MinesEndless.unity`
17. `REGION_DungeonEndless.unity`
18. `REGION_PlayerHouse.unity`
19. `REGION_ObservatoryIsle.unity`
20. `REGION_Underlands.unity`
21. `REGION_DesertIsland.unity`
22. `REGION_GodWarIsland.unity`
23. `REGION_CreatureIsland.unity`
24. `REGION_TinyIslands.unity`
25. `REGION_Cradle.unity`
26. `REGION_DemoIsle.unity`

> `DelusionBoot` — первая стартовая сцена (preload UI/аудио); `DelusionMain` — основной игровой цикл. Порядок важен для корректной загрузки (S51).

## 9. VFXManager / StreamingManager

VFX: `m_FixedTimeStep = 0.0167`, `m_MaxDeltaTime = 0.05`, `m_BatchEmptyLifetime = 300`, `m_MaxScrubTime = 30`. StreamingManager пуст. → для мобильных VFX-параметры ок; при нехватке FPS сократить batch lifetime.

## 10. Рекомендации для Android-порта (Samsung A51)

| Область | Действие |
|---|---|
| Quality | старт Low, целевой Medium; High убрать из меню |
| Rendering | URP, `enableDynamicBatching=False` оставить (тестить динамический batching отдельно), shadow off на Low |
| Graphics API | Android: Vulkan приоритетно, fallback GLES3 |
| Input | legacy-оси оставить; touch-слой + опц. gamepad |
| Audio | VirtualVoiceCount ↓ до 256 |
| NavMesh | оставить Humanoid-агент как есть |
| Physics | матрицы layer-collision перенести 1:1 (важно для рейкастов RayTrig*) |
| Orientation | Landscape Left+Right, Autorotate off на Portrait |
| Sustained Perf | `AndroidEnableSustainedPerformanceMode = True` |

## Итог

ProjectSettings полностью восстановлены: Quality (3), Graphics (URP+tiers), Physics/Physics2D/NavMesh, Time, Input (legacy оси), Tags/Layers, Audio, BuildSettings (26 сцен). Все данные зафиксированы для S51 (сцены) и мобильных задач. Следующая задача — по STATE.md.
