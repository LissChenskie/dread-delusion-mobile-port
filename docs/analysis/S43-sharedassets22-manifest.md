# S43 — `sharedassets22` MANIFEST_ONLY

## Статистика

- `sharedassets22.assets` (1 275 800 B): **894 объектов**, `extracted\sharedassets22\manifest_only.json` сверен с файлом (match=True).
- Типы: GameObject 258, Transform 258, SkinnedMeshRenderer 125, Mesh 79, MonoBehaviour 63, MeshFilter 27, MeshRenderer 24, Material 17, Texture2D 9, Rigidbody 6, BoxCollider 5, AudioSource 5, Animator 3, ParticleSystem 3, ParticleSystemRenderer 3, CapsuleCollider 2, AudioLowPassFilter 2, PreloadData 1, TrailRenderer 1, SphereCollider 1, NavMeshAgent 1, LODGroup 1.
- Sidecars: `.assets.resS` = 2 906 848 B; **`.resource` нет** (FMOD-банков не несёт).
- Полный экспорт отклонён: SkinnedMeshRenderer 125 + Mesh 79 (скелетная геометрия персонажей) — доминирует бинарная геометрия, перенос через Unity → LOD/имплей (S74).

## Типы и именованность

- MonoBehaviour 63, именованы 32:
  - `DialogueNode:` ×30 — диалоговый граф региона (один из самых крупных наборов);
  - `<unnamed>` ×31 — служебные/безымянные компоненты;
  - `Creature Isle Kaea` ×1, `cephalokAgent` ×1 — **классов в дампе нет** (проверено поиском по `dump.cs`) → имена экземпляров, как `CasMem_*` (S42) и `SecretAdventurer` (S28).
- Игровая логика: Rigidbody 6, BoxCollider 5, CapsuleCollider 2, SphereCollider 1, NavMeshAgent 1, LODGroup 1 — активные сущности с физикой/АИ.

## Суть бандла

- **Бандл существ/крейча**: материалы `PSX_creatureIntestines_*` (Blood/Purple/Veins), `PSX_creature_Shell*`, `PSX_creature_Slime*` (Grass/Orange/Stones/Underwater), `PSX_creature_tentacle`, `PSX_cursedmush*` (Branches/Holes/Slime), `char_lizardSkin`; текстуры `shellRibbed*`, `lizardSkin`, `shroom*`, `creatureBlood_yellow` — cephalopod/слизневые твари + грибной крипт.
- **Скелетные humanoиды**: 125 SkinnedMeshRenderer — кости-имена `Soldier_M_*` (39), `Cultist_M_*` (14), `Inqstr_M_*` (14), `Deserter_*` (13), `Thief_*`, `Noble_*`, `Wizard_*` — экипировка/броня людей (щитки, наплечники, поножи).
- `Kaea` в `Creature Isle Kaea` — вероятно имя NPC/существа на одном из островов; `cephalokAgent` — агент cephalopod-твари.

## Выводы для порта

- 79 Mesh + 125 скелетных рендерера → LOD/имплей при пересборке (S74); скины — бинарные, не переносить вручную.
- 30 DialogueNode → пересобираются через XNode-графы (S10/S41+); это один из крупнейших диалоговых пучков.
- 3 Animator (безымянные контроллеры) — скелетная анимация существ/людей, не дублируется в FMOD.
- FMOD-банка нет → аудио-дедупликация (S12) не задействована.

## Остаток

Бандлы до конца: sa24 (S44) — последний.