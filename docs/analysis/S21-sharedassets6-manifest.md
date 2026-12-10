# S21 — `sharedassets6` MANIFEST_ONLY

> Режим: **MANIFEST_ONLY** (20.7 MB — крупный файл, тела не экспортируем, только манифест типов).
> Образец: S18 (`sharedassets1`), S19 (`sharedassets3`). Инструмент: UnityPy 1.25.4 (venv на `F:`).

## Файлы

| Файл | Размер |
|---|---|
| `sharedassets6.assets` | 20 714 024 B (20.7 MB) |
| `sharedassets6.resource` | 27 640 256 B (27.6 MB) |
| `sharedassets6.assets.resS` | 6 086 576 B (6.1 MB) |

- Манифест: `extracted/sharedassets6/manifest_only.json` — **8241/8241** объект, `match=True` (сверено со файлом).
- Скрипт: `tmp/S21_summarize_sa6.py`; сводка: `tmp/S21-sharedassets6-summary.txt`.

## Статистика типов (8241 объектов)

| Тип | Кол-во | Тип | Кол-во |
|---|---|---|---|
| MonoBehaviour | 6169 | MeshFilter | 58 |
| Mesh | 638 | MeshRenderer | 55 |
| GameObject | 319 | Material | 41 |
| Transform | 319 | Texture2D | 22 |
| AudioClip | 230 | AnimatorController | 18 |
| AnimationClip | 178 | BoxCollider | 11 |
| SkinnedMeshRenderer | 137 | ParticleSystem(+Renderer) | 9+9 |
| — | — | Rigidbody / AudioSource | 6 / 5 |

Прочее: LODGroup 4, Animator 3, CapsuleCollider 2, AudioLowPassFilter 2, NavMeshData 1, PreloadData 1, Avatar 1, TrailRenderer 1.

`texture_like_objects=252` (Texture2D 22 + AudioClip 230) — данные текстур в `.resS` (6.1 MB, modest).

## MonoBehaviour: диалоговый бандл

- Именовано **6031/6169** (98%) — `peek_name()` работает всегда.
- **`DialogueNode:` ×3140** — самый крупный пул диалоговых узлов из всех sharedassets (sa1: ×67, здесь ×3140). Это **основной диалоговый контент-бандл**.
- Префиксы сцен/квестов: `DuchessManor` ×119, `rhydder` ×91, `queen-` ×86, `mentor1` ×81, `entomb` ×69, `maggot` ×59, `DEBUG` ×56, `flesh-` ×53, `thaw-f` ×50, `castle` ×47, `cartographerHallow` ×46, `Emberian1Camp` ×45, `Cinema` ×42.
- Примеры имён: `tutRest_PC1`, `mentor1_DarkStar_Duch_CINEMA`, `fangedDoor-PC`, `RustburgHermit_CharmS_PC`.

## Контент

- **Аудио**: 230 AudioClip — враги Clockwork (`Dd_Sx_Enemy_Monsters_Clockwork_Corrupted_Human_Taunt_*`), entomb/banished/joinEndQueen (музыка-хвосты), HumGen M Die. Часть дублируется с FMOD-банком (S16/S17) → deduplicate при сжатии.
- **Меши**: 638 Mesh + 137 SkinnedMeshRenderer — персонажи/враги (Wizard, EliteBot, Soldier, moth, Emberian, EndlessEnemy) и окружение (FullWall_North, tr_River_castle, Emberian_Rusty_Head).
- **Анимации**: 178 AnimationClip + 18 AnimatorController (cageSwing, moth_TakeDamage, cwkCannon_deathIdle, Attack2a_EndlessEnemy…).
- **NavMeshData: 1** — навигационная сетка региона лежит в этом бандле.

## `.resource` = FMOD-банк FSB5 (4-й)

- Магия `46 53 42 35` (`FSB5`), размер 27.6 MB — ещё один FMOD-банк (после `resources.resource` 158 MB, `sa3.resource`, `sa4.resource` 2.3 MB).
- В банках FMOD: музыка/голоса региона Clockwork/Emberian → чеклист S16 (FSB5→compressed, FMOD Ex→Studio).

## Выводы для порта

1. sa6 — второй по значимости диалоговый бандл (3140 DialogueNode): при реконструкции диалогов графы искать в нём прежде всего.
2. 230 клипов + FSB5-банк 27.6 MB: аудио-план S12/S16 применять к этому бандлу отдельно (дубликаты с `.resource` вырезать).
3. NavMeshData в бандле → не забыть при экспорте региона (S31+).
4. Манифест достаточен для планирования сжатия; полный экспорт — только если понадобится (как в S20 для sa4).
