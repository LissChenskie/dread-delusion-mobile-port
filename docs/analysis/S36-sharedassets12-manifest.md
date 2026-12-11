# S36 — `sharedassets12` MANIFEST_ONLY

> Одна сессия = одна задача. Манифест типов, без полного экспорта (87% — бинарные Mesh).
> Шаблон S18–S35; скрипт `tmp\S36_summarize_sa12.py` (tools/ gitignored).

## Файл

- `sharedassets12.assets` (11 318 584 B): **795 объектов**, `manifest_only.json` сверен с файлом (match=True).
- Типы: Mesh 692 (87%), MonoBehaviour 60, AnimationClip 15, Material 12, AnimatorController 8,
  Texture2D 4, PreloadData 1, AudioClip 1, Avatar 1, AnimatorOverrideController 1.
- Sidecars: `.assets.resS` = 5 522 144 B (сырые данные мешей), `.resource` = **11 936 B, магия FSB5** (8-й FMOD-банк, самый мелкий после resources).

## MonoBehaviour / диалоги

- Именовано **60/60 (100%)**, из них **55 = `DialogueNode:`** (92%).
- Префиксы: `AirshipG` ×21, `CaerVela04` ×12, `Caer4` ×10, `CaerVela05` ×7, без префикса ×5,
  `CaerVela` ×2, `Caer` ×1, `EndlessRoyalGuard` ×1, `AirshipGuild` ×1.
- Тема бандла — **дирижабли + регион Каэр-Вела (ноды 04/05)** + стража Эндлесс. Продолжение
  диалоговых цепочек sa7 (CaerVela02/03), sa8 (CaerVela03, AirshipG, SkiffHinter), sa10 (CaerVela06/07).

## Анимации / прочее

- 15 AnimationClip — интерактив и существо: `fleshFarm_*` (loop/death/tower), `lorePyramid_*`
  (open/idle), `slab_open/closed/opening`, `fangedDoor` (idle/open/opening), `idle_Entombed`,
  `idle_ghost`, `rakingGround_Endless` → скелетные NPC/двери/лор, сверить с sa8 (Wthing-бой).
- 1 AudioClip: `spellBuildup3s` — дедуплицировать с FMOD-банками (S12/S17).
- 1 Avatar + 1 AnimatorOverrideController + 8 AnimatorController + 12 Material (PSX-стек, S16).

## Выводы для порта

- 692 Mesh → LOD/имплементация при пересборке уровней (S74); полный экспорт нецелесообразен
  ( UnityPy отдаёт меши только бинарным `.asset`, как S23–S25, S31–S33).
- `.resource` (12 KB FSB5) — региональный звук, монтировать при загрузке сцены, не конвертировать;
  smallest bank → проверить дедупликацию первым.
- 55 диалоговых нод (XNode-графы, S10) → пересобираются тривиально; сверить цепочки CaerVela04/05
  с са8/са10 при реэкспорте нод (S41+).
- PreloadData на Android не переносится (S29).

## Артефакты

- `extracted\sharedassets12\manifest_only.json` — 795 записей (в git не коммитится).
- `tmp\S36-sharedassets12-summary.txt` — сводка типов/префиксов (47 строк).
- `tmp\S36_summarize_sa12.py` — скрипт.
