# S52 — AssetRipper-спайк (P0): полный экспорт проекта, вердикт по пути порта

Дата: 2026-12-12. Инструмент: AssetRipper 2.0.0 (win-x64, SHA256 сверен) на F:, headless HTTP API.
Вход: `F:\SteamLibrary\steamapps\common\Dread Delusion\windows_content` (Unity 2022.3.60f1, IL2CPP, metadata 31.1).
Настройки: ScriptContentLevel=Level3, дефолты остальные (Audio Default→OGG, Image PNG, Shader Dummy).

## Результат экспорта (успех)

- Загрузка игры: 1.3 мин (Cpp2IL внутри AssetRipper: metadata 31.1, binary codereg/metareg найдены, 87 916 методов).
- Экспорт UnityProject: 3 мин. Итог в `F:\slopai\test 1\exported-project\ExportedProject\`:
  **49 960 файлов, 2.85 GB**. ProjectVersion экспорта = 2022.3.60f1 (совпал с оригиналом).
- Сцены настоящие: 26 шт в Assets/__Scenes (крупнейшие yaml: REGION_Clockwork 180 MB, DelusionMain 178 MB).
- Ассеты разложены AssetRipper-классификацией: Mesh, Texture2D (981 PNG), AudioClip (527 OGG), AnimationClip (960 .anim),
  Material 617, Shader 105 (dummy), Prefab 80, NavMeshData, VideoClip .webm, Font (.ttf ×5).
- Скрипты: 606 .cs в Assets/Scripts/Assembly-CSharp + 61 .cs Assembly-CSharp-firstpass в Assets/Plugins/Assembly-CSharp-firstpass.
- URP: ассеты DreadPipeline.asset + DreadPipeline_Renderer.asset + UniversalRenderPipelineGlobalSettings экспортированы,
  GraphicsSettings ссылается корректно. Сторонние сборки (Cinemachine/URP/InputSystem/TMP/Timeline/XNode/Burst…) лежат
  dummy-DLL плагинами в Assets/Plugins (Hybrid ScriptExportMode) — это рабочая конфигурация спайка №1.
- Нативных x86_64 плагинов в экспорте НЕТ (steam_api64 не экспортируется). Facepunch.Steamworks.Win64.dll присутствует
  плагином, но ни один игровой скрипт его не использует (0 ссылок Steamworks/Facepunch в Assembly-CSharp) → **удалён из CI-базы**.

## Вердикт по скриптам (ограничение зафиксировано)

Тела методов пустые: DelusionSteam.cs — 3 пустых метода; PlayerLook.cs — все методы пустые (поля/enum/итератор-скаффолды на месте).
Level3 в бесплатной редакции = сигнатуры+поля из Cpp2IL-модели, декомпиляции тел для IL2CPP нет.
Вывод: логику придётся переписывать вручную по классам (сигнатуры/поля/сериализованные данные сохранены полностью,
анализы S03–S16 описывают подсистемы). Для точечной сверки сложных методов — Cpp2IL ISIL / Ghidra по RVA из script.json.

## CI-упаковка

- Рабочая копия проекта: `F:\slopai\test 1\port-project\` (копия ExportedProject минус Facepunch.dll).
- Zip для GitHub Release: `F:\slopai\test 1\release-parts\port-project.zip` — **738 MB**, одним файлом < лимита 2 GB.
  Сцены >100 MB в git не влезут, поэтому база едет Release-артефактом приватного репо, а не коммитом.
- Правки поверх базы — `port-overlay/` в git (ADR: workflow накладывает overlay на распакованый проект перед сборкой).
  Текущий overlay: Assets/Editor/PortBuild/AndroidBuild.cs (параметры A51: ARM64/IL2CPP/GLES3/min24/target34/landscape,
  smoke-сцена только DelusionPreBoot, stripping Medium) + Assets/link.xml.
- Workflow `.github/workflows/android.yml`: checkout → gh release download port-assets-v1 →
  unzip → overlay → game-ci/unity-builder@v4 (2022.3.60f1, Android, customBuildMethod) → artifact APK.
  Запуск только вручную (workflow_dispatch), чтобы не падать красным до ручной настройки владельца.

## Дальше

1. Владелец выполняет docs/CI-SETUP.md (приватный репо, Release port-assets-v1, секреты UNITY_*).
2. Run workflow → разбираем ошибки компиляции/import по логам (ожидаемы: dummy-DLL API расхождения, URP dummy pipeline).
3. Миграция плагинов→UPM пакеты (GUID-ремэп сценами) — отдельной сессией после smoke-APK.
4. Переписывание логики слоями по анализам S03–S16: boot/save/input/player → вертикальный срез одного региона.
