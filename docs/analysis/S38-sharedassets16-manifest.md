# S38 — `sharedassets16` MANIFEST_ONLY

> Бандл: `Dread Delusion_Data\sharedassets16.assets` (4 641 504 B).
> Режим: MANIFEST_ONLY (как S18–S37) — полный экспорт не делался: 93% это Mesh (бинарные данные, переносимы только через Unity → LOD/имплей в S74).

## Состав (184 объекта, manifest_only.json сверен, match=True)

| Тип | Кол-во |
|---|---|
| Mesh | 171 (93%) |
| AnimationClip | 6 |
| Material | 3 |
| AnimatorController | 2 |
| Texture2D | 1 |
| PreloadData | 1 |

**0 MonoBehaviour, 0 DialogueNode, 0 AudioClip** — чисто геометрический/anim-бандл: окружение + одна скелетная сцена (рука герцогини + подъёмный мост).

## Contents: крепость/замок Cadaver + горки

- **Замок/крепость:** башни и турели (`Turret_Main`, `Turret_MainFloor`, `Turret_Bridge`, `Island_Turret_Flr2`, `Wall_Turret_Single/Multi`), стены (`Walls_Multi`, `Wall_Gatebridge`), подъёмный мост (`Door_Gatebridge_1`, `Court_Bridge`), крыша башни (`Tower_CeilingColumns`), лестницы (`Tower_FloorStairs`, `Staircase_Right_Short`), `Dungeon_Inner`, `SideHouse_*` (в т.ч. `SecretPassage`/`SecretDoor`/`Platforms`/`Floor`), кран (`Crane_Base`, `Crane_Hook_Single`, `Crane_fence`), шестерни (`Gears_Top/Bottom`), `Buttress_Tower`, `Top_Lift_Base`, `Terrain_Cadaver_StonePath`.
- **Флаги/баннеры:** `Banner_Red/Blue/Endless/Union/Outlaw` — геральдика фракций; `CLIP_Lowered` — опущенный клинок/механизм.
- **Горки/трупы:** `MeatCorpse_ShortArm/Head`, `gore_small_bones_1`, `gore_Med_Bones`, `SkelProp_Ribs`, `Gore_Small_1`, `bottomSpike_Single` + материал `PSX_megaCurseGore`.
- **Анимация (единственная скелетная часть):** клипы `hand_idle`, `hand_jump` + `longDrawBridge_raising/lowering/raised_idle/lowered_Idle` → контроллеры `a_duchessHand1` и `a_drawBridgeTall`: сцена «рука герцогини» управляет подъёмным мостом крепости.

## Материалы и текстуры

- `PSX_megaCurseGore` (PSX-стек, S16) — горки/трупы; `PSX_waterScrolling_Cadaver` + Texture2D `waterScrolling_Cadaver` — прокручивающаяся «вода»/туман региона Cadaver; один материал без имени (pid=4) — скорее всего дефолт-заглушка.
- `.resS` = 1 777 552 B — умеренный объём сырых данных (меш-данные + текстура).

## Sidecars

- `.assets`: 4 641 504 B.
- `.assets.resS`: 1 777 552 B.
- `.resource`: **отсутствует** — FMOD-банков нет; звук крепости идти не должен (сверить при сжатии аудио, S12).

## Выводы для порта

1. 171 Mesh → имплементация/LOD при сборке сцены крепости (S41+, точное место — по ссылкам сцен); все именованы,主题 ясны.
2. `a_duchessHand1` + `a_drawBridgeTall` — интерактивный механизм (рука герцогини качает подъёмный мост): перенести как есть (6 клипов, дешёвые); проверить триггеры в сцене.
3. `PSX_megaCurseGore` + `PSX_waterScrolling_Cadaver` — PSX-стек; текстуру воды проверить на ASTC (S46).
4. `.resource` нет → бандл не участвует в FMOD-дедупликации.
5. Манифест: `extracted\sharedassets16\manifest_only.json` (в git не коммитится, по правилам FACTS).

Артефакты сессии: `tmp\S38_summarize_sa16.py`, `tmp\S38_names.py`, `tmp\S38-sharedassets16-summary.txt`, `tmp\S38-sa16-names.txt`.