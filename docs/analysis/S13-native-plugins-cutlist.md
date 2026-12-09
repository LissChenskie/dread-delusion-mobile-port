# S13 — Нативные плагины: список вырезаемого для Android

> **Цель:** инвентаризация нативных плагинов Windows-сборки, которые нужно удалить или заглушить для Android-порта на Samsung A51 (SM-A515F).

---

## 1. Инвентарь нативных плагинов (Windows)

### Файлы в `Plugins/x86_64/`

| Файл | Размер | Назначение | Android? |
|---|---|---|---|
| `steam_api64.dll` | 262 944 B | Steam API (Valve) | ❌ Удалить |
| `lib_burst_generated.dll` | 91 136 B | Burst-компилированные job'ы | ❌ Удалить |

### DLL в корне игры (Windows-only)

| Файл | Размер | Назначение | Android? |
|---|---|---|---|
| `GameAssembly.dll` | 42 596 352 B | IL2CPP main assembly | ❌ → `libGame.so` (arm64) |
| `UnityPlayer.dll` | 31 004 856 B | Unity runtime | ❌ → `libunity.so` |
| `baselib.dll` | 417 976 B | Mono/CLR bootstrap | ❌ Не нужен |
| `UnityCrashHandler64.exe` | 1 183 416 B | Crash handler | ❌ Не нужен |
| `Dread Delusion.exe` | 666 624 B | Launcher | ❌ Не нужен |

**Итого нативных плагинов для удаления: 2 файла (~347 KB)**

---

## 2. Managed-сборки — анализ зависимостей

### 2.1 Facepunch.Steamworks.Win64.dll (Image 10)

- **TypeDefIndex:** 7695–8356 (662 типа)
- **Namespace:** `Steamworks` — `SteamAPI`, `SteamClient`, `SteamFriends`, `SteamUserStats`, `AuthTicket`, `CallResult<T>`, `Callback<T>`
- **Класс игры:** `DelusionSteam` (TDI 3597, `MonoSingleton<DelusionSteam>`)
  - Методы: `Init()`, `CheckSteamAchievement()`, `OnDestroy()`
- **Нативная зависимость:** `steam_api64.dll` (P/Invoke: `SteamAPI_Init`, `SteamAPI_RunCallbacks`, `SteamAPI_Shutdown`)

**Android-план:**
- Удалить `Facepunch.Steamworks.Win64.dll` из managed assemblies
- Заменить `DelusionSteam` на no-op заглушку с `#if UNITY_ANDROID`
- Все вызовы `SteamAPI_*` обёрнуть в `#if !UNITY_ANDROID`
- Ачивки: `AchievementData.androidID` уже есть в дампе — можно маппить нативно
- Steam Cloud / Workshop: не поддерживать

### 2.2 Unity.Burst.dll (Image 14) + Unity.Burst.Unsafe.dll (Image 60)

- **Unity.Burst:** TDI 9294–9386 (93 типа)
- **Unity.Burst.Unsafe:** TDI 10915–10917 (3 типа)
- **`[BurstCompile]` атрибуты:** 13 штук в дампе
- **`BurstLike` ссылки:** 24 (включая `BurstLike.SharedStatic<IntPtr>` jobReflectionData)
- **`lib_burst_generated.dll`:** 91 136 B — нативный плагин скомпилированных job'ов

**Android-план:**
- Удалить `Unity.Burst.dll` и `Unity.Burst.Unsafe.dll` из managed assemblies
- Удалить `lib_burst_generated.dll` из Plugins
- Удалить все `[BurstCompile]` атрибуты или заменить на `#if UNITY_EDITOR`
- Job'ы должны работать без Burst (IL2CPP fallback mode)
- Burst не критичен для gameplay — это оптимизация

### 2.3 __Generated assembly (Image 62, TDI 10922–10926)

- Только IL2CPP internals: `IActivationFactory`, `__Il2CppComObject`, `__Il2CppComDelegate`, `__Il2CppFullySharedGenericType`, `__Il2CppFullySharedGenericStructType`
- **Не удалять** — системный код IL2CPP

---

## 3. Assembly-CSharp-firstpass.dll (Image 17, TDI 9661–9795, 135 типов)

