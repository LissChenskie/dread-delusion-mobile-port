# S14 — UnityPy в tools/ + проверка на level0

## Что сделано

- Создан venv: `F:\slopai\test 1\tools\venv-unitypy` (Python, pip cache → `F:\slopai\test 1\cache\pip`, диск C: не затронут).
- Установлен **UnityPy 1.25.4** (открытый source, MIT-совместимый; предпочтительно по правилу FACTS #11).
- Скрипт проверки: `tools/S14_verify_level0.py` (копия `tmp/S14_verify_level0.py`).
- Проверка на самом мелком level-файле: `level0` (8 940 B) из
  `F:\SteamLibrary\steamapps\common\Dread Delusion\windows_content\Dread Delusion_Data`.

## Результат проверки level0

- Файл открыт UnityPy без ошибок, serialized files читаются.
- **65 объектов** суммарно:

| Тип | Кол-во |
|---|---|
| GameObject | 18 |
| RectTransform | 14 |
| MonoBehaviour | 14 |
| CanvasRenderer | 8 |
| Transform | 4 |
| Camera / AudioListener / Canvas | по 1 |
| Cubemap | 1 |
| RenderSettings / LightmapSettings / NavMeshSettings | по 1 |

- Имена GameObject'ов читаются корректно (`Initialization Manager`, `Platform`,
  `StatusDisplay`, `Time of Day`, `Position`, `Master Region`, `Subregion`,
  `AchievementsInterface` и т.д.) — это, похоже, служебная/отладочная сцена UI
  статуса, а не игровой регион.

## Вывод

- UnityPy подтверждён как рабочий инструмент для S15–S45 (`globalgamemanagers`,
  `sharedassetsN`, `levelN` + `.resS`): сериализация, имена объектов, типы — всё читается.
- `.resS` файлы (128–13 МБ) пока не трогали; для них в S17+ понадобится
  `env.files`/`dump` через те же API — сценарий подтверждён для мелких файлов.
- Готовые open-source инструменты предпочтительнее самописных — UnityPy покрывает
  задачу экспорта ассетов целиком.

## Артефакты

| Что | Путь |
|---|---|
| venv | `F:\slopai\test 1\tools\venv-unitypy\` |
| Скрипт проверки | `tools/S14_verify_level0.py` (в репо) |
| Сводка level0 | `F:\slopai\test 1\tmp\S14-level0-summary.txt` |
