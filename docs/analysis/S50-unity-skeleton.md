# S50 — Unity-скелет проекта (Packages/manifest.json)

**Статус:** выполнено.
**Цель:** создать каркас Unity-проекта для порта Dread Delusion (мобильный, Android):
Packages/manifest.json с полным набором пакетов, соответствующий версии движка
2022.3.60f1 (FACTS.md).

## Расположение

```
dread-delusion-mobile-port/
├── unity-project/                  <- корень Unity-проекта
│   ├── ProjectSettings/
│   │   └── ProjectVersion.txt      <- m_EditorVersion: 2022.3.60f1
│   ├── Packages/
│   │   └── manifest.json           <- все зависимости
│   └── Assets/
│       └── .gitkeep
└── docs/analysis/S50-unity-skeleton.md   <- этот файл
```

`unity-project/` — корень, который открывается в Unity Hub. Игровые ассеты
(текстуры, меш, звук) не коммитятся (см. .gitignore: `*.assets`, `*.resS`, `level*`).

## Manifest — обоснование

### Движок и рендер
- **Unity 2022.3.60f1** (LTS) — зафиксирована в FACTS.md и в ProjectVersion.txt.
- **com.unity.render-pipelines.universal 14.0.13** — URP 14.x это линия 2022.3 LTS.
  В игре присутствует `Unity.RenderPipelines.Universal.Runtime.dll` (559 типов,
  image #6) и `Unity.RenderPipelines.Core.Runtime.dll` (501, image #11).
- **com.unity.postprocessing 3.4.0** — в игре есть `Unity.Postprocessing.Runtime.dll`
  (140 типов, image #18). URP не заменяет legacy PostProcessing v2 напрямую, поэтому
  пакет включён; в S51/шейдерном этапе решим, конвертировать ли эффекты в URP Volume
  или оставить legacy (см. S46-шейдер-план).

### Ввод
- **com.unity.inputsystem 1.8.2** — игра использует `Unity.InputSystem.dll`
  (631 тип, image #3). com.unity.inputsystem.forui — интеграция с uGUI.

### UI и графика
- **com.unity.textmeshpro 3.2.9-pre.2** — `Unity.TextMeshPro.dll` (172 типа,
  image #12); версия — та же, что входит в 2022.3.60f1.
- **com.unity.2d.pixel-perfect 1.0.1** — пиксель-арт игра; в dump присутствует
  `PixelPerfectCamera`-путь (image-модуль UI).

### Камера/анимация
- **com.unity.cinemachine 2.9.7** — `Cinemachine.dll` (244 типа, image #13).
  Cinemachine 2.x — последняя ветка для 2022.3 LTS (3.x требует 2023+/Unity 6).
- **com.unity.timeline 1.8.2** — зависимость Cinemachine/анимации катсцен.

### JNPC / квесты (XNode)
- **com.github.siccity.xnode 1.8.0** (git: `https://github.com/Siccity/XNode.git#1.8.0`) —
  в игре XNode.dll с 32 типами (Node, NodeEnumAttribute, NodeGraph и т.д.,
  строки dump.cs 574976+). Официальный репозиторий Siccity/XNode, тег 1.8.0
  проверен через GitHub API. Package-имя: `com.github.siccity.xnode`.

### Математика/компиляция
- **com.unity.mathematics 1.2.6** — `Unity.Mathematics.dll` (99 типов, image #7).
- **com.unity.burst 1.8.12** — `Unity.Burst.dll` (83 типа, image #14).
  В Android-сборке лишний `lib_burst_generated` вырезается (FACTS.md),
  сам пакет остаётся для Burst-compiled игровых систем.

### Модули UnityEngine (com.unity.modules.*)
Включены модули, присутствующие/требуемые игрой: ai, androidjni, animation,
assetbundle, audio, director, imageconversion, imgui, jsonserialize, particlesystem,
physics2d, physics, screenrecording, terrain, textcoretextengine, textrendering, tilemap,
ui, unityanalytics, unitywebrequest(+assetbundle/audio/texture/www), unitywrappers,
video, vr, xml. Исключены: steamworks (вырезан по FACTS.md), XBL/GDK
(Unity.Microsoft.GDK — исключён), cloth (нет в dump).

## Зависимости от прошлых задач
- S46 (шейдер-план URP) — URP-версия выбрана по его выводам.
- S15 (реконструкция ProjectSettings) — список модулей и версий совпадает.

## Что дальше
- **S51:** ProjectSettings (Player Settings: ARM64, IL2CPP, stripping High,
  target SDK/API 33+, ASTC 6x6) + EditorBuildSettings с 26 сценой (по FACTS.md).
- Игровые ассеты подтягиваются из дамп-инвентаря отдельным шагом (не в git).
