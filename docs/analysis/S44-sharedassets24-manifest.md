# S44 — `sharedassets24` MANIFEST_ONLY (последний бандл)

> Дата: 2026-12-12. Режим: только манифест типов, без полного экспорта.
> Инструмент: UnityPy 1.25.4 (venv на F:). Скрипт: `tmp/S44_summarize_sa24.py`.
> Сводка: `tmp/S44-sharedassets24-summary.txt`. Манифест: `extracted/sharedassets24/manifest_only.json` (в git не коммитится).

## Файл

| Параметр | Значение |
|---|---|
| Размер `.assets` | 4 755 928 B |
| Объектов | **870**, manifest сверен с файлом (match=True) |
| `.resS` | 144 864 B (мелкий — только сырые данные мешей/анимации) |
| `.resource` | **нет** (FMOD-банков не несёт) |

## Типы (27 типов, top-25)

| Тип | Кол-во | Тип | Кол-во |
|---|---|---|---|
| MonoBehaviour | 268 | ParticleSystem(+Renderer) | 5+5 |
| GameObject | 189 | Texture2D | 4 |
| Transform | 189 | Animator | 3 |
| SkinnedMeshRenderer | 44 | CapsuleCollider / LODGroup | 2+2 |
| Mesh | 35 | AudioSource / AudioLowPassFilter | 5+2 |
| MeshFilter / MeshRenderer | 33+30 | TrailRenderer / SphereCollider | 1+1 |
| AnimationClip | 27 | NavMeshAgent | 1 |
| BoxCollider | 7 | PreloadData | 1 |
| Rigidbody | 6 | Material / AnimatorController | 5+5 |

**0 AudioClip, 0 Shader.**

## MonoBehaviour: 268, именовано 214

- **`DialogueNode:` ×196** (73%) — в т.ч. сюжетно-важные: `TURN VELA HOSTILE` ×3, `PLAYER DIED ALREADY?` ×3, `ACHIEVEMENT` ×2, `ISABET FACT CHECK`, `TASK LOGIC IF NEEDED`, `ROOT HUB`, `TRIGGER TASK?`.
- 54 без имени — служебные (компоненты, триггеры).
- Именованные не-диалоговые скрипты (18) — **ядро финала «Колыбели»**:
  `Angel`, `CaerAngel` (ангелы-боссы), `CradleAvatar`, `CradleAvatar_Charm`,
  `BasaltCradleB/C/D`, `DuchessCradleB/C/D`, `EmberianCradleB/C`, `FrostCradleB/C/D`,
  `VelaCradleA/B`, `VelaCradleDefeated`, `VelaCradleHostile`.

## Суть — финальная сцена «Колыбели» (Cradle)

- **Босс `angelSpawn`**: 14+ анимационных клипов (`angelSpawn_S1/S2`, `a1/a2`, `b1/b2`, `Taunt`, `Run`, `Walk`, `ShieldIdle/Walk/Hit/Break/Out/Atk1/2`, `Heal_1/2/3`, `dmg`, `Die`, `deathIdle`) — полноценная фаза с щитом/лечением; материалы `char_angelSpawn` + `char_angelSpawnWeapons`(+Depth) и текстуры `angelSpawn`/`angelSpawnWeapons`.
- **Клеймо/финал Vela**: `Vela_Kneel`, `VelaCradleA/B/Defeated/Hostile`, диалог `TURN VELA HOSTILE` — ветвление финала (Vela враждебна/покорена).
- **Герцогиня**: `duchess_dead`, `DuchessCradleB/C/D`.
- **Мех Кэкстона**: `caxtonMech_Dying`, материалы `char_CaxtonBody/Head_Bloody` + текстуры `CaxtonBody/Head_Bloody` — «кровавый» финальный бой с мехом.
- Остальные клипы: `DeathIdle_UnionFem` (смерть NPC-женщины Union).
- 44 SkinnedMeshRenderer + 3 Animator + 27 AnimationClip — скелетные персонажи/боссы; 35 Mesh — окружение Колыбели.
- 5 ParticleSystem + TrailRenderer + 5 AudioSource + 2 AudioLowPassFilter — эффекты заклинаний/босса и пространственный звук арены.
- 1 NavMeshAgent — NPC на финальной арене.

## Решения для порта

- **Бандл целиком переиспользовать** (96% контента — скелетная анимация + диалоги, не бинарные меши; полный экспорт НЕ делался: только манифест, как в S41–S43).
- `.resS` мелкий (141 KB) → текстуры/меши дёшевы; 4 Texture2D → ASTC по плану S72.
- Финальная арена (Колыбель) — ключевая сцена; проверить порядок загрузки 26 сцен (S51) и все ветки диалога Vela (`TURN VELA HOSTILE`, `PLAYER DIED ALREADY?`) при реэкспорте нод (S45+).
- **Все 26 бандлов `sharedassets*` сманифестированы (S17–S44) — фаза анализа ресурсов завершена.** Далее — реэкспорт/сборка (S45+).
