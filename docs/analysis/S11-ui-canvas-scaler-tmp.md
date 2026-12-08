# S11: UI — DelusionMenu / CanvasScaler / TMP → safe area, DPI, масштаб 2400x1080

**Дата:** 2026-12-09  
**Статус:** Завершена

## Архитектура меню

### DelusionMenu (TypeDefIndex 3511)
- **Базовый класс:** `MonoSingleton<DelusionMenu>` — единственный инстанс на сцену
- **Управление:** через `DelusionGUI` (MenuState: inactive/pause/title/cinematic)

#### Активные панели (enum `ActiveMenuPanel`)
| Значение | Название | Описание |
|----------|----------|----------|
| 0 | `root` | Главное меню |
| 1 | `load` | Экран загрузки/сохранения |
| 2 | `options` | Настройки |
| 3 | `controls` | Управление |
| 4 | `resolution` | Разрешение |
| 5 | `difficulty` | Сложность |

#### Панели переназначения клавиш (enum `ActiveBindingPanel`)
| Значение | Название |
|----------|----------|
| 0 | `menus` |
| 1 | `movement` |
| 2 | `actions` |
| 3 | `selection` |
| 4 | `airship1` |
| 5 | `airship2` |

#### Ключевые поля
- `titleScreen`, `loadScreen`, `optionsScreen`, `pauseScreen` — GameObject'ы панелей
- `saveSlotText[]`, `eraseSaveButtons[]` — элементы UI для сохранений
- `controls: DelusionInputAsset` — ссылки на инпут-ассет
- `confirmState: ConfirmPanelStates` — состояние диалога подтверждения

#### Методы жизненного цикла
```csharp
public void ActivateMenu(bool hasSound)   // Открыть меню
public void DeactivateMenu()              // Закрыть меню
public void Init()                        // Инициализация (override)
public override void OnEnable() / OnDisable()
```

#### Методы навигации
```csharp
public void ActivateLoadScreen()
public void ActivateOptionsScreen()
public void ActivateResolutionScreen()
public void ActivateControlScreen()
public void ActivateDifficultyScreen()
public void CancelMenuInput()
```

#### Методы подтверждений
```csharp
public void ActivateConfirm_Quit()
public void ActivateConfirm_ResetControls()
public void ActivateConfirm_ReturnTitle()
public void ActivateConfirm_EraseSlot1() // Slot2, Slot3
public void ActivateConfirm_ChangeResolution()
public void ActivateConfirm_UseItem()
public void AcceptConfirmScreen()
public void CancelConfirmScreen()
public void DeactivateConfirmScreen()
```

#### ConfirmPanelStates (TypeDefIndex 3656)
Абстрактный класс с виртуальными методами:
- `OnStart()` — инициализация текста
- `OnCancel()` — отмена
- `OnAccept()` — подтверждение

**Потомки:**
- `ConfirmPanel_QuitGame` (3657)
- `ConfirmPanel_ResetControls` (3658)
- `ConfirmPanel_ChangeResolution` (3659)
- `ConfirmPanel_ReturnToTitle` (3660)
- `ConfirmPanel_EraseData` (3661) — содержит `SaveSlot eraseSlot`

## CanvasScaler (UnityEngine.UI, TypeDefIndex 9448)

### Режимы масштабирования (enum `ScaleMode`)
| Значение | Режим | Описание |
|----------|-------|----------|
| 0 | `ConstantPixelSize` | Фиксированный размер |
| 1 | `ScaleWithScreenSize` | Масштаб под разрешение |
| 2 | `ConstantPhysicalSize` | Физический размер (см, мм, дюймы) |

### Параметры
- `m_UiScaleMode` — режим масштабирования
- `m_ReferenceResolution: Vector2` — эталонное разрешение
- `m_ScreenMatchMode: ScreenMatchMode` — режим соответствия
  - `MatchWidthOrHeight` (0)
  - `Expand` (1)
  - `Shrink` (2)
- `m_MatchWidthOrHeight: float [0..1]` — баланс между шириной и высотой
- `m_ReferencePixelsPerUnit: float` — пикселей на единицу спрайта
- `m_FallbackScreenDPI: float` — DPI по умолчанию
- `m_DynamicPixelsPerUnit: float` — DPI для динамического текста

## TextMeshPro (TMP)
- Класс `TextMeshProUGUI` используется в UI (TypeDefIndex не найден в дампе напрямую, но подтверждён через поле `ItemDescriptionText`)
- Библиотека: `Unity.TextMeshPro.dll` (8868 типов)

## Мобильная адаптация для Samsung A51 (1080x2400)

### Рекомендации по CanvasScaler
```csharp
// В Unity Editor или скрипте инициализации:
canvasScaler.referenceResolution = new Vector2(1080, 2400);
canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
canvasScaler.matchWidthOrHeight = 0.5f; // Баланс
canvasScaler.referencePixelsPerUnit = 100f;
canvasScaler.fallbackScreenDPI = 480f; // Типично для 1080p
canvasScaler.dynamicPixelsPerUnit = 100f;
```

### Safe Area (вырезы, статус-бар)
```csharp
// Android safe area через SystemUI
RectTransform safeArea = RectTransform.CreateRect(
    Vector2.zero, 
    Vector2.one
);
// Применить через Canvas.scalingFactor
```

### DPI
- Samsung A51: ~480 DPI (1080x2400, 6.5")
- Установить `m_FallbackScreenDPI = 480` для корректного масштабирования

### Рекомендации по UI
1. **Минимальный размер кнопок:** ≥ 44x44 px (Apple HIG) или ≥ 48x48 dp (Android)
2. **Отступы:** учитывать safe area (notch, статус-бар ~24dp сверху, навигационная панель ~48dp снизу)
3. **TMP:** использовать dynamic fonts для экономии памяти
4. **Canvas:** ограничить количество rebuild (использовать `CanvasUpdate.RegisterForRebuild`)

## Структура файлов проекта

```
dread-delusion-mobile-port/
├── Assets/
│   ├── Scripts/
│   │   ├── UI/
│   │   │   ├── DelusionMenu.cs
│   │   │   ├── ConfirmPanelStates.cs
│   │   │   ├── ConfirmPanel_QuitGame.cs
│   │   │   ├── ConfirmPanel_ResetControls.cs
│   │   │   └── ...
│   │   └── Managers/
│   │       └── DelusionGUI.cs
│   └── Prefabs/
│       ├── UI/
│       │   ├── Canvas_Scaler.prefab
│       │   ├── Button.prefab
│       │   └── ...
```

## Выводы

1. **Меню иерархическое:** `DelusionMenu` управляет 6 основными панелями + 6 панелями переназначения
2. **Подтверждения:** через абстрактный `ConfirmPanelStates` — легно расширять
3. **CanvasScaler:** поддерживает все режимы, для A51 рекомендуется `ScaleWithScreenSize` + `MatchWidthOrHeight`
4. **TMP:** библиотека есть, использовать для текста
5. **Safe area:** требует ручной настройки под Android (notch, статус-бар)

## Следующие шаги (S12+)
- Интеграция `DelusionInput` с тач-управлением
- Оптимизация Canvas для мобильных GPU
- Тестирование на реальном устройстве