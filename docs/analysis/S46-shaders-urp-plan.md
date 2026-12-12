# S46 — Шейдеры/URP: план мобильных вариантов

Дата: 2026-12-12. Основание: ROADMAP S46; инвентаризация UnityPy
(`tmp\S46-shader-inventory.txt`); факты S15/S16.
Цель: Samsung Galaxy A51 (SM-A515F), Mali-G72 MP3, GLES 3.2 / Vulkan 1.1,
30 fps, render scale 0.6–0.75, ARM64, managed stripping High.

## 1. Инвентарь шейдеров (факт)

### globalgamemanagers.assets — 36 шейдеров (PathID 50–85)
- Имена в UnityPy не извлекаются (Shader typetree без m_Name, имена в
  name-list файла), но по S15/S16 это стандартный набор URP + built-in
  (включая Sprites-Default). Отдельного unity_builtin_extra нет — built-in
  вшиты в ggm.
- В S15: URP-конфиг, 37 «always included» шейдеров (с TMP из resources).

### resources.assets — 4 шейдера (PathID 30–33) + 12 материалов TMP
- TMP-набор: TextMeshPro/Mobile/Distance Field, TextMeshPro/Sprite и пр.
- Материалы: Symbola Atlas, Alagard_TMP, LiberationSans SDF (×3),
  Font Material (×5 → PathID 10101 в др. файле), TextMeshPro/Sprite.

### Бандлы с шейдерами (manifest_only)
- sa4 (PathID 185), sa7 (PathID 957), sa15 (PathID 144) — по 1 шейдеру;
  кастомные/постпроцесс-шейдеры игры. sa0 — шейдер-содержащий по S16.
- Вывод: кастомных шейдеров мало (≤4), основной объём — URP/TMP/built-in.

## 2. Рендер-пайплайн (из S15)

- URP активен: `m_CustomRenderPipeline` FileID=1 / PathID=2364.
- Quality Low/Medium/High; Low: тени off, lodBias 0.4.
- Tier1–3: useHDR=True, cascaded shadows, LPPV. На A51: HDR off, MSAA off.

## 3. План вырезания (по задаче S46)

| Эффект | Решение для A51 | Обоснование |
|---|---|---|
| Bloom | **Вырезать** (или 1 low-pass, 0.5 res) | Mali-G72 MP3: full-screen pass дорог; 30 fps важнее |
| DoF | **Вырезать** | Два full-screen прохода + depth-texture bind на тайловом GPU |
| MotionBlur | **Вырезать** | Копия кадра + доп. проход; на 30 fps заметен артефактами |
| SSAO | **Вырезать** | Depth+normal проходы, Mali-G72 слаба в bandwidth |
| TAA | Вырезать | Дорого и мыльно при 0.6–0.75 scale |
| Тени | Только Low: off (как в Quality Low) | Cascaded shadows → 0 |
|HDR/MSAA | Off | Решение S15 |

Остаётся: Forward Base, Sprite/TMP/UI, минимальный кастомный шейдер игры
(sa4/sa7/sa15) — проверить на совместимость с GLES 3.2.

## 4. Мобильные варианты URP

- Renderer: URP Forward (не Deferred — Mali-G72 tile-based, deferred вреден).
-HDR off → LDR backbuffer; отключить Light Layers/Light Probe Volume если
  дорого (LPPV оставить, если память позволяет — он дешёвый).
- Render scale 0.6–0.75 динамически; фиксированный backbuffer = целевое
  разрешение × scale.
- Stripping: Quality Low-пресет; Always Included Shaders = базовый URP-набор
  + TMP + UI + Sprite; кастомные шейдеры игры — только если реально
  используются сценами (проверить билдом).
- Shader warmup: нет (30 fps цель,预热 не критичен; можно опустить).
- Variants: собирать только для GLES3.2/Vulkan1.1, отключить другие
  платформы в Build Settings → Reduce compile errors.

## 5. Риски / открытые вопросы

- Имена 36 шейдеров не извлечены — при необходимости достать через
  AssetStudio/UE-style tools или из билда (не блокирует план).
- Кастомные шейдеры sa4/sa7/sa15: проверить, не требуют ли они
  render-texture format (BC/ETC2 vs ASTC) — на GLES 3.2 ASTC OK.
- Если в сцене реально используется Bloom/DoF как gameplay-эффект (не
  только пост-обработка) — вырезать только пост-стек, материалы не трогать.

## 6. Итог

Для A51: URP Forward, HDR/MSAA off, тени off (Low), Bloom/DoF/MotionBlur/
SSAO/TAA вырезаны, render scale 0.6–0.75, stripping High, TMP+UI+базовый
URP-набор шейдеров. Ожидаемый выигрыш: −2..−4 full-screen прохода на кадр,
экономия bandwidth на тайловом GPU.
