# Настройка CI: APK через GitHub Actions (ручные шаги владельца, ~20 мин один раз)

Почему вручную: нужны приватность репозитория с игровыми ассетами и Unity-лицензия
привязанная к твоему Unity-аккаунту. Агент этого сделать не может (нет доступа к аккаунту).
**Пиратить ничего не надо** — лицензия Unity Personal бесплатная.

## Шаг 1. Сделать репозиторий приватным

GitHub → репозиторий → Settings → General → Danger Zone → Change visibility → Make private.
(В публичном репо нельзя держать ассеты игры и зип проекта.)

## Шаг 2. Залить базовый проект в Release

Локальный файл (уже собран агентом на F:):

```
F:\slopai\test 1\release-parts\port-project.zip   (~738 MB)
```

GitHub → Releases → Create a new release:
- Tag: `port-assets-v1`
- Title: `port-assets-v1`
- Attach `port-project.zip` (один файл, лимит Release 2 GB — влезает)

Это база из AssetRipper-экспорта (сцены/ассеты/скрипты-стабы). Дальше по ходу разработки
этот зип заново не заливаем: правки кода идут overlay-поверх через git (папка `port-overlay/`).

## Шаг 3. Бесплатная Unity Personal лицензия → секреты

1. Поставь Unity Hub на свою машину (любую ОС): https://unity.com/download
2. Зарегистрируй бесплатный Unity ID, залогинься в Hub.
3. Hub → Preferences → Licenses → Add → **Get a free personal license** (дождаться создания файла).
4. Найди файл лицензии:
   - Windows: `C:\ProgramData\Unity\Unity_lic.ulf` (папка скрытая — включи «Скрытые элементы» в проводнике)
   - Mac: `/Library/Application Support/Unity/Unity_lic.ulf`
5. GitHub → репозиторий → Settings → Secrets and variables → Actions → New repository secret:
   - `UNITY_LICENSE` — содержимое файла `.ulf` целиком (как текст)
   - `UNITY_EMAIL` — email Unity-аккаунта
   - `UNITY_PASSWORD` — пароль Unity-аккаунта
6. Выйди из Unity Hub (sign out) — так лицензия освобождается для CI (иначе может не хватить seat).

Источник шагов: https://game-ci.com/docs/github/activation (раздел Personal license).

## Шаг 4. Первый запуск

GitHub → Actions → **Android APK (smoke)** → Run workflow → подождать.
Артефакт: `dread-delusion-android-smoke` → скачать `DreadDelusionPort-smoke.apk`, поставить на A51.

⚠️ Честное ожидание от первой сборки: это smoke-APK (сцена PreBoot, логика скриптов ещё пустая —
AssetRipper в бесплатном режиме отдаёт сигнатуры без тел). Цель запуска №1 — проверить цепочку
«CI собирает APK, APK ставится и запускается на телефоне». Дальше разбираем ошибки компиляции
по логам Actions и наращиваем логику по слоям (см. docs/analysis/S52-assetripper-spike.md).

## Если сборка упала

Скопируй агенту текст ошибки из лога шага "Build Android APK" (GitHub → Actions → run → Build Android APK).
Агент правит код в `port-overlay/` и пушит — зип базового проекта перезаливать не надо.
