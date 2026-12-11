# S41 — `sharedassets20` MANIFEST_ONLY

> Бандл: `sharedassets20.assets` (1 430 472 B) + `.assets.resS` (1 355 696 B). `.resource` нет (FMOD-банков не несёт).
> Манифест: `extracted\sharedassets20\manifest_only.json` — **418 записей**, сверен с файлом (match=True).
> Инструмент: UnityPy 1.25.4 (venv на F:), скрипт `tmp\S41_summarize_sa20.py`, сводка `tmp\S41-sharedassets20-summary.txt`.

## Типы (418)

| Тип | Кол-во |
|---|---|
| MonoBehaviour | 118 (из них **111 DialogueNode**) |
| Mesh | 103 |
| GameObject / Transform | 53 / 53 |
| MeshRenderer / MeshFilter | 28 / 28 |
| SkinnedMeshRenderer | 12 |
| Material | 7 |
| Texture2D | 4 |
| BoxCollider | 3 |
| ParticleSystem / Renderer | 2 / 2 |
| LODGroup | 2 |
| AnimationClip | 1 (`rasmussen_idle`) |
| AnimatorController | 1 (`a_rasmussen`) |
| PreloadData | 1 |

0 AudioClip, 0 AnimatorOverrideController, 0 Avatar, 0 NavMeshData.

## Имена MonoBehaviour (114/118 именовано, 97%)

- `DialogueNode:` ×111 — диалоговый бандл (XNode-графы, S10).
- Бесымянные: 4. Именованные вне диалогов: `DesertSwitchA`, `DesertSwitchB`, `Rasmussen`.

## Суть бандла

- **Регион пустыни (Desert)**: материалы `PSX_desertWood` + `PSX_desertWoodMessy`, `DesertSwitch_*`.
- **Враги NPC**: текстуры + материалы `lightningDude` (3 шт: base/depth/energy), `desertSpider`, `moths_alt` — скелетные персонажи (12 SkinnedMeshRenderer, `a_rasmussen` + клип `rasmussen_idle` — анимированный NPC-босс/торговец).
- **Товары/алхимия**: 53 GameObject — `Potion_*` (Red/Blue/Green/Purple/Yellow/Turq liquids + bottles), `Elixir_Red/Purple`, `potion_Luck_NoSave`, `wine_bottle`, `beerBeer`, `Coin`/`coin_3`/`coinValueHigh`, `Purse` ×2, `Ammo`, `Bottle`, `Cork` — витрина лавки/торговца (предметы-префабы).
- Служебные: `GraphicsToTurnOff`, `ModelRotator`/`CoinModelRotator` (вращение моделей в UI лавки), `smallParticles`.

## Для порта

- 103 Mesh + 2 LODGroup → LOD/имплей при пересборке (S74).
- 111 DialogueNode → пересобираются тривиально (XNode, S10); префиксов региональных нет — сверить сценой DesertIsle (S31+ / S51).
- `.resS` 1.35 MB ≈ только меши/анимация (всего 4 Texture2D, лёгкий бандл).
- Полный экспорт не делался: 25% Mesh (бинарные, переносимо только через Unity) → манифест достаточен.
- `.resource` отсутствует → FMOD не монтировать.

## Остальные бандлы (S42–S44)

sa21, sa22, sa24.
