# S20 — `sharedassets4`: полный экспорт (мелкий бандл, 284 KB)

**Дата:** 2026-12-10. **Инструмент:** UnityPy 1.25.4 (venv `tools/venv-unitypy`, всё на `F:`).

## Вход

| Файл | Размер |
|---|---|
| `sharedassets4.assets` | 284 160 B → 197 объектов |
| `sharedassets4.assets.resS` | 1 017 696 B (~1 MB) |
| `sharedassets4.resource` | 2 343 264 B (~2.3 MB) |

## Экспорт

- **197/197 объектов** → `extracted/sharedassets4/` (ассеты, не в git).
- `extracted/manifest.json` дополнен записью `sharedassets4`.
- 192/197 typetree JSON; **5 MonoBehaviour — fallback** (баг UnityPy 1.25.4, как в S17): `Animation Track`, `Animation Track (1)`, `Markers`, `MenuTimeline` → timeline-компоненты меню; сохранены raw `.bin`.

## Типы (197)

| Тип | Кол-во | Тип | Кол-во |
|---|---|---|---|
| Mesh | 175 | Texture2D | 1 |
| Material | 7 | Shader | 1 |
| MonoBehaviour | 5 | AnimatorController | 1 |
| AnimationClip | 4 | PreloadData | 1 |
| AudioClip | 2 | | |

## Выводы

1. **Бандл = геометрия мира** (175 Mesh: крыши, мосты, причалы, лестницы — `thiefHouse_Roof`, `Pier_Second_1`, `bridge_temple`, `Harbour_Land`…) + PSX-материалы (`PSX_townInterior`, `PSX_megaEndless_alphaBlend`, `PSX_waterScrolling_Autoscroll`) + текстура `waterScrolling`.
2. **`sharedassets4.resource` = FMOD-банк FSB5** (магия `46 53 42 35`), ~2.3 MB — 3-й банк после `resources.resource` (158 MB, S16) и `sharedassets3.resource` (8.6 MB, S19). Вероятно, меню/UI-звуки → в план сжатия S12.
3. `.resS` ~1 MB (мелкие текстуры/данные мешей) — трогать при ASTC-проходе.
4. 5 MonoBehaviour — timeline меню; проверить при переносе UI (S53).

## Артефакты сессии

- `tmp\S20_export_sa4.py`, `tmp\S20_summary_types.py` — скрипты.
- `tmp\S20-sharedassets4-summary.txt` — сводка.
- `extracted\sharedassets4\` + запись в `extracted\manifest.json` (локально).
