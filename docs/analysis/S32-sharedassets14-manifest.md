# S32 — `sharedassets14` MANIFEST_ONLY

> Задача S32: манифест типов `sharedassets14` (285 KB → MANIFEST_ONLY) без дампа тел.

## Файл

- `sharedassets14.assets` — **285 476 B**, **22 объекта** (MANIFEST_ONLY, тела не сериализовались).
- Типы: **Mesh 21, PreloadData 1**. `heavy_objects=21` (все меши — бинарные, в git не класть).
- `sharedassets14.resource` — **нет** (FMOD FSB не в этом бандле).
- `sharedassets14.assets.resS` — **41 312 B**.

## Типы

| Тип | Кол-во |
|---|---|
| Mesh | 21 |
| PreloadData | 1 |
| **Итого** | **22** |

## Наблюдения

1. **Чистый геометрический бандл** — только меши, ни одного MonoBehaviour/Material/Texture2D/AudioClip. Ожидал «малый бандл со сценами», но это только статическая геометрия руин.
2. Имена мешей — две группы:
   - **Именованные пропсы**: `Pillar_Large`, `Pillar_Med`, `Pillar_Med_Ruin`, `Pillar_Small`, `ruin_wallEnd`, `ruin_wallComplete`, `ruin_wallCrumble`, `ruin_wallWindow`, `ruin_Ramp`, `ruin_RampWall`, `ruin_Shrine`, `Pillar_Large_ruined` — руины (стены, рампы, колонны, святилище).
   - **Имя = материал + GUID**: 8 мешей `PSX_mega*`/`PSX_rock*`/`PSX_union*` (например `PSX_unionRuinBrick_08d15a90-…`) — геометрия, сгенерированная из PSX-материалов (см. S16, PSX-шейдеры).
3. 0 DialogueNode, 0 AnimationClip — ни диалогов, ни скелетной анимации.
4. `.resS` всего 41 KB — меши лёгкие (низкополигональные PSX-стили, как и ожидалось).

## Вывод для порта

- Бандл — **статическая геометрия руин** (PSX-стиль): колонны, стены, рампы, святилище + меша под PSX-материалы. Для мобильных — пересобрать в общий меши-атлас/инстансинг; ничего уникального (диалогов/анимаций) не содержит.
- MANIFEST_ONLY достаточен: полная сериализация 21 бинарного меша через UnityPy без Unity нерепрезентативна.

## Артефакты

- `tmp\S32-sharedassets14-summary.txt` — полная сводка (типы, имена, счётчики).
- `extracted\sharedassets14\manifest_only.json` — 22 записи (в git не коммитится).
- Скрипт: `tmp\S32_summarize_sa14.py` (UnityPy 1.25.4, venv `tools\venv-unitypy`).
