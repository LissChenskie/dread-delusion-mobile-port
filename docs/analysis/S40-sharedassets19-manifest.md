# S40 — sharedassets19.assets: MANIFEST_ONLY

## Файлы

- `sharedassets19.assets` — 46 093 448 B, **924 объекта** (manifest_only.json, match=True)
- `sharedassets19.assets.resS` — 9 419 936 B (сырые данные мешей)
- `sharedassets19.resource` — 38 432 B, магия `FSB5` → маленький FMOD-банк (сэмплер `lightning_*`)

## Типы

| Тип | Кол-во |
|---|---|
| Mesh | 606 |
| MonoBehaviour | 265 |
| Material | 17 |
| AnimationClip | 14 |
| AnimatorController | 10 |
| Texture2D | 9 |
| AudioClip | 2 |
| PreloadData | 1 |

Самый крупный бандл из разобранных (46 MB): 606 Mesh + 265 MonoBehaviour.

## Contents

**Диалоги (ядро):** 265 MonoBehaviour (260 именованы), **223 DialogueNode** — графы диалогов XNode. Speaker-теги: Orlaith ×14, RELAY ×2, QUESTIONS, AFTER FIRST TIME, «Let's not linger»; остальные 202 с пустым/общим тегом. Плюс 5 безымянных, `Avatar`/`AvatarA`, `BasaltUnderA/B/C/E/F/G` (базальтовые подземелья).

**Анимация:** 14 клипов + 10 AnimatorController: `Tram_Arrive/Depart/IdleClosed/IdleOpen` (трамвай), `EmbDoorVert_*` (вертикальные двери Emberian), `emberian_Idle/IdleScratch`, `funguy_loop`, `combatStance_UnionMale`, `taunt_UnionMale`, `Hologram_Breathing` + `a_EmberianHologram`.

**Меші:** 606 — основа бандла; темы по именам: `BasaltUnder*`, трамвай, Emberian-интерьеры (см. анимации). `.resS` 9.4 MB — геометрия.

**Прочее:** 2 AudioClip (`lightning_1/2` — дублируют FSB5-банк, дедупл. как в S16/S17), 9 Texture2D, 17 Material, PreloadData ×1 (на Android не переносится, S29).

## Выводы для порта

- Бандл «диалоговый + геометрия»: DialogueNode-графы переносить как данные (TextAsset/JSON-конвертация при репорте, см. S10/S38).
- 606 Mesh → LOD/имплей при пересборке (S74), полный экспорт нецелесообразен.
- `.resource` FSB5 маленький (38 KB) — только сэмплеры; музыка не затронута.
- `lightning_*` AudioClips дублируются в FMOD-банке → deduplicate при сжатии.
- Трамвай/двери/голограмма — интерактив, перенести при пересборке сцен (S41+).

## Артефакты

- `tmp/S40_summarize_sa19.py` — скрипт
- `tmp/S40-sharedassets19-summary.txt` — сводка
- `extracted/sharedassets19/manifest_only.json` — 924 записи (в git не коммитится)
