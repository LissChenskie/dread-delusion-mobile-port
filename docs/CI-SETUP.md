# Настройка CI: Android APK через GitHub Actions

Для сборки нужны приватность репозитория с игровыми ассетами, Release `port-assets-v1`
с базовым Unity-проектом и Unity Personal license в секретах GitHub. Unity Personal
бесплатная.

## 1. Приватный репозиторий — обязательно

GitHub → репозиторий → Settings → General → Danger Zone → Change visibility → Make private.

В архиве и итоговом APK находятся ресурсы оригинальной игры. Полная сборка не запускается,
пока репозиторий публичный: workflow проверяет `.private` перед скачиванием проекта.

## 2. Базовый проект в Release

В Releases должен существовать тег `port-assets-v1` с файлом `port-project.zip`
(AssetRipper-экспорт Unity-проекта, около 738 MB). Workflow скачивает его сам через
`GITHUB_TOKEN`. Повторно загружать архив при изменениях в `port-overlay/` не требуется.

## 3. Unity Personal license → GitHub Secrets

1. Установи Unity Hub и войди в Unity ID.
2. Hub → Preferences → Licenses → Add → **Get a free personal license**.
3. Найди файл лицензии:
   - Windows: `C:\ProgramData\Unity\Unity_lic.ulf`
   - Mac: `/Library/Application Support/Unity/Unity_lic.ulf`
4. GitHub → Settings репозитория → Secrets and variables → Actions → New repository secret:
   - `UNITY_LICENSE` — содержимое файла `.ulf` целиком;
   - `UNITY_EMAIL` — email Unity-аккаунта;
   - `UNITY_PASSWORD` — пароль Unity-аккаунта.
5. Выйди из Unity Hub, чтобы освободить лицензионное место для CI.

Документация активации: https://game-ci.com/docs/github/activation

## 4. Полная сборка Android

1. Открой GitHub → Actions → **Android APK (full)**.
2. Нажми **Run workflow** на ветке `main`.
3. Оставь `release = true` для обычной Release-сборки. Выключай только для диагностической Development-сборки.
4. После успешного выполнения скачай артефакт `dread-delusion-android-full`.
5. Внутри будет `DreadDelusionPort-full.apk` и, если они созданы, Unity build logs.

Workflow расположен в `.github/workflows/android-full.yml`. Он проверяет приватность репозитория,
наличие трёх Unity-секретов и базового Release, запускает CI-тесты и overlay lint, проверяет
наличие всех 26 Unity-сцен, применяет `port-overlay/`, затем собирает ARM64 Android APK
на Unity 2022.3.60f1. По умолчанию Development Mode выключен.

**Важно о текущем состоянии порта:** эта задача включает все 26 сцен и ассеты базового
экспорта плюс текущие реализации из `port-overlay/`. Это полная сборка имеющегося проекта,
но успешная компиляция сама по себе не означает, что вся оригинальная логика игры уже
восстановлена и проверена на устройстве.

## 5. Старая smoke-сборка

`Android APK (smoke)` оставлена для прежних проверок и не является целевой задачей для
получения полного APK. Для обычной сборки используй только **Android APK (full)**.

## Если сборка упала

Открой упавший запуск в Actions и скопируй лог первого красного шага. Для ошибок Unity
особенно важны `game-project/Logs` и вывод шага **Build full Android APK**.
