# S17 — Пилотный экспорт sharedassets0/2/5 (UnityPy)

**Дата:** 2026-12-10 · **Инструмент:** UnityPy 1.25.4 (venv `tools\venv-unitypy`) · **Скрипт:** `tmp\S17_pilot_export.py`

## Цель

Проверить пайплайн экспорта Unity-ассетов на мелких `sharedassets` до массового прогона S18–S30:
экспорт в `extracted/<stem>/` + сводный `extracted/manifest.json`.

## Результаты

| Файл | Размер | Объектов | Экспортировано | Типы (class id × count) |
|---|---|---|---|---|
| `sharedassets0.assets` | 17 000 B | 62 | 62 | 114 MonoBehaviour ×59, 21 Material ×1, 48 Mesh ×1, 150 ×1 |
| `sharedassets2.assets` | 21 276 B | 137 | 137 | 83 AudioClip ×136, 150 ×1 |
| `sharedassets5.assets` | 82 024 B | 39 | 39 | 43 Mesh ×29, 74 AnimationClip ×4, 114 MonoBehaviour ×5, 150 ×1 |

Всего **238/238** объектов экспортированы. Выход: `F:\slopai\test 1\extracted\` (в git не коммитится — FACTS №10).

## Находки

1. **sharedassets0 — сборник MonoBehaviour** (59/62): квестовые/средовые сущности (`01_MQ_BL`, `02_MQ_BASALT`, `03_MQ_EMBERIAN`, `04_MQ_DUCHESS`, `05_MQ_FROST`…), Material `Default-Skybox`, 1 Mesh.
2. **sharedassets2 — аудио**: 136 AudioClip (`Dd_Sx_*` — диалоги/окружение/удары: `Dd_Sx_Ui_Dialogue_Progression_01`, `boneCrunch1/2`, `EndlessEarthquake`). Подтверждает S16: игровые звуки лежат и в `.assets`, и в FMOD-банке `resources.resource` — при сжатии deduplicate.
3. **sharedassets5 — меши/анимации**: 29 Mesh (каюты дирижаблей: `Merchant_CrewQuaters_Outer`, `Navy_CrewQuaters_Outer`, `CaptainQuaters_Inner`, `Navy_Sails`, `Engine`, `Merchant_Prow`…), 4 AnimationClip.
4. Тип **150** (path_id=1, пустое имя) присутствует в каждом файле — служебный объект (вероятно header/ссылка на ресурсы); для порта не значим.
5. **Проблема UnityPy:** у 64 MonoBehaviour `read_typetree()` падает (`Expected to read N bytes, but only read M` — укороченный typetree). Fallback в скрипте: `peek_name()` + `parse_monobehaviour_head()` + сырые байты `.bin` — имя и head читаются всегда.
6. Успешные typetree-объекты сохраняются как `<path_id>_<name>.json` (типетри), неудачные — `<path_id>_<type>.bin` + head в manifest.

## Вывод для S18–S30

- Пайплайн рабочий: скрипт обобщить (список файлов из аргумента), для крупных файлов typetree-экспорт → только manifest типов, `.bin` fallback оставить.
- Манифест `extracted/manifest.json` — источник истины по составу; копировать сводки в `docs/index/`.
-AudioClip из sharedassets2 — кандидаты на конвертацию по плану S12.
