# S19 — `sharedassets3` MANIFEST_ONLY

**Файлы:** `sharedassets3.assets` 208 220 192 B, `sharedassets3.assets.resS` 66 369 712 B, `sharedassets3.resource` 8 580 832 B.
**Режим:** MANIFEST_ONLY (7784 > MAX_FULL=3000, 208 MB > 20 MB). Манифест сверен: `match=True`.
**Артефакты (не в git):** `extracted\sharedassets3\manifest_only.json` (7784 записи), `tmp\S19-sharedassets3-summary.txt`.
**Скрипты:** `tmp\S18_export.py sharedassets3` (генерация), `tmp\S19_summarize_sa3.py` (сводка).

## Типы (7784 объекта)

| Тип | Кол-во | Тип | Кол-во |
|---|---|---|---|
| Mesh | 4581 | AudioClip | 76 |
| MonoBehaviour | 1236 | AnimatorController | 71 |
| AnimationClip | 491 | Shader | 54 |
| Texture2D | 382 | SkinnedMeshRenderer | 54 |
| Material | 316 | MeshFilter/MeshRenderer | 24/24 |
| GameObject | 181 | BoxCollider | 21 |
| Transform | 181 | ComputeShader | 12 |
| Avatar | 10 | Rigidbody/ParticleSystem(+Renderer) | 10/10 |

Texture-like (Texture2D+Sprite+AudioClip) = 460.

## Имена / содержимое

- Именовано 989/1236 MonoBehaviour; **≈770 из них — DialogueNode** (395 без префикса + HighC 59, Frost4Fort 53, HC 49, HCEnd 49, Ignavius 48, gatebridge1 30, chainedGod 28, mentor2Fort 20, Duchess2Fort 16, CaerReplace 14, Emberian4Fort 14, …). Это **контент-бандл диалогов регионов** (HighC/HC = High Coast, Emberian, Caer, Ignavius…).
- Mesh — основная масса (4581): геометрия окружения и предметов (`en_goldPlinth`, `Sloop_Hull_Rudder`, `chainGear_2`, `Quaters_Outer_Backdoor`, `shuttle_cockpitDoorPatch`).
- AnimationClip (491): боевые/взаимодействия (`blockLoop_bows`, `attackReturnFromLeft_GSwords`, `death_bows`, `spellStart_UnionMale`, `forge_open`, `inactiveStart`).
- Texture2D (382): окружение и персонажи (`groundCliffRidgeDesert`, `Chest_Large_Alt`, `creatureIntestinesPurple`, `pwyllSkin_DeepGreen`, `carpetRugs`).
- Material (316): в т.ч. персонажные (`char_CaerGhost`, `char_CaerGhostDepth`, `char_CaxtonBody/Blanket`, `z_crystal`, `z_megaUnion`).
- GameObject: `ExplosionArmature`, `ArrowTrailParent`, `Graphics` — эффекты/боевые сущности.
- ComputeShader (12) — проверить, не завязаны ли на Steam-платформу (для Android заменить/вырезать).

## `.resource` (8.58 MB) — найден формат

Магия `46 53 42 35` = **FSB5 → FMOD Sound Bank** (как `resources.resource` в S16, 158 MB).
**Вывод:** у игры минимум 2 FMOD-банка: общий (`resources.resource`) и региональный (`sharedassets3.resource`).
План S12/S70 дополнить: сжимать оба FSB5, а Unity-клипы (76 AudioClip здесь) дедуплицировать с банками.

## Выводы для порта

1. `sharedassets3` = **регионы + боёвка + диалоги** (в отличие от `sharedassets1` = персонажи/UI/спрайты, S18).
2. Mesh 4581 — главный кандидат на LOD/упрощение и ASTC для связанных текстур; .resS 66 MB — второй по объёму после sa1 (525 MB).
3. DialogueNode ~770 — контент диалогов regions; для порта важны в первую очередь для локализации/тача (S53).
4. FMOD-банк в `.resource` → подтвердить план «FMOD Ex→Studio» (S16) на втором банке.
5. MANIFEST_ONLY: тела не экспортировались; при необходимости точечный экспорт — `S18_export.py sharedassets3 --force`.
