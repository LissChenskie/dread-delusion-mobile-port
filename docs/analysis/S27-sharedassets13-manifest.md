# S27 — `sharedassets13` MANIFEST_ONLY (2 KB → минимум объектов)

## Файл

- `windows_content\Dread Delusion_Data\sharedassets13.assets` — **2 160 B** (самый мелкий бандл в инвентаре S19).
- `.resource` — **нет**; `.resS` — **0 B**.
- UnityPy 1.25.4 (venv `tools\venv-unitypy`): загрузка без ошибок, **2 объекта**, manifest сверен с файлом (`match=True`).

## Состав (2/2)

| Тип | Кол-во | Имена |
|---|---|---|
| `PreloadData` | 1 | (пустое) |
| `Material` | 1 | `PSX_smallSoul` |

- `heavy_objects=0` — Mesh/Texture2D/Sprite/AudioClip отсутствуют, полный экспорт смысла не имел (и не делался).
- Диалогов (`DialogueNode`) нет — это не региональный бандл.

## Детали материала `PSX_smallSoul`

- Ссылается на **Shader path_id=644** — сам шейдер в этом бандле НЕ лежит (всего 2 объекта), т.е. резолвится внешней ссылкой (globalgamemanagers / другой бандл).
- Шейдер читается как compiled blob (UnityPy не даёт имени): внутри strings — `UnityPerDraw`, `UnityPerPreview`, `Material0x`, `_S_Time`, `RotationY`, `POSITION/NORMAL/COLOR/TEXCOORD` — типичный URP-шейдер с анизотропным вращением; семейство PSX (имя материала), точное имя шейдера — в `globalgamemanagers`/S16.
- `tex_envs=0`, `colors=0` — материал без текстурных ссылок и константных цветов: чистый шейдерный материал для эффекта «малой души» (souls — дроп врагов; сверить с `Dd_Sx_*` аудио и NPC-лутами).
- `PreloadData.m_PreloadedAssets=None` — пустой preload-контейнер (служебный объект bundler'а).

## Решение

- **MANIFEST_ONLY** — как S18–S26. Бандл тривиален: 1 материал + 1 пустой PreloadData.
- Для порта: материал `PSX_smallSoul` пересоздаётся в Unity из шейдера PSX-стека (S16); текстур нет → ничего не сжимать.
- `.resource`/`.resS` отсутствуют → FMOD-банков и сырых данных нет; бандл можно удалить из сборки без риска (проверить ссылки в сценах на S51+).

## Артефакты

- `extracted\sharedassets13\manifest_only.json` — 2 записи (в git не коммитится).
- `tmp\S27-sharedassets13-summary.txt`, `tmp\S27-sa13-material-details.txt`.
- Скрипты: `tmp\S27_summarize_sa13.py`, `tmp\S27_sa13_material_detail.py`.

## Дальше

- Осталось мелких бандлов: sa23 (20 KB), sa25 (39 KB), sa5 (82 KB), sa4 (284 KB), sa14 (285 KB), sa17 (430 KB).
- Следующая сессия: **S28 — `sharedassets23`** (20 KB → MANIFEST_ONLY).