Ключевые типы для Android-порта:

| Тип | TDI | Назначение | Android? |
|---|---|---|---|
| `BuildInformationLogger` | 9661 | Логирование сборки | Оставить (без изменений) |
| `FrameTimingViewer` | 9672 | Отладка кадров | Можно вырезать (debug-only) |
| `GameObjectPlatformFilter` | 9689 | Фильтр платформ | ⚠️ Нужна проверка (Steam-специфичная?) |
| `LifecycleEventTrigger` | 9701 | События жизненного цикла | Оставить |
| `ProfileManager` | 9722 | Профили пользователя | Оставить |
| `UserDataInterface` | 9740 | Данные пользователя | Оставить |
| `Kittehface.Build.AndroidSKUInfo` | 9759 | Android SKU | ✅ Нужен для Android |
| `SupportedPlatform` | 9760 | Enum платформ | Android=12 |
| `AchievementData` | 9765 | Ачивки | ⚠️ `androidID` есть, Steam-ачивки вырезать |

**Вывод:** firstpass содержит игровую логику и Kittehface.Build — **не удалять целиком**. Только точечные правки (см. раздел 4).

---

## 4. Kittehface.Build — Android-хуки

- `SupportedPlatform.Android = 12` (enum) — уже поддерживается
- `AndroidSKUInfo` (TDI 9759) — содержит данные для Android-версии
- `AchievementData.androidID` — маппинг Steam-ачивок на Android ID

**План:**
- Использовать `AndroidSKUInfo` для platform-specific кода
- Маппинг Steam-ачивок → `AchievementData.androidID` для Google Play Games
- `GameObjectPlatformFilter` — проверить, нет ли Steam-only логики

---

## 5. Итоговый чеклист удаления/замены

| # | Что | Действие | Обоснование |
|---|---|---|---|
| 1 | `steam_api64.dll` | ❌ Удалить | Нативный Steam API |
| 2 | `lib_burst_generated.dll` | ❌ Удалить | Нативный Burst |
| 3 | `Facepunch.Steamworks.Win64.dll` | ❌ Удалить | Managed Steam API |
| 4 | `Unity.Burst.dll` | ❌ Удалить | Managed Burst |
| 5 | `Unity.Burst.Unsafe.dll` | ❌ Удалить | Managed Burst |
| 6 | `DelusionSteam` | 🔄 Заглушить | No-op для Android |
| 7 | `[BurstCompile]` атрибуты (13 шт) | 🔄 Удалить/обёрнуть | Burst не работает на Android |
| 8 | `GameAssembly.dll` | 🔄 Заменить | На `libGame.so` (arm64) |
| 9 | `UnityPlayer.dll` | 🔄 Заменить | На `libunity.so` |
| 10 | `baselib.dll` | ❌ Удалить | Mono bootstrap, не нужен для IL2CPP |
| 11 | `UnityCrashHandler64.exe` | ❌ Удалить | Windows crash handler |
| 12 | `Dread Delusion.exe` | ❌ Удалить | Windows launcher |
| 13 | `__Generated` (IL2CPP internals) | ✅ Оставить | Системный код |
| 14 | `Assembly-CSharp-firstpass.dll` | ✅ Оставить | Игровая логика + Kittehface |
| 15 | `AchievementData.androidID` | ✅ Использовать | Маппинг на Google Play |

---

## 6. Рекомендации

### Критично для Android-сборки

1. **Удалить все 5 файлов** (2 нативных + 3 managed Steam/Burst)
2. **Заглушить `DelusionSteam`** через `#if UNITY_ANDROID`
3. **Заменить `GameAssembly.dll` + `UnityPlayer.dll`** на Android-варианты
4. **Удалить Windows-специфичные исполняемые файлы** (`.exe`)

### Опционально (оптимизация)

5. Вырезать `FrameTimingViewer` (debug-only)
6. Проверить `GameObjectPlatformFilter` на Steam-логику

### Сохранить без изменений

7. `__Generated` — IL2CPP internals
8. `Assembly-CSharp-firstpass.dll` — игровая логика
9. `AchievementData.androidID` — использовать для Google Play

---

**Итого:** 5 файлов удалить, 3 заглушить/заменить, 5 сохранить.