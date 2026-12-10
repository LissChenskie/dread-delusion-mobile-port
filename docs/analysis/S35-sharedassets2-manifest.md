# S35 — `sharedassets2.assets` MANIFEST_ONLY

> Бандл уже был пилотно экспортирован в S17 (136 AudioClip). Здесь — типовой манифест как в S18–S34.

## Исходные данные

- Файл: `sharedassets2.assets` — **21 276 B** (2-й по мелкости после sa13 2160 B).
- Объектов: **137**, `manifest_only.json` сверен с файлом (**match=True**).
- Типы: **AudioClip 136 (99%)**, PreloadData 1.
- **0 MonoBehaviour, 0 DialogueNodes, 0 Mesh/Material/Texture** — чисто аудио-бандл.

## Аудио-клипы (136)

Имена — `Dd_Sx_*` (Sfx-категории Kittehface):

| Префикс | Кол-во | Назначение |
|---|---|---|
| `Dd_Sx_Jtp_*` | 40 | прыжки/платформенные SFX (jump) |
| `Dd_Sx_Ui_*` | 14 | UI-звуки меню/панелей |
| `Dd_Sx_Src_*` | 8 | скрежеты/источники (source/scrape) |
| `Dd_Sx_Attack_*` | 3 | атаки |
| `Dd_Sx_Int_*` | 2 | интерактив |
| разовые | 69 | амбиент/организм: `boneCrunch1/2`, `EndlessEarthquake`, `Clockwork Transform Piston`, `Stream Flow 1b rb`, `River Flow 2 rb`, `Mush Solo Echo Loop 1 Loud`, … |

## Бочонки-спутники

- `.assets.resS` — **нет**.
- `.resource` — **15 556 128 B, магия `FSB5` = FMOD Sound Bank** (8-й банк проекта после resources/S16, sa3, sa4, sa6, sa7, sa8, sa10). Это основной объём бандла: сами 136 клипов весят заголовками ~21 KB, а звук лежит в FMOD-банке.
- Вывод: бандл = **аудио-метаданные + FMOD-банк региона/контекста** (Jtp-блок — прыжки,Ui — интерфейс, остальное — окружение/существа).

## Выводы для порта (A51)

1. Дедупликация (как S17): клипы `Dd_Sx_*` есть и в `.assets`, и в FMOD-банках → после конвертации FSB5→сжатые клипы банковые дубли не тащить.
2. 136 клипов — кандидаты на mono/48–96 kbps по плану S12 (SFX), стриминг не нужен except амбиент-лупы (`Stream Flow`, `River Flow`, `Mush Solo Echo Loop`).
3. FMOD-банк 15.5 MB → конвертировать в compressed при сжатии (чеклист S16, п.1); не грузить целиком в память.
4. PreloadData (1) — на Android не переносится (S29).
5. Бандл тривиален для пересборки: аудио переназывается через AudioMixer-группы (S16), геометрии/сцен нет.

## Артефакты

- Скрипт: `tmp\S35_summarize_sa2.py`
- Сводка: `tmp\S35-sharedassets2-summary.txt`
- Манифест: `extracted\sharedassets2\manifest_only.json` (137 записей, в git не коммитится)
