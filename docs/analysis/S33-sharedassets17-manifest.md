# S33 — sharedassets17: MANIFEST_ONLY (430 KB)

Дата: 2026-12-10. Задача S33 из STATE.next: «осталось sa17 430 KB, sa11 424 KB».

## Сверка sa11 (424 KB)

Инвентаризация `sharedassets*` в DATA показала: 424 KB = **sharedassets11.assets (423 988 B)** —
этот бандл уже обработан в S26, `extracted\sharedassets11\manifest_only.json` присутствует.
**Не переделывался.** Единственный новый файл серии — sa17.

## sharedassets17.assets (429 696 B)

- Объектов: **53** (manifest_only.json: `extracted\sharedassets17\manifest_only.json`, режим MANIFEST_ONLY)
- Типы: Mesh 28, MonoBehaviour 22, PreloadData 1, Material 1, Texture2D 1
- Sidecar'ы: `.assets.resS` 238 032 B — есть; `.resource` — **нет**
- Из 22 MonoBehaviour **все 22 — XNode DialogueNode**: узел диалога гильдии дирижаблей
  (`AirshipG_*` — Ask, Sailing 0-3, Purchase 0-2/B/BRANCH/PC, Upgrades 1-2, QUEST, PAY,
  NoCoin, NoPurchase, EXIT, GotShip, Default/DefaultPC/Default1, AskOwnShip_Default)
  + `AirshipGuild_Default` (scriptable-объект гильдии).
- 28 Mesh — геометрия/модули дирижабля и, вероятно, интерьер/пульт гильдии.

## Выводы для портирования

- sa17 — чисто контентный бандл гильдии дирижаблей: диалоги (XNode graph) + меши + 1 материал/текстура.
  Мобильный порт: те же узлы диалога, что и в sa14 — общий пайперейдер XNode уже нужен;
  отдельной механики не добавляет.
- `.resS` (238 KB) — стриминговые данные (вероятно текстура/аудио-буферы мешей/материала).
- Прямых рисков для A51 нет; бандл можно грузить лениво вместе с локацией гильдии дирижаблей.

## Артефакты

- `F:\slopai\test 1\extracted\sharedassets17\manifest_only.json` (53 записи)
- `F:\slopai\test 1\tmp\S33-sharedassets17-summary.txt`
- `F:\slopai\test 1\tmp\S33_summarize_sa17.py`