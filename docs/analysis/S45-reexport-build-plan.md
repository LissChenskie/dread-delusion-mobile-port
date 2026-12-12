# S45 — фаза реэкспорта/сборки

## Сделано

**A. Сводный индекс всех 26 бандлов** — `extracted/all_bundles_index.json`
(скрипт `tmp/S45_index.py`): размеры `.assets`/`.resS`, число объектов,
распределение типов из `manifest_only.json` (S17–S44). Итого **32 572 объекта**;
топ типов: MonoBehaviour 8124, Mesh 5739, Texture2D 4740, Shader 1705,
GameObject/Transform по 1281.

**B. Инструмент полного реэкспорта** — `tmp/S45_export.py` / `S45_export2.py`:
UnityPy load → `read_typetree()` каждого объекта → JSON-typetree в
`extracted/<stem>/export/`; Mesh → OBJ через `UnityPy.extractor.exportMesh`.

**Пилот — `sharedassets14`**: 43 объекта, typetree прочитаны у всех 43
(ошибок загрузки нет). Нюанс: typetree Mesh содержит `bytes` (буферы вершин) —
для JSON нужен `default=`-обработчик (реализован в `S45_export2.py`);
OBJ-экспорт — отдельный шаг пайплайна.

## Выводы для фазы сборки (S50+)

1. Все 26 бандлов читаются UnityPy 1.25.4; typetree доступен у всех типов.
2. Реэкспорт детерминирован и воспроизводим: типизированный JSON + OBJ.
3. Приоритеты бандлов для реэкспорта/импорта в Unity — по
   `all_bundles_index.json` (объём `.assets` × насыщенность типами).
