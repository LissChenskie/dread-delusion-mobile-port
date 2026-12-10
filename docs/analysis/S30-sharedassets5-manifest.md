# S30 — `sharedassets5` MANIFEST_ONLY

> Дата: 2026-12-10. Файл: `Dread Delusion_Data\sharedassets5.assets` (82 024 B).
> Примечание: S17 уже делал пилотный полный экспорт этого бандла (`extracted\sharedassets5\`, 39 объектов); S30 фиксирует манифест-сводку в серии S18..S30.

## Состав (39/39 объектов, manifest_only.json сверен: match=True)

| Тип | Кол-во |
|---|---|
| Mesh | 29 |
| MonoBehaviour | 5 |
| AnimationClip | 4 |
| PreloadData | 1 |

- **DialogueNodes: 0.** Бандл не диалоговый.
- MonoBehaviour-имена: `CreditsTimeline` ×1 + `Animation Track` ×4 (Timeline-треки кредитов).

## Mesh (29) — дирижабль (каюты/корпус)

Пары Merchant/Navy для одного дирижабля: `Prow`, `Under`, `Sail(s)`/`Sails_Bot`/`sideSails`, `Mast_Top`/`Mast_Bot`, `Rudder`/`Ruder`, `CrewQuaters_Outer`/`CaptainQuaters_*`, `Cannon_Sides`/`Connector`/`Main`/`Small`/`Turret`, `Rigging`, `Engine`, `hold_inner`, `CrewQuaters_Inner`.

→ Модель игрового дирижабля (виден на Airship-карте); два варианта обшивки (Merchant/Navy).

## AnimationClip (4) — `Recorded` ×4

Записанные клипы для кинематической сцены (кредиты): `CreditsTimeline` + 4 `Animation Track`-объекта. Статичные данные, экспортируются UnityPy (`AnimationClip` → `.anim`-префаб через AnimationWindow, либо рехимпорт в Unity).

## Ресурсы

- `.resource` — **нет** (FMOD-банков не несёт).
- `.resS` = 322 608 B — сырые данные 29 Mesh (вершины/кости); при экспорте UnityPy меши отдаёт бинарно (см. S17/S24).

## Вывод для порта

- Бандл мал (82 KB) и уже полностью экспортирован в S17 — дополнительных действий не требует.
- Mesh дирижабля → LOD/имплей на S74 (статичный корпус); 4 клипа + CreditsTimeline проверить при пересборке кредитной сцены (S41+).
- PreloadData — служебная, на Android не нужна (как S29).
