# S23 — `sharedassets8`: MANIFEST_ONLY + сводка типов

**Дата:** 2026-12-10 · **Инструмент:** UnityPy 1.25.4 (venv на F:)

## Исходные файлы

| Файл | Размер |
|---|---|
| `sharedassets8.assets` | 13 804 424 B (13.8 MB) |
| `sharedassets8.assets.resS` | 2 440 416 B (2.4 MB) |
| `sharedassets8.resource` | 115 648 B — **FMOD-банк FSB5** (6-й по счёту; `magic=FSB5`) |

## Манифест

- **1906 объектов**, `manifest_only.json` сверен с файлом (`match=True`).
- Манифест: `extracted\sharedassets8\manifest_only.json` (в git не коммитится — правило FACTS-10).
- Скрипт: `tmp\S23_summarize_sa8.py`, сводка: `tmp\S23-sharedassets8-summary.txt`.

## Типы

| Тип | Кол-во | | Тип | Кол-во |
|---|---|---|---|---|
| Mesh | 757 | | AnimatorController | 9 |
| GameObject | 284 | | Rigidbody | 7 |
| Transform | 284 | | Texture2D / AudioClip | 5 / 5 |
| MonoBehaviour | 257 | | BoxCollider / AudioSource | 5 / 5 |
| SkinnedMeshRenderer | 151 | | AnimatorOverrideController | 5 |
| AnimationClip | 33 | | Animator / ParticleSystem(+Renderer) | 3 / 3 (+3) |
| Material | 29 | | CapsuleCollider / AudioLowPassFilter | 2 / 2 |
| MeshFilter / MeshRenderer | 27 / 24 | | Прочее | PreloadData 1, Avatar 1, TrailRenderer 1, SphereCollider 1 |

## Выводы

1. **Диалоговый бандл региона CaerVela / AirshipG:** 103+ MonoBehaviour с префиксом `DialogueNode:`
   (CaerGodlet 31, AirshipG 27, SkiffHinter 14, CaerVela03 8, Caer3 8, CaerVela02 7);
   именовано 217/257 (84%). Регион «Каэр-Вела» + дирижабли (AirshipG) — связка с RegionSceneManager (S09).
2. **Статическое окружение:** 757 Mesh (`grounds_ramp_2`, `Ruins_Room1_Stairs`, `trashPile2`,
   `p_male_Stone_Base/Mid`, `grnd_Sign`) — главный объём; кандидаты на LOD/имплей (S74).
3. **Скелетные персонажи:** 151 SkinnedMeshRenderer + 33 AnimationClip (`Attack*_Wthing`,
   `idle_paeguth`, `Death_Idle_Wthing`) + 1 Avatar + 5 AnimatorOverrideController + 3 Animator →
   бой с врагами (Wthing) и NPC-анимации.
4. **Материалы персонажей/стен:** `char_CryptWyrm_gren`, `char_chainedGod_Ghostly`, `char_duke`,
   `char_hallowGhost`, `z_UnionWalls`, `z_blueBrickUnion` — подтверждают контент региона.
5. **Аудио:** 5 AudioClip + AudioLowPassFilter ×2 + FMOD FSB5 115 KB (маленький региональный банк;
   дедупликация с `.assets` при сжатии, S31+).
6. **Текстуры:** всего 5 Texture2D + 2.4 MB `.resS` (лёгкий бандл по текстуре) → ASTC 6x6 по плану S12/S54.

## Следующие

S24 — `sharedassets9` (3.2 MB, мелкий — возможен полный экспорт как S17); далее sa10 30 MB (MANIFEST_ONLY).
