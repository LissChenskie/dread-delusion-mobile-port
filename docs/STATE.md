# STATE — Dread Delusion Mobile Port

> Файл переживает компакцию контекста. Обновлять в конце каждой сессии.
> Всё знание держать здесь и в docs/, а не в чате.

## current

- **next:** `S02` — Индекс дампа: потоковым скриптом `docs/index/classes.tsv` (typeDefIndex, namespace, class, startLine, endLine) + `assemblies.md`
- **done:** `S01`
- **blocked:** *(нет)*

## artifacts

### Готовое (не пересоздавать)

| Что | Путь | Размер |
|---|---|---|
| `dump.cs` | `F:\slopai\test 1\il2cpp-dump\dump.cs` | 21.8 MB / 477 110 строк |
| `il2cpp.h` | `F:\slopai\test 1\il2cpp-dump\il2cpp.h` | 31.6 MB |
| `script.json` | `F:\slopai\test 1\il2cpp-dump\script.json` | 66 MB |
| `stringliteral.json` | `F:\slopai\test 1\il2cpp-dump\stringliteral.json` | 1.4 MB |
| `DummyDll\` | `F:\slopai\test 1\il2cpp-dump\DummyDll\` | — |
| `gh.exe` v2.65.0 | `F:\slopai\test 1\tools\gh\bin\gh.exe` | — |
| `Il2CppDumper.exe` v6.7.46 | `F:\slopai\test 1\tools\Il2CppDumper\Il2CppDumper.exe` | — |

### Создано в S01

| Что | Путь |
|---|---|
| Скрипт окружения | `F:\slopai\test 1\env.ps1` |
| Факты | `F:\slopai\test 1\FACTS.md` |
| Роадмап | `F:\slopai\test 1\ROADMAP.md` |
| Состояние | `F:\slopai\test 1\STATE.md` |
| Кэш/папки F: | `tmp\`, `cache\`, `config\`, `data\`, `extracted\`, `docs\` |
| Репо: доки | `F:\slopai\test 1\dread-delusion-mobile-port\docs\` (`analysis\`, `index\`) |
| Репо: tools | `F:\slopai\test 1\dread-delusion-mobile-port\tools\` |
| Репо: gitignore | `F:\slopai\test 1\dread-delusion-mobile-port\.gitignore` |

### Ожидается в S02

`docs/index/classes.tsv`, `docs/index/assemblies.md` (в ROOT и копия в репо `docs/index/`)

## notes

- `gh` **не авторизован**. `gh auth login` **не запускать** — висит и падает.
- `git push` работает через сохранённый Windows-credential (remote `origin` = `https://github.com/LissChenskie/dread-delusion-mobile-port.git`).
- Для GitHub API — PAT / `GH_TOKEN` через `Invoke-RestMethod`, не через `gh api`.
- `websearch` не работает (пустой ответ). Только `webfetch` к `api.github.com` / `raw.githubusercontent.com`.
- Диск `C:` не трогать. Всё состояние на `F:\slopai\test 1\`.
- Unity / .NET SDK локально не ставить; APK — только GitHub Actions.
- `dump.cs` / `script.json` / `il2cpp.h` **не читать целиком** — только `Select-String` с фильтром или потоковый скрипт в файл.
- IL2CPP не отдаёт тела методов: только сигнатуры, поля, RVA.
- Лимит сессии ≤ 20 вызовов инструментов; при нехватке контекста — сразу обновить этот файл и завершиться.

## last_session

**S01 — bootstrap (завершена).**
Создан `env.ps1` (все TEMP/TMP/XDG/NUGET/DOTNET/PIP/npm пути на `F:`, `GIT_TERMINAL_PROMPT=0`, `GH_PROMPT_DISABLED=1`, телеметрия off, `tools\gh\bin` в PATH).
Записаны `FACTS.md` и `ROADMAP.md`. В репо созданы `docs/`, `docs/analysis/`, `docs/index/`, `tools/` и `.gitignore`.
Документы скопированы в `docs/`, закоммичено и запушено в `main`.

## changelog

| Дата | Сессия | Результат |
|---|---|---|
| 2026-12-08 | S01 | Bootstrap окружения, STATE, ROADMAP, FACTS, скелет репо + .gitignore, push в main |