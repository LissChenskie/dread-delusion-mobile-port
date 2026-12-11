# S42 — `sharedassets21` MANIFEST_ONLY

## Статистика

- `sharedassets21.assets` (2 289 172 B): **152 объекта**, `extracted\sharedassets21\manifest_only.json` сверен с файлом (match=True).
- Типы: Mesh 85, MonoBehaviour 54, Material 6, Texture2D 3, AnimationClip 2, PreloadData 1, AnimatorController 1.
- Sidecars: `.assets.resS` = 1 097 504 B; **`.resource` нет** (FMOD-банков не несёт).
- Полный экспорт отклонён: 56% Mesh (бинарные, перенос через Unity → LOD/имплей S74).

## Типы и именованность

- MonoBehaviour 54/54 именованы (100%):
  - `DialogueNode:` ×42 (включая 1 `trade`) — диалоговый граф региона;
  - `CasMem_*` ×11 (`CasMem_Shared`, `CasMem_Union_A/B/C/D/F`, `CasMem_Wikkan_A..E`) — **классов в дампе нет** (проверено поиском) → имена экземпляров, аналогично `SecretAdventurer` (S28);
  - `Pulmona` ×1 — то же.
- Анимация: клипы `snailShop_idle` / `snailShop_look` + контроллер `a_snailShop` — анимированный торговый NPC.

## Суть бандла

- Геометрия + данные: 85 Mesh (окружение/пропсы), всего 3 Texture2D (`goblin_baked_alt3`, `pwyllFence`, `ropeRepeat`) — лёгкий по текстуре.
- Материалы: `PSX_unionMilitaryWood_Darker`, `PSX_ropeRepeat`, `PSX_pwyllFence`, `char_goblin_Black`, `char_unionAtlas_Ghostly` (+Depth) — «призрачный» атлас врага/персонажа.
- Имена `CasMem_Union_*` / `CasMem_Wikkan_*` привязывают бандл к регионам **Union** и **Wikkan** (WikkanIsle из S15); вероятно, узловой бандл с данными состояний/памяти нескольких локаций.

## Выводы для порта

- 85 Mesh → LOD/имплей при пересборке уровней (S74), как прочие геометрии.
- 42 DialogueNode → пересобираются через XNode-графы (S10/S41+); `CasMem_*` — проверить структуру при реэкспорте нод.
- `a_snailShop` — скелетный NPC (2 клипа), анимации не дублируются в FMOD.
- FMOD-банка нет → аудио-дедупликация (S12) не задействована.

## Остаток

Бандлы до конца: sa22, sa24 (S43–S44).
