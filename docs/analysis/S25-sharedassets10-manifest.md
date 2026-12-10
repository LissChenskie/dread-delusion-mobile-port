# S25 — `sharedassets10` MANIFEST_ONLY

**Дата:** 2026-12-10
**Файл:** `Dread Delusion_Data\sharedassets10.assets` — 30 061 624 B (~30 MB)
**Режим:** MANIFEST_ONLY (полный экспорт отклонён: см. ниже)
**Скрипт:** `tmp/S25_summarize_sa10.py`
**Манифест:** `extracted/sharedassets10/manifest_only.json` (1247 записей, match=True)
**Сводка:** `tmp/S25-sharedassets10-summary.txt`

## Статистика

- **1247 объектов**, manifest_only.json сверен с файлом (match=True).
- Типы: **Mesh 1056 (85%)**, MonoBehaviour 107, AnimationClip 36, Material 24, AnimatorController 10, AudioClip 8, Texture2D 4, PreloadData 1, Avatar 1.
- MonoBehaviour: именовано **107/107 (100%)**; `DialogueNode:` ×102 (из них 3 — `DEBUG`, «заметки» разработчиков в контенте).

## Бандл региона: Clockwork / Каэр-Вела (продолжение S23)

Состав подтверждается именами:

- **NPC Clockwork:** `cwkKing_idle`, `cwkLibrarianArm_idle(+holding)`, `a_cwkLibrarianArm`, `a_cwkQuarantineGuardian`, `a_CwkGiantTeapot`, `a_CwkMusicBox`, `a_CwkNoiseBox`, `a_CorruptHuman_NPC`, `CadaverArmour_Legs`, `Clockwork_ExtraHead.012`, `Endless_MaskNoble`, `Machinist_F_RbotLeg.L`.
- **Окружение:** `Library_floor`, `lift_shaft`, `FireFX_SmokeTrail_Transp`.
- **Диалоги:** префиксы AirshipG ×21, CaerVela06/07 ×18, Caer5 ×8, ROOT H ×2, UNTRUT/MISSIN — ветки дирижабля/Каэр-Велы (S23 был диалоговый бандл Каэр-Вела/дирижаблей — этот продолжает тему).
- **Материалы:** PSX-стек (`PSX_WaterPolluted`, `pt_snowHeavy32`, `pt_snowSmall32`, `z_WoodFloor.002`) → «загрязнённая вода» и снег — окружение Clockwork-региона.
- **Текстуры (4):** `atlas_clockworkEnemies_mini`, `snow_heavy`, `GameBoard`, `snow_small` — лёгкий по текстуре бандл (`.resS` всего 3.6 MB).

## Аудио

- 8 клипов `Dd_Sx_Jtp_Clckwrk_*` (Librarian Arms, Factory Landships engine loop, Phonebox ring) — Clockwork-специфичный звук.
- `sharedassets10.resource` (175 104 B) = **FMOD-банк FSB5** (магия `46 53 42 35`, 7-й по счёту) — дедуплицировать с клипами при сжатии (как S17/S21/S23).

## Решение по экспорту

- 1056/1247 (85%) — Mesh; UnityPy отдаёт их только бинарным `.asset`, переносимо без Unity → **полный экспорт отклонён**, манифеста достаточно.
- 1056 Mesh → LOD/имплей в **S74**; 36 AnimationClip + 10 AnimatorController + 1 Avatar → скелетные NPC (сверить с S23: 33 клипа, 151 SMR).
- `.resS` 3.6 MB / `.resource` 175 KB — малые; текстуры → ASTC 6x6 в S72, FMOD → compressed (чеклист S16).

## Итог

`sharedassets10` — второй бандл Clockwork/Каэр-Вела: диалоги дирижабля (AirshipG), NPC-костюмы Clockwork (королева, библиотекарь-руки, гигантский заварочный чайник), снег/загрязнённая вода. Полный экспорт не требуется; манифест зафиксирован.
