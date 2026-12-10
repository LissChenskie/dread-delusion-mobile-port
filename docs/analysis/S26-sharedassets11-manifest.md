# S26 — `sharedassets11` MANIFEST_ONLY

> Файл: `Dread Delusion_Data\sharedassets11.assets` — **423 988 B** (424 KB).
> Режим: MANIFEST_ONLY (манифест `extracted\sharedassets11\manifest_only.json`, не в git).
> Сверка: **34/34 объектов** (match=True). Скрипт: `tmp\S26_summarize_sa11.py`, сводка: `tmp\S26-sharedassets11-summary.txt`.

## Типы

| Тип | Кол-во |
|---|---|
| Mesh | 23 |
| AnimationClip | 6 |
| AnimatorController | 2 |
| Material | 1 |
| Texture2D | 1 |
| PreloadData | 1 |

Итого 34. MonoBehaviour/GameObject/DialogueNode/AudioClip — **нет**. `.resource` — **нет** (FMOD-банков не несёт). `.resS` — 699 072 B.

##Contents

### 1. PSX-меш-атласы окружения (23 Mesh)

Имена вида `PSX_<атлас>_<uuid>` — меши под PSX-атласы текстур (имплей/LOD в S74):

- Атласы окружения: `PSX_atlasUnionFrames1` ×2, `PSX_megaEndless_alphaBlend` ×2, `PSX_megaMedieval` ×2, `PSX_megaPaintings` ×2, `PSX_megaShrooms`, `PSX_megaUnion` ×2, `PSX_objectAssets`, `PSX_unionUrns`, `PSX_unionWood` ×2, `PSX_rustWall_Ribbed`
- Интерьеры/мебель: `PSX_modestChair1`, `PSX_ruggedBed`, `PSX_ruggedStool`, `PSX_ruggedTable`, `PSX_ruggedTableCloth`, `PSX_Excrement`
- Персонажный: `char_endlessAtlas` — атлас-меш персонажей региона **Endless**

Тематика: **Endless + интерьеры** (мебель, urns, paintings). `megaEndless_alphaBlend` — альфа-смешанные меши (вода/туман/растительность).

### 2. Анимации NPC (6 AnimationClip + 2 AnimatorController)

- `EmbKnight_Kneel_*` ×5 + `EmbKnight_CatchBreath` — рыцарь, **коленопреклонение** (Kneel / Kneel_LookBack / Kneel_StandingLoop / Kneel_LookBack_loop / Kneel_StandUp / CatchBreath). По имени — Ember/Emberian-рыцарь (сверить с `DungeonEmberian`, S31+).
- `a_Orlaith_02_Battle`, `a_Orlaith_03_Vats` — контроллеры **Orlaith** (квестовый персонаж.main-квеста): боевой вариант и вариант «Vats» (чаны/резервуары — сверить по сцене).
- В этом бандле **нет** скелета (GameObject/Transform/SkinnedMeshRenderer/Avatar отсутствуют) → риг и меши персонажей в других бандлах (sa6/sa7/sa8/sa10); здесь только клипы + контроллеры.

### 3. Квест-материал (1 Material + 1 Texture2D)

- `char_questChars_ALT` (Material) + `atlas_QuestChars_ALT` (Texture2D) — **альтернативный** (ALT) атлас текстур квестовых персонажей. `.resS` 699 KB — скорее всего именно эта текстура + данные мешей.

## Вывод для порта

- Бандл мелкий и лёгкий: 23 Mesh (статичные PSX-меши → имплей/LOD S74), 1 текстура (ATLAS квест-персонажей → ASTC), 6 клипов + 2 контроллера (собрать с ригами из sa6/7/8/10).
- Полный экспорт не делался: 68% — Mesh (бинарные `.asset`, переносимо только через Unity). Манифест достаточен.
- `a_Orlaith_*` — единственные AnimatorController; при экспорте анимаций Orlaith искать соответствующий Avatar в других бандлах.
- Диалогов нет (DialogueNode 0) — бандл чисто «меши + анимации + материалы».
