# S22 — `sharedassets7`: MANIFEST_ONLY + сводка типов

**Дата:** 2026-12-10 · **Инструмент:** UnityPy 1.25.4 (venv на F:)

## Исходные файлы

| Файл | Размер |
|---|---|
| `sharedassets7.assets` | 10 237 964 B (10.2 MB) |
| `sharedassets7.assets.resS` | 5 663 808 B (5.4 MB) |
| `sharedassets7.resource` | 334 624 B — **FMOD-банк FSB5** (5-й по счёту; `magic=FSB5`) |

## Манифест

- **2200 объектов**, `manifest_only.json` сверен с файлом (`match=True`).
- Манифест: `extracted\sharedassets7\manifest_only.json` (в git не коммитится — правило FACTS-10).
- Скрипт: `tmp\S22_summarize_sa7.py`, сводка: `tmp\S22-sharedassets7-summary.txt`.

## Типы

| Тип | Кол-во | | Тип | Кол-во |
|---|---|---|---|---|
| Mesh | 864 | | MeshFilter | 27 |
| MonoBehaviour | 653 | | MeshRenderer | 24 |
| GameObject | 178 | | AnimatorController | 18 |
| Transform | 178 | | AudioClip | 8 |
| AnimationClip | 72 | | Rigidbody | 6 |
| Material | 56 | | BoxCollider / AudioSource | 5 / 5 |
| SkinnedMeshRenderer | 44 | | AnimatorOverrideController | 4 |
| Texture2D | 35 | | ParticleSystem (+Renderer) | 4 (+4) |
| — | — | | Animator / Avatar | 3 / 2 |

Прочее: CapsuleCollider 2, AudioLowPassFilter 2, PreloadData 1, Shader 1, TrailRenderer 1.

## Выводы

1. **Диалоговый бандл региона Ллуд/Пвайлл:** 557 из 653 MonoBehaviour (85%) — `DialogueNode:*`.
   Топ-префиксы: Culwych 106, Olwen 78, Dwynn 48, LluddShroom 38, LluddVillage 35, OnionGuard 34,
   PwyllMechFarmer 32, Nudd 30. Именовано 584/653 (89%).
2. **Статическое окружение:** 864 Mesh (вывески,castle,tower_stairs,ruin_foyer_roof) — главный объём бандла;
   кандидаты на LOD/имплей (S74).
3. **Анимации NPC:** 72 AnimationClip (`weapon_deathIdle`, `nautilob_attack*`, `spiderCoffin_fallFromSky`,
   `Lludd_digestionOverLoop`) + 2 Avatar + 4 AnimatorOverrideController + 3 Animator → скелетные NPC.
4. **Аудио:** 8 AudioClip в бандле + FMOD FSB5 334 KB (маленький — вероятно региональный/персонажный
   звук; сверить с банком при дедупликации, S31+).
5. **Текстуры:** 35 Texture2D (персонажные: `pw_OlwenHair`, `shroomUnderRed`) + 5.4 MB `.resS` → ASTC 6x6.
6. Имена материалов `char_pwAcc_*`, `char_pwBod_Culwych/Dwynn/Female` — персонажи Пвайлла, связка
   подтверждает диалоговое содержание.

## Следующие

S23 — `sharedassets8` (13.8 MB, MANIFEST_ONLY); далее sa9 3.2 MB, sa10 30 MB.
