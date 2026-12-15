# План декомпиляции и fidelity-верификации порта

Цель: довести порт до полного паритета с оригиналом (Unity 2022.3.60f1, PC-бинарник).
Источник правды: Cpp2IL ISIL-дамп (`tmp\cpp2il_isil\IsilDump\Assembly-CSharp\`, 743 файла / ~6265 методов
Assembly-CSharp) + `il2cpp-dump\dump.cs` (сигнатуры/оффсеты) + `.rdata` GameAssembly.dll (константы).
Метод: для каждого класса — снять ISIL-скелет (вызовы+строки) или полный ISIL, переписать тело 1:1,
линт (`port-overlay\ci\overlay_lint.py`), CI, проверка на устройстве.

## Статус по системам

| Система | Статус | Батчи |
|---|---|---|
| Освещение/время (StarOrbit, DayNight, AtmosphereAudio) | ✅ по декомпиляции | 102, 104 |
| Лор-пороги, репутации фракций, кубы (логика) | ✅ по декомпиляции | 105 |
| ChartHandIn | ✅ | 106 |
| Квесты DelusionTasks (ядро) | ✅ | 107 |
| Диалоги DelusionDialogueController | ✅ | 108 |
| AI-граф врагов (AINodeGraph/AIState/AITransition/Message/FindAgent) | ✅ | 109, 111 |
| EnemyController (Agent-поверхность, корутины, TraverseDoor) | ✅ | 109, 110 |
| Стейты дефолтных/щит-графов (Wander/Patrol/MoveAndMelee/Seek/Block/KeepDistance/Follow/PerformMelee/OneTimeAction…) | ✅ | 110, 112 |
| Переходы (Cooldown/Randomly/OnlyNTimes/SelfCondition/ReturnToStart/ChangeCombatMode/CanDrinkPotion/CheckLineOfSight/Listen/AnyState) | ✅ | 109–113 |
| PlayerAgent | ✅ (throw-стабы оригинала повторены) | 113 |
| EnemyCombat (attack-входы) | ✅ | 115 |
| DelusionManager (StartGame/GameReset/RefreshPlayer) | ◐ частично (Init/Update — порт-специфика PortBootstrap) | 114 |

## План работ

### P1. Точные значения таблиц (field-RVA)
- Таблицы кубов DelusionDiceRoll (Easy/Medium/Hard/Brutal int[5]): инициализация в .ctor через
  `RuntimeHelpers.InitializeArray` с хэндлами в .data (Easy idx1, Medium idx3, Brutal idx7, Hard idx11).
  Хэндлы — packed (tag<<28|index); таблица Il2CppFieldRVA генерится в бинарь, в метаданных v31 её нет.
  Путь: маленькая C#-программа на Cpp2IL.Core API (метаданные знает Cpp2IL) ИЛИ ручной парсинг
  сгенерированной таблицы в .rdata. Сейчас стоят правдоподобные приближения (Gate fallback).
- Таблицы апгрейдов (PlayerHouseUpgradeMats/ItemUpgradeMats конструируются с параметрами —
  найти места конструирования в ISIL и снять значения; CraftingUpgrades — проверить инициализацию).
  ✅ 2026-12-15 (night run): ItemUpgradeData/CraftingUpgrades закрыты полностью (batch241-242):
  точная таблица материалов из .ctor ISIL + rarity-switch jump table из дизассемблера
  (capstone в tools\pylibs). Все .rdata float-константы игры сняты с GameAssembly.dll
  (SteamLibrary, batch224) — предположений по константам не осталось, кроме FCE0-подобных
  неиспользуемых. Таблицы кубов остаются приближениями (метаданные/ hands не идентифицированы
  после перебора CodeRegistration+InitializeArray native lookup).

### P2. EnemyAnimator — верификация выдуманных тел
Методы, вызываемые из EnemyCombat/EnemyController: OnAttack/OnAttackTwo/OnAttackStrong/OnAttackTaunt,
OnReadyBow/OnReadySpell, WeaponOut/CombatHolster/AttackWeaponOutCheck, ActivateHolsterAnim,
ToggleAttackObjects/ToggleSpellEffect, ResetAnimations, AnimTrigger. Сверить каждый с ISIL
(EnemyAnimator.txt), переписать расхождения. Приоритет: holster/weaponOut логика (влияет на бой).

### P3. EnemyCombat — оставшиеся методы
ReleaseBow/SpellRelease/AttackStarted/Ended/BowAttackEnded/SpellAttackEnded, TriggerSpellCast,
DrinkHealthPotion/ApplyPotion, GrabPotion. Сверить с ISIL; анимационные ивенты — источник урона.

### P4. DelusionManager Init/Update
Init оригинала: подписки DelusionInput.Debug1..10/DebugSave/DebugPublic, OnSettingsChanged, SteamClient.Init (try/catch LogError+LogException).
Update оригинала: SteamClient.RunCallbacks, targetFrameRate из настроек, FOV SmoothDamp.
Порт: Inquisitor уже покрывает F5/F9; Steam на Android — no-op гард. Выровнять только безопасное
(targetFrameRate из DelusionSettings если есть поле), остальное оставить порт-спецификой с комментариями.

### P5. Аудит выдуманных тел ранних батчей (41–102)
Инвентаризация: файлы оверлея с пометками «Порт (batchNN)» без «Оригинал». Для каждого крупного —
ISIL-скелет, сверка, перепись расхождений. Приоритет: бой/статы/инвентарь/веapons → сюжетные триггеры → UI-утилы.
✅ 2026-12-15 (night run): tree-sitter аудит всех 5311 методов оверлея vs ISIL (tmp\night_audit3.py):
кандидатов «большой ISIL + stub ours» не осталось. Закрыты: все Capture/RestoreState ISaveable (226-238,249),
IEnumerator.Reset x139 (247), resolution-подсистема DelusionSettings (245), Cinematics.Init подписка (246),
ActionTimer/EquipmentEnd (248), LiftLever bounce-back (252), звуки оружия по @-офсетам (243-244),
новые оверлеи RandomUtils/ScherasTools/CurrentTarget/EnemyLevel/TargetInRange/TextDatabase (239-240),
ComponentCache/DialogueSystemDB cctor (251). Остаётся задокументированно: AchievementsInterface
(PlayerPrefs-порт вместо социального SDK), GatherComponentIdentifiers (порт-скан batch93),
NoteFadeOn/NoteStay (Update-фейд порта вместо корутин), DelusionInputAsset/RetroRenderFeature (инертны).

### P6. Проверка на устройстве (гейт «готово»)
- Бой: дойти до врага, подтвердить вход в MoveAndMeleeAttack, урон игроку и от игрока.
- Диалог с NPC → стадия таска; сохранение/загрузка (PlayerPrefs PortSave*).
- FPS: сейчас 6–9 на A51; профилирование горячих путей графа (тики AIUpdate, FindAgents аллокации,
  EnemySpeedCalculation) — оптимизации только без изменения поведения, с замерами до/после.

### P7. Финал
- Репозиторий обратно в private (PATCH private=true, токен из F:\slopai\tokenddmp.txt).
- Синхронизация STATE.md в репо. Убрать apk-артефакты лишних батчей из release-parts (место на F:).

## Правила
- Всё только на F: (C: запрещён). Python — `tools\venv-unitypy\Scripts\python.exe`; inline `python -c`
  с кавычками в харнессе ломается — только файлы-скрипты в `tmp\`.
- Каждый батч: линтер 0 errors → коммит → пуш (один CI-ран за раз, concurrency отменяет старые).
- Лог упавшего CI: `tmp\ci_log2.py <runId>`, ошибки: `tmp\ci_errs.py`.
