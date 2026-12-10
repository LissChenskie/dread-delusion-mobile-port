# S24 — `sharedassets9`: MANIFEST_ONLY (149 объектов)

**Файл:** `sharedassets9.assets` — 3 188 984 B (3.2 MB).
**Режим:** MANIFEST_ONLY (как S18–S23). Полный экспорт **не** делался: 140/149 объектов (94%) — `Mesh`, а UnityPy отдаёт меши только бинарным `.asset`, не переносимым в порт без Unity; манифест (path_id + type + name) покрывает задачу анализа.

## Состав (149 объектов, manifest_only.json сверен: match=True)

| Тип | Кол-во |
|---|---|
| Mesh | 140 |
| Material | 4 |
| Texture2D | 2 |
| PreloadData | 1 |
| AnimatorController | 1 |
| MonoBehaviour | 1 |

## Тема бандла: кокон мотыльков / шахта

- Mesh: `Cocoon_Fluff_Small`, `Cocoon_Single_incomplete_B`, `mine_orestone_4A/4B`, `Mine_Scaffolding_Wall_Wide`, `FarmShed_ToolRack_picksB` — ферма/шахта и cocoon-сцена.
- Material: `PSX_unionWood_x2`, `PSX_mothCocoon_inner/outer/webs` — PSX-стиль материалы (ретро-шейдинг, портятся 1:1).
- Texture2D: `MothSilk_Web_Tieable`, `MothSilk_Tileable` — 2 текстуры → ASTC 6x6 в S72.
- AnimatorController: `a_delusionLever_LoreTriggerConfig` — интерактивный рычаг-лор.
- MonoBehaviour: 1, без имени (служебный).

## Ресурсы

- `.resource` — **нет** (нет FMOD-банков; звук этого бандла не здесь).
- `.resS` — всего 75 872 B (малый объём текстур).

## Выводы для порта

- Статичное окружение (140 Mesh): LOD/имплей в S74.
- PSX-материалы и MothSilk-текстуры — дешёвый бандл, приоритет low.
- Дальше: `sharedassets10` (30 MB) → MANIFEST_ONLY.
