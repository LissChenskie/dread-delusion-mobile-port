# S28 — sharedassets17 manifest (454 KB + 3.9 MB .resS)

> Режим: **MANIFEST_ONLY** — тела не сериализуем; имена читаются всегда.
> Цель: подтвердить, что бандл без MonoBehaviours/диалогов, и оценить объём геометрии/аудио для A51.

## Что внутри

- **92 объекта** в `.assets` (453 796 B):
  - `Mesh` × **82** — все `T_Delusion_Face_*` (82 уникальных лица NPC)
  - `Texture2D` × 2 (`T_Delusion_Light_2`, `T_Delusion_Mask`)
  - `RectTransform` × 6, `Sprite` × 1, `Material` × 1
  - **0 MonoBehaviours / 0 DialogueNodes** — чистый графический пак
- `.assets.resS` = **3 947 832 B** — вершинная/индексная геометрия всех 82 лиц
  (в среднем ~40 KB на mesh). Основной вес бандла.
- `.resource` = 487 232 B:
  - **15 FMOD-банков** (`FSB5`, offset 0) — аудио локации
  - **1 встроенный PNG** (offset 244300, `89 50 4E 47 … IHDR`) — текстура
  - **1 RIFF/WAVE** (offset 394304) — сырой звук-сэмпл

## Имена

82 mesh-имени `T_Delusion_Face_01` … `T_Delusion_Face_82` (+ суффиксы `_Mesh`, `_LOD0`).
Это система лиц NPC: каждая уникальная модель лица — отдельный mesh.

## Для порта

1. **Геометрия**: 82 mesh × ~40 KB ≈ 3.3 MB. На Mali-G72 терпимо; проверить LOD-цепочки
   (`_LOD1/_LOD2`). Если лица только в крупных планах — оставить; при массовых сценах
   включить occlusion culling.
2. **Текстуры**: 2 Texture2D + 1 PNG в `.resource`. Проверить формат в каталоге — если
   не ASTC, перекомпилировать под Mali-G72 (ASTC 6x6 / 8x8).
3. **Аудио**: 15 FSB5-банков — FMOD Banks под Android уже готовы (FMOD Unity integration
   компилирует под ARM). Проверить, что в `FMOD studio banks` включена загрузка с
   `persistentDataPath`/StreamingAssets.
4. **Вывод**: бандл не содержит игровой логики — можно экспортировать как есть,
   без риска для диалогов. MANIFEST_ONLY достаточно.
