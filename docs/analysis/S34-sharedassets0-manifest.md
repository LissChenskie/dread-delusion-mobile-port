# S34 — `sharedassets0` MANIFEST_ONLY

> Бандл **17 000 B** — самый мелкий из оставшихся (S34 из S34–S44). Режим: только манифест, без полного экспорта (пилотный экспорт уже был в S17).

## Файлы

| Sidecar | Размер |
|---|---|
| `sharedassets0.assets` | 17 000 B |
| `.assets.resS` | **нет** |
| `.resource` | **нет** |

Ни FMOD-банка, ни сырых данных — чисто служебный/логический бандл.

## Манифест

- **62 объекта**, `manifest_only.json` сверен с файлом (`match=True`).
- Типы: **MonoBehaviour 59, PreloadData 1, Material 1 (`Default-Skybox`), Shader 1 (без имени)**.
- **0 DialogueNodes, 0 Mesh, 0 Texture2D, 0 AudioClip.**

## Суть — карта квестов/состояний игры

59 MonoBehaviour — нумерованные сущности состояний (префиксы = IDs/порядок):

- **01–13 `MQ_*`** — этапы главного квеста: `BL, BASALT, EMBERIAN, DUCHESS, FROST, UNDERLANDS, CRADLE, AIRSHIP, FINAL, VELA_KILL, VELA_PASSIVE, ANGEL_JOIN, ANGEL_BANISH`.
- **14–30, 59–70 `SQ_*`** — побочные: `HALLOW_UNION/PAEG, ENDL_QUEEN/ENTOMB, CWK_APHRA/BETRAY, PWYLL_SACR/SAVE, CAER, GODLET_KILLED/SPARED, TEA, ROTTEN, ARTEFACT, CASTLE, FLESH, WYRM, ERUDITE, ACADEMY_GOD, PORTALS, SKIFF, MISSING, DRANGORG`.
- **31–40** — системы: `DELUSION_1/2`, `MAP_1/2/3`, `SCOPE`, `COMPASS`, `DAYS`, `TRUTH`, `DRUNK`, `ALCHEMY_1/2`.
- **41–47** — экипировка/дом: `WEAPON_1/2`, `CLOTHES_1/2`, `EMB_ARMOUR`, `THORNWOOD`, `HOUSE_SEP/FER`, `SUMMON`.
- **80–81** — режимы: `IRONMAN`, `HARDMODE`.

Это де-факто **база состояний квестов/игрока** (QuestTracker-сущности), а не диалоги и не визуал.

## Выводы для порта

1. Бандл тривиален: 17 KB, без бинарных блобов → можно **полностью пересобрать/экспортировать** без риска (в S17 уже лежат сырые `.bin` + имена, тип-три UnityPy падал — known bug).
2. Для Android: эти сущности — кандидат на единый сериализованный **quest-state DB** (скрестить с `FactDB`/`CharWorldState` из S08/S04); 59 отдельных MonoBehaviours раздувают сцену.
3. `PreloadData` пустая — как в sa25 (S29): **исключить** из мобильной сборки.
4. `Default-Skybox`-материал + безымянный Shader — builtin-остаток; в URP небо задаётся RenderPipelineAsset (S54), бандл-ссылку не тащить.
5. Ничего сжимать нечего (нет аудио/текстур); единственный контент — имена/флаги.

## Артефакты

- Скрипт: `tmp\S34_summarize_sa0.py`
- Сводка: `tmp\S34-sharedassets0-summary.txt` (87 строк)
- Манифест: `extracted\sharedassets0\manifest_only.json` (62 записи, в git не коммитится)
