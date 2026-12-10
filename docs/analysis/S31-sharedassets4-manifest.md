# S31 — `sharedassets4` MANIFEST_ONLY

> Дата: 2026-12-10. Файл: `Dread Delusion_Data\sharedassets4.assets` (284 160 B).
> Задача серии S31..S45 (бандлы `sharedassetsN`). Решение: **MANIFEST_ONLY** — heavy_objects=178, полный экспорт нецелесообразен.

## Состав (197/197 объектов, manifest_only.json сверен: match=True)

| Тип | Кол-во |
|---|---|
| Mesh | 175 |
| Material | 7 |
| MonoBehaviour | 5 |
| AnimationClip | 4 |
| AudioClip | 2 |
| PreloadData | 1 |
| Texture2D | 1 |
| Shader | 1 |
| AnimatorController | 1 |

- **DialogueNodes: 0.** Бандл не диалоговый.
- MonoBehaviour-имена: `MenuTimeline` ×1 + `Animation Track` ×3 + `Markers` ×1 — Timeline-треки меню/интерфейса.

## Mesh (175) — город (town, PSX-стиль)

Много мешей городской зоны: крыши (`high_Roof`, `thiefHouse_Roof`, `hangar_*`, `Ornate*`), лестницы/ступени (`staircase_base`, `shop_Stair*`, `high_Stair_*`), мосты (`bridge_temple`, `Bridge_Merged`, `Pier_Second_1`), причал/порт (`Harbour_Land`, `sign_Ship`, `shop_grnd_Sign`), убежище воров (`Thieves_Den_balconyWall`), водяная мельница (`waterMill_Railing`), Sewer (`sewer`), `secretWalkway`, `waterScroll_singleDrip`.

Материалы подтверждают PSX-обработку города: `PSX_townInterior`, `PSX_townOrnate*`, `PSX_megaEndless_alphaBlend`, `PSX_waterScrolling_Autoscroll`, `vertex_manip_test` + Texture2D `waterScrolling` + Shader (1).

## Аудио/анимация

- AudioClip: `ambientOutsidea`, `Paeguth Idol Loop 1a MONO` — внешние амбиент-звуки.
- AnimationClip ×4: `Recorded` ×3 + `townSigns_idle` → AnimatorController `a_townSigns` (анимация табличек города).

## Ресурсы

- `.resource` = 2 343 264 B, магия `FSB5` — FMOD-банк (звуки города/амбиент), на Android подключается через FMOD.
- `.resS` = 1 017 696 B — сырые данные мешей (вершины/UV); при экспорте UnityPy меши отдаются бинарно (S17/S24).

## Вывод для порта

- Бандл 284 KB с 175 мешами — полный экспорт нерентабелен, зафиксирован манифест (`extracted\sharedassets4\manifest_only.json`).
- Мебель/архитектура города → имплементация/LOD при сборке уровней города (S41+); стилизация PSX проверить на устройстве.
- FMOD-банк `.resource` — не конвертировать в Unity-аудио; монтировать при загрузке сцены города.
