# Декомпилированные дампы кода

Полный Cpp2IL ISIL + дизассемблер дамп оригинального `GameAssembly.dll`
(Dread Delusion, PC / Unity 2022.3.60f1) лежит в релизе репозитория:

**[decompiled-dump-2026-12-16](https://github.com/LissChenskie/dread-delusion-mobile-port/releases/tag/decompiled-dump-2026-12-16)**
(`decompiled-isil-2026-12-16.zip`, ~40 МБ, 8297 файлов)

Внутри: `cpp2il_isil/IsilDump/<Assembly>/<Type>.txt` — по файлу на тип,
внутри по методам: дизассемблер (x86-64) + ISIL-представление.
`Assembly-CSharp` — 743 файла игровой логики; остальные сборки — Unity/TSI движок.

Это источник правды, по которому переписаны тела в `port-overlay/Assets/Scripts/Assembly-CSharp`
(батчи 120–274): каждый метод сверяется с ISIL соответствующего типа здесь.
