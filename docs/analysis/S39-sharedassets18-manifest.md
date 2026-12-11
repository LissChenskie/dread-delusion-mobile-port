# S39 — sharedassets18.assets: MANIFEST_ONLY

## Файлы

- `sharedassets18.assets` — 1 966 240 B, **104 объекта** (manifest_only.json, match=True)
- `sharedassets18.assets.resS` — 505 248 B (сырые данные мешей)
- `sharedassets18.resource` — **нет** (FMOD-банков не несёт)

## Типы

| Тип | Кол-во |
|---|---|
| Mesh | 99 |
| AnimationClip | 2 |
| AnimatorOverrideController | 2 |
| PreloadData | 1 |

**0 MonoBehaviour, 0 DialogueNode, 0 AudioClip, 0 Texture2D** — чисто геометрический/anim-бандл, без диалогов и звука.

## Contents

99 мешей, тематически — **обсерватория/академия + башни/поселение**:

- **Обсерватория**: `armillary_*` ×4, `scope_*` ×3, `observatory_Scope` (клип анимации)
- **Академия**: `academyGod_anim` (клип) + `ov_academyGod`, `ov_observatoryScope` (AnimatorOverrideController ×2)
- **Башни/поселение**: `Tower_WallsOuter` и т.п. ×9, `TowerHouse_*` ×6
- **Дома/поселение**: `tr_*` ×14 (tr_greenhousePlintth_Dirt, tr_woodHouse_Side, tr_endHouse_Brick — «town-house» пропсы)
- **PSX-материалы**: `PSX_*` ×28 (меши с PSX-именами, bake-вывод, как в S32)
- **Разное**: `cage_*` ×5, `Shrine_*` ×4, `shroom_*` ×3, `wires_*` ×2, `cryst_*` ×2, `RightArm/LeftArm` ×2, `sails_*` ×2, `gear_*` ×2

## Анимация

2 клипа + 2 оверрайда-контроллера:
- `observatory_Scope` / `ov_observatoryScope` — вращение/наводка телескопа обсерватории (интерактив)
- `academyGod_anim` / `ov_academyGod` — анимация «бога академии» (статуя/идол)

## Выводы для порта

- Бандл статично-геометрический: 99 Mesh → LOD/имплей при пересборке уровней (S74), как S32/S38.
- `.resource` нет → дедупликацию FMOD-банков не касается.
- `.resS` всего 505 KB → бандл лёгкий; полный экспорт нецелесообразен (99/104 = Mesh, UnityPy отдаёт только бинарно).
- 2 интерактивных анимации (обсерватория/академия) — перенести при пересборке сцен observatory/academy (S41+).
- PreloadData на Android не переносится (S29).

## Артефакты

- `tmp/S39_summarize_sa18.py`, `tmp/S39_names.py` — скрипты
- `tmp/S39-sharedassets18-summary.txt` — сводка
- `extracted/sharedassets18/manifest_only.json` — 104 записи (в git не коммитится)
