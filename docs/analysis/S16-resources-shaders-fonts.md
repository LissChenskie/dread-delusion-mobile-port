# S16 - resources.assets + unity default resources: shрифты / TMP / шейдеры / аудио

**Дата:** 2026-12-10  **Инструмент:** UnityPy 1.25.4 (tools/venv-unitypy)
**Скрипты:** tmp/S16_analyze_resources.py, tmp/S16_detail.py
**Вывод:** tmp/S16-resources-analysis.txt, tmp/S16-detail.txt

---

## 1. Инвентарь файлов (DATA = Dread Delusion_Data)

| Файл | Размер | Что это |
|---|---|---|
| resources.assets | 7 637 040 B (7.6 MB) | UI-преефы, TMP-шрифты/материалы, текстуры, 43 TextAsset (диалоги/локализация), аудио-ссылки, Mixer |
| resources.assets.resS | 1 406 384 B | raw-stream данные для resources.assets |
| resources.resource | **158 882 496 B (158 MB)** | **FMOD Sound Bank FSB5** - всё игровое аудио (магия 46 53 42 35 = "FSB5") |
| globalgamemanagers.assets | 837 716 B | 2277 MonoScript + 36 шейдеров (URP/builtin) + 47 текстур (лайтмапы) + Sprites-Default |
| globalgamemanagers.assets.resS | 2 903 568 B | raw-stream для globalgamemanagers.assets |

> Отдельных unity default resources / unity_builtin_extra НЕТ - дефолтные шейдеры/материалы встроены в globalgamemanagers.assets (36 Shader, Sprites-Default).

---

## 2. resources.assets - 1832 объекта

| Тип | Кол-во | Примечание |
|---|---|---|
| MonoBehaviour | 758 | UI/скрипты (кастомная сериализация, read err - норма) |
| GameObject | 348 | UI-преефы (Content, Float, Sliding Area...) |
| RectTransform | 348 | раскладка UI |
| CanvasRenderer | 223 | отрисовка UI |
| TextAsset | 43 | **диалоги + локализация** (см. раздел 5) |
| AudioMixerGroupController | 35 | группы микшера (PAttacks, Biome Ambs, HallowSewer, Environmental, Containers...) |
| AudioClip | 26 | музыка (ссылки; реальные данные в FSB5-банке) |
| Texture2D | 17 | UI-маски + SDF-атласы шрифтов |
| Material | 12 | TMP-материалы шрифтов |
| Sprite | 6 | UIMask, White1px, UIFoldoutClosed/Opened, UICheckMark, UIElement8px |
| Font | 5 | 3 SDF (TMP) + 2 bitmap (см. раздел 3) |
| Shader | 4 | TMP-шейдеры |
| AudioMixerSnapshotController | 3 | Main Menu / Music Override / Default Mixer |
| Canvas | 2 | |
| MonoScript | 1 | DelusionInputAsset |
| AudioMixerController | 1 | MainAudioMixer |
---

## 3. РЁСЂРёС„С‚С‹ (5 С€С‚, РІСЃРµ bitmap/SDF, РЅРµ TTF)

| РЁСЂРёС„С‚ | RenderingMode | РќР°Р·РЅР°С‡РµРЅРёРµ |
|---|---|---|
| alagard_by_pix3m-d6awiwp | 2 (SDF) | РѕСЃРЅРѕРІРЅРѕР№ UI-С€СЂРёС„С‚ (TMP) |
| _bitmap_font____romulus_by_pix3m-d6aokem | 2 (SDF) | Secondary/РґРёР°Р»РѕРіРё (TMP) |
| PerfectDOSVGA437 | 2 (SDF) | DOS/VGA-СЌСЃС‚РµС‚РёРєР°, Р·Р°РіРѕР»РѕРІРєРё |
| Symbola | 0 (Hinted) | СЃРёСЃС‚РµРјРЅС‹Р№ fallback |
| LiberationSans | 0 (Hinted) | default Unity |

**Р’С‹РІРѕРґ:** 3 РѕСЃРЅРѕРІРЅС‹С… С€СЂРёС„С‚Р° вЂ” SDF-Р°С‚Р»Р°СЃС‹, СЂР°Р·РјРµСЂ 16, РІСЃРµ РёР· pix3m (Р±РµСЃРїР»Р°С‚РЅС‹Рµ). РќР° Android SDF СЂР°Р±РѕС‚Р°РµС‚ С‡РµСЂРµР· TMP shaders вЂ” РЅРµ С‚СЂРµР±СѓРµС‚ РёР·РјРµРЅРµРЅРёР№, РєСЂРѕРјРµ РїСЂРѕРІРµСЂРєРё Material.

---

## 4. РўРµРєСЃС‚СѓСЂС‹ (17 РІ resources + 47 РІ ggm)

Р’ resources.assets (UI):
- UIMask, White1px вЂ” СЃР»СѓР¶РµР±РЅС‹Рµ 1px
- Font Texture x3 вЂ” SDF-Р°С‚Р»Р°СЃС‹ С€СЂРёС„С‚РѕРІ (РїРѕ 1 РЅР° С€СЂРёС„С‚)
- UIFoldoutClosed/Opened, UICheckMark, UIElement8px вЂ” РёРєРѕРЅРєРё UI

Р’ globalgamemanagers.assets: 47 С‚РµРєСЃС‚СѓСЂ (Р»Р°Р№С‚РјР°РїС‹/skybox вЂ” СЃРј. S15).

**Р’С‹РІРѕРґ:** SDF-Р°С‚Р»Р°СЃС‹ РјРѕР¶РЅРѕ СѓРјРµРЅСЊС€РёС‚СЊ (16в†’12/14px) РґР»СЏ СЌРєРѕРЅРѕРјРёРё РїР°РјСЏС‚Рё вЂ” РєРѕСЃРјРµС‚РёРєР°, РЅРµ Р±Р»РѕРєРµСЂ.

---

## 5. TextAssets (43 С€С‚) вЂ” РґРёР°Р»РѕРіРё Рё Р»РѕРєР°Р»РёР·Р°С†РёСЏ

РџСЂРёРјРµСЂС‹: generalData_AllLanguages, Dialogue_Endless_Mines, Dialogue_MainQuest, DebugDialogue, Test_Witch.
JSON/С‚Р°Р±Р»РёС‡РЅС‹Рµ РґР°РЅРЅС‹Рµ РґРёР°Р»РѕРіРѕРІ Рё Р»РѕРєР°Р»РёР·Р°С†РёРё.
**Р’С‹РІРѕРґ:** РЅРµ С‚СЂРµР±СѓСЋС‚ РѕРїС‚РёРјРёР·Р°С†РёРё; РјРѕР¶РЅРѕ РІС‹РЅРµСЃС‚Рё РІ Addressable РґР»СЏ СЃС‚СЂРёРјРёРЅРіР°.

---

## 6. РђСѓРґРёРѕ: FMOD FSB5 (158 MB!)

- resources.resource = **FSB5** Р±Р°РЅРє, 158 MB вЂ” РІСЃРµ РёРіСЂРѕРІС‹Рµ Р·РІСѓРєРё/РјСѓР·С‹РєР°
- 26 AudioClip РІ resources.assets вЂ” РјРµС‚Р°РґР°РЅРЅС‹Рµ/СЃСЃС‹Р»РєРё
- 35 AudioMixerGroupController + 1 Mixer + 3 SnapshotController
- Р“СЂСѓРїРїС‹: PAttacks, Biome Ambs, HallowSewer, Environmental, Containers...

**Р’С‹РІРѕРґ РґР»СЏ S12 (Р°СѓРґРёРѕ):**
1. FMOD РЅР° Android вЂ” С‡РµСЂРµР· libfmod.so (FMOD Ex/Studio Mobile)
2. 158 MB FSB5 вЂ” РіР»Р°РІРЅС‹Р№ РєР°РЅРґРёРґР°С‚ РЅР° СЃР¶Р°С‚РёРµ (PCMв†’Vorbis/Opus)
3. РќР° 4GB RAM: FMOD Studio СЃ compressed audio РїСЂРµРґРїРѕС‡С‚РёС‚РµР»СЊРЅРµРµ FMOD Ex PCM
4. РџСЂРѕРІРµСЂРёС‚СЊ РІРµСЂСЃРёСЋ FMOD (Ex vs Studio) вЂ” РІР»РёСЏРµС‚ РЅР° РёРЅС‚РµРіСЂР°С†РёСЋ

---

## 7. РЁРµР№РґРµСЂС‹ (4 РІ resources + 36 РІ ggm)

resources.assets: 4 Shader вЂ” TMP-С€РµР№РґРµСЂС‹ (SDF UI).
globalgamemanagers.assets: 36 Shader вЂ” URP + builtin РґРµС„РѕР»С‚С‹ (РІРєР»СЋС‡Р°СЏ Sprites-Default).

**Р’С‹РІРѕРґ:** РёРіСЂР° РёСЃРїРѕР»СЊР·СѓРµС‚ URP (URP-С€РµР№РґРµСЂС‹ РІ ggm). Р”Р»СЏ Mali-G72 MP3:
- РџСЂРѕРІРµСЂРёС‚СЊ, С‡С‚Рѕ URP renderer РёСЃРїРѕР»СЊР·СѓРµС‚ forward+ РёР»Рё simple (РЅРµ deferred)
- TMP SDF-С€РµР№РґРµСЂС‹ СЃС‚Р°РЅРґР°СЂС‚РЅС‹Рµ, СЂР°Р±РѕС‚Р°СЋС‚ РЅР° GLES3/Vulkan
- РћС‚РґРµР»СЊРЅС‹Рµ unity_builtin_extra РЅРµС‚ вЂ” РІСЃС‘ РІ ggm

---

## 8. РњР°С‚РµСЂРёР°Р»С‹ (12 РІ resources)

TMP-РјР°С‚РµСЂРёР°Р»С‹ С€СЂРёС„С‚РѕРІ:
- Symbola Atlas Material (в†’ PP...shader)
- 2x "Font Texture ... Material" вЂ” РґР»СЏ SDF-С€СЂРёС„С‚РѕРІ
- РћСЃС‚Р°Р»СЊРЅС‹Рµ вЂ” UI-РјР°С‚РµСЂРёР°Р»С‹

**Р’С‹РІРѕРґ:** РјР°С‚РµСЂРёР°Р»С‹ СЃС‚Р°РЅРґР°СЂС‚РЅС‹Рµ TMP; РїСЂРѕРІРµСЂРёС‚СЊ m_SortMode/queue РґР»СЏ Z-fighting РїСЂРё РЅР°Р»РѕР¶РµРЅРёРё UI (Mobile: renderQueues).

---

## 9. РС‚РѕРіРѕРІС‹Р№ С‡РµРєР»РёСЃС‚ РґР»СЏ РјРѕР±РёР»СЊРЅРѕР№ РІРµСЂСЃРёРё

| Р§С‚Рѕ | Р”РµР№СЃС‚РІРёРµ | РџСЂРёРѕСЂРёС‚РµС‚ |
|---|---|---|
| FSB5 158 MB Р°СѓРґРёРѕ | РџРµСЂРµСѓРїР°РєРѕРІР°С‚СЊ РІ compressed (opus/vorbis) | Р’С‹СЃРѕРєРёР№ |
| FMOD Exв†’Studio | Р•СЃР»Рё Ex вЂ” РјРёРіСЂРёСЂРѕРІР°С‚СЊ РёР»Рё РІР·СЏС‚СЊ Mobile-Р»РёРЅСѓ | РЎСЂРµРґРЅРёР№ |
| SDF-Р°С‚Р»Р°СЃС‹ 16px | РЈРјРµРЅСЊС€РёС‚СЊ РґРѕ 12вЂ“14px (РѕРїС†.) | РќРёР·РєРёР№ |
| TextAssets 43 | Addressable-СЃС‚СЂРёРјРёРЅРі (РѕРїС†.) | РќРёР·РєРёР№ |
| URP С€РµР№РґРµСЂС‹ | РџСЂРѕРІРµСЂРёС‚СЊ renderer (forward vs deferred) | Р’С‹СЃРѕРєРёР№ |
| TMP РјР°С‚РµСЂРёР°Р»С‹ | SortMode РґР»СЏ РЅР°Р»РѕР¶РµРЅРёСЏ UI | РќРёР·РєРёР№ |
