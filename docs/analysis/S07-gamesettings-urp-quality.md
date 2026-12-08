# S07 — GameSettings + URP/quality → параметры под A51

## GameSettings (TypeDefIndex 3590)

### Поля конфигурации

| Поле | Тип | Offset | Назначение |
|---|---|---|---|
| `currentSettingLanguage` | int | 0x10 | Индекс языка (-1 = AUTO) |
| `currentLanguage` | DelusionLanguage | 0x14 | Текущий язык |
| `currentResWidth` | int | 0x18 | Ширина разрешения |
| `currentResHeight` | int | 0x1C | Высота разрешения |
| `isFullscreen` | bool | 0x20 | Полноэкранный режим |
| `brightness` | float | 0x24 | Яркость |
| `targetFrameRate` | int | 0x28 | Целевой FPS |
| `vSynch` | bool | 0x2C | Вертикальная синхронизация |
| `lookSensitivity` | float | 0x30 | Чувствительность обзора |
| `invertY` | bool | 0x34 | Инверсия Y |
| `defaultFieldOfView` | float | 0x38 | FOV по умолчанию |
| `currentCameraMotion` | float | 0x3C | Движение камеры |
| `musicVolume` | float | 0x40 | Громкость музыки |
| `effectsVolume` | float | 0x44 | Громкость эффектов |
| `voiceoverVolume` | float | 0x48 | Громкость озвучки |
| `wobblyGraphics` | bool | 0x4C | "Wobbly" графика (ретро-стиль?) |
| `wobblyTextures` | bool | 0x4D | "Wobbly" текстуры |
| `retroResolution` | bool | 0x4E | Ретро-разрешение |

### Методы

- `.ctor()` — конструктор

**Примечание:** Методов управления настройками не видно (возможно, в другом классе или реализованы через события).

---

## QualitySettings (Unity встроенный)

### Свойства

- `shadowmaskMode` (get) — режим теней
- `enableLODCrossFade` (set) — кросс-фейд LOD
- `vSyncCount` (set) — количество VSync
- `antiAliasing` (get/set) — сглаживание
- `billboardsFaceCameraPosition` (get) — билборды к камере
- `activeColorSpace` (get) — цветовое пространство (Linear/Gamma)

### Методы

- `OnActiveQualityLevelChanged(int, int)` — internal, при смене уровня качества
- Геттеры/сеттеры для свойств

---

## URP Pipeline Asset (UniversalRenderPipelineAsset)

### Ключевые настройки для A51

| Параметр | Поле | Рекомендация для A51 |
|---|---|---|
| **HDR** | `m_SupportsHDR` | **false** (экономия) |
| **MSAA** | `m_MSAA` | **0** (Off) |
| **Render Scale** | `m_RenderScale` | **0.6–0.75** |
| **Depth Texture** | `m_RequireDepthTexture` | только если нужно |
| **Opaque Texture** | `m_RequireOpaqueTexture` | только если нужно |
| **Main Light Shadows** | `m_MainLightShadowsSupported` | **false** или low res |
| **Shadow Resolution** | `m_MainLightShadowmapResolution` | **256** или **512** |
| **Additional Lights** | `m_AdditionalLightsRenderingMode` | **Punctual** (не PerPixel) |
| **Additional Light Shadows** | `m_AdditionalLightShadowsSupported` | **false** |
| **Shadow Distance** | `m_ShadowDistance` | **30–50** |
| **Shadow Cascades** | `m_ShadowCascadeCount` | **1** |
| **Soft Shadows** | `m_SoftShadowsSupported` | **false** |
| **LOD Cross Fade** | `m_EnableLODCrossFade` | true (плавность) |
| **SRP Batcher** | `m_UseSRPBatcher` | **true** (обязательно) |
| **Reflection Probes** | `m_ReflectionProbeBlending` | **false** |
| **Terrain Holes** | `m_SupportsTerrainHoles` | по необходимости |

### Renderer Data

- `m_RendererDataList` — массив ScriptableRendererData
- `m_DefaultRendererIndex` — индекс по умолчанию
- `m_RendererType` — тип рендерера

### Текстурные ссылки

- `blueNoise64LTex` — шум для dithering
- `bayerMatrixTex` — матрица Bayer для ordered dithering

---

## Рекомендации для Android (Samsung A51)

### Целевые параметры

1. **Render Scale:** 0.6–0.75 (динамически, при троттлинге — ниже)
2. **HDR:** off
3. **MSAA:** 0
4. **Shadow Quality:** отключены или minimal (256x256, 1 cascade)
5. **Lighting:** Forward или Deferred (проверить), Additional Lights = Punctual, без теней
6. **LOD:** Cross Fade on, High LOD bias для дальних объектов
7. **Texture Quality:** Medium (сжатие ASTC 6x6)
8. **Post-processing:** Bloom off, Motion Blur off, DOF off, SSAO off
9. **VSync:** on (стабильные 30 fps)
10. **Target Frame Rate:** 30

### Quality Levels

Создать два уровня качества:
- **Low:** render scale 0.6, shadows off, effects minimal
- **Med:** render scale 0.75, shadows low, effects partial

### Dithering

Использовать `bayerMatrixTex` для стилизации под ретро (если `wobblyGraphics = true`).

---

## Следующие шаги

1. Изучить `DelusionLanguage` для локализации
2. Проверить, где хранятся пресеты URP (скорее всего в `Assets/Settings/`)
3. Создать URP asset для Android с параметрами выше
4. Протестировать на устройстве с render scale 0.6