# S37 — `sharedassets15` MANIFEST_ONLY

> Бандл: `Dread Delusion_Data\sharedassets15.assets` (5 322 620 B).
> Режим: MANIFEST_ONLY (как S18–S36) — полный экспорт не делался: 96% это Mesh (бинарные данные, переносимы только через Unity → LOD/имплей в S74).

## Состав (144 объекта, manifest_only.json сверен, match=True)

| Тип | Кол-во |
|---|---|
| Mesh | 138 (96%) |
| Material | 3 |
| Texture2D | 1 |
| Shader | 1 (без имени) |
| PreloadData | 1 |

**0 MonoBehaviour, 0 DialogueNodes, 0 AudioClip** — чисто окружение/статика, диалогов и скелетной анимации нет.

## Contents: локация «Crystal Statue»

- 138/138 мешей именованы. Префиксы: `PSX_*` ×98 (окружение PSX-стиля), `CrystalStatue_*` ×30, `Crystal_*` ×6, `CrystalCluster_*` ×2, `HangingRoots_*` ×2.
- Ядро: **разбитая кристальная статуя** — `Crystal_Statue`, `Crystal_single_Lrg/Sml`, `Crystal_multi`, `CrystalCluster_A`, обломки `CrystalStatue_Rubble1..29` + `Rubble_Base`; `HangingRoots_mini1` — свисающие корни.
- Материалы: `PSX_crystalStatueBody`, `PSX_crystalStatueWings` (PSX-стек, S16) + `Trail_spirit` (эффект следа духа — единственный нетиповой материал).
- Единственная текстура: `CrystalStatueWings`. `.resS` всего 32 768 B — бандл очень «лёгкий» по сырым данным.

## Sidecars

- `.assets`: 5 322 620 B.
- `.assets.resS`: 32 768 B.
- `.resource`: **отсутствует** — FMOD-банков нет, звук из этого места не идёт.

## Выводы для порта

1. Бандл — статичная локация с кристальной статуей (обломки + кристаллы + корни). Всё это → имплементация/LOD при сборке соответствующей сцены (S41+, точное место — проверить по ссылкам сцен).
2. `Trail_spirit` — материал след-эффекта; проверить при переносе шейдерного стека PSX (S46), скорее всего частица/трейл.
3. `.resource` нет → при сжатии аудио (S12) этот бандл не участвует; дедупликация FMOD-банков его не касается.
4. Манифест: `extracted\sharedassets15\manifest_only.json` (в git не коммитится, по правилам FACTS п.10).

Артефакты сессии: `tmp\S37_summarize_sa15.py`, `tmp\S37-sharedassets15-summary.txt`.
