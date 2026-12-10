# S18 — sharedassets1: манифест типов (MANIFEST_ONLY)

Дата: 2026-12-10. Инструмент: UnityPy 1.25.4 (venv `tools/venv-unitypy`).
Правило ROADMAP S18..S30: крупные файлы — только манифест типов, без полного экспорта.

## Исходные данные

| Файл | Размер |
|---|---|
| `sharedassets1.assets` | 7 269 824 B (5994 объекта) |
| `sharedassets1.assets.resS` | 524 982 480 B (сырые данные текстур/аудио) |
| `sharedassets1.resource` | 105 656 858 B (не изучен; проверить до сжатия) |

Манифест: `extracted/sharedassets1/manifest_only.json` (mode=MANIFEST_ONLY, 5994 записи).
Сверка с файлом: `match=True` (5994/5994, все path_id совпадают).

## Статистика типов (top 25)

| Тип | Кол-во | Тип | Кол-во |
|---|---|---|---|
| GameObject | 1342 | MeshFilter | 284 |
| Transform | 1312 | MeshRenderer | 269 |
| Sprite | 890 | Mesh | 159 |
| MonoBehaviour | 469 | AnimationClip | 69 |
| Texture2D | 410 | Material | 63 |
| SkinnedMeshRenderer | 367 | BoxCollider | 47 |
| ParticleSystem(+Renderer) | 36+36 | AudioClip | 33 |
| Rigidbody | 29 | AudioSource | 27 |
| RectTransform | 30 | CanvasRenderer | 27 |
| LODGroup | 18 | Shader | 16 |
| Animator | 16 | AnimatorController | 6 |
| CapsuleCollider | 10 | SphereCollider | 6 |

«Текстурных» объектов (Sprite+Texture2D+AudioClip): **1333** — основа для .resS 525 MB.

## Интерпретация

- Это **главный контент-бандл игры**: персонажи (367 SkinnedMeshRenderer, 159 Mesh,
  69 AnimationClip, 6 AnimatorController), бой/физика (BoxCollider 47, Rigidbody 29,
  CapsuleCollider 10), UI и иконки (Sprite 890, Texture2D 410).
- MonoBehaviour 469, именованы только 201 (проблема имён, как в S17; имена через `peek_name()`).
  Префиксы: `DialogueNode: ` ×67, `BottledVision` ×7, `Find Agent` ×5,
  `Change Combat Mode` ×4, `Cast Spell` ×2, `DreadPostProcess` ×2, `CharPanels` ×2 —
  то есть диалоговые узлы, заклинания, пост-процесс, UI-панели персонажа.
- Спрайты — в т.ч. игровые подсказки контроллера (`dd_prompt_xbox_dpaddown` и т.п.):
  для Android нужен тач-вариант подсказок (связка с S53).
- `DreadPostProcess` ×2 — кандидат на вырезание/упрощение в плане шейдеров S46.
- AudioClip 33 в Unity-клипах — возможен дубль с FMOD-банками (как в S16/S17) → deduplicate.

## Мобильные импликации (A51)

1. .resS 525 MB — основной объём; сжатие текстур в ASTC 6x6 (FACTS) даёт наибольшую экономию.
2. 367 скелетных рендеров + LODGroup 18 → проверить LOD-биасы и число полигонов персонажей.
3. ParticleSystem 36+36 → сократить частицы/дальность в Low-пресете.
4. `sharedassets1.resource` (105 MB) — назначение неизвестно; изучить до плана сжатия.

## Скрипты и артефакты

- `tmp/S18_summarize_sa1.py` — сводка типов + сверка манифеста (обобщение S17).
- `tmp/S18-sharedassets1-summary.txt` — вывод сводки.
- `extracted/sharedassets1/manifest_only.json` — 5994 записи (в git не коммитится).

## Дальше

- **S19:** `sharedassets3` — самый крупный (`sharedassets3.assets` 208 MB + .resS 66 MB
  + .resource 8.6 MB) → MANIFEST_ONLY тем же скриптом (обобщить `FILES`/путь).

