// PortBuild.AndroidBuild — сборка Android APK для Samsung Galaxy A51 (SM-A515F).
// Вызывается из GitHub Actions (game-ci/unity-builder, customBuildMethod).
// База проекта — AssetRipper-экспорт оригинальной Windows-сборки; портированные игровые
// реализации накладываются из port-overlay. BuildFullApk включает все 26 сцен.
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace PortBuild
{
    public static class AndroidBuild
    {
        // PORT_RELEASE=1 (переменная окружения) или аргумент "-portRelease 1" (его передаёт workflow через customParameters:
        // game-ci/unity-builder не пробрасывает произвольные переменные окружения внутрь docker-контейнера).
        private static bool IsReleaseRequested()
        {
            if (Environment.GetEnvironmentVariable("PORT_RELEASE") == "1")
            {
                return true;
            }
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == "-portRelease" && args[i + 1] == "1")
                {
                    return true;
                }
            }
            return false;
        }

        private const string AndroidIdentifier = "com.lovelyhellplace.dreaddelusionport";
        private const string ApkFileName = "DreadDelusionPort-smoke.apk";

        // AUDIT-023: критичные шаги сборки больше не проглатываются молча. По умолчанию — Error в логе
        // (сборка продолжается, как раньше); PORT_STRICT=1 в CI делает такой сбой фатальным.
        private static bool TextureHasAlpha(Texture t)
        {
            if (t == null)
            {
                return false;
            }
            var imp = AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(t)) as TextureImporter;
            return imp == null || imp.DoesSourceTextureHaveAlpha();
        }

        private static void ReportStepFailure(string step, Exception ex)
        {
            Debug.LogError($"[PortBuild] STEP FAILED: {step}: {ex}");
            if (Environment.GetEnvironmentVariable("PORT_STRICT") == "1")
            {
                throw new Exception($"PORT_STRICT: build step '{step}' failed", ex);
            }
        }

        public static void BuildSmokeApk()
        {
            BuildAndroidApk(ApkFileName);
        }

        // Полная сборка всех 26 сцен и ресурсов текущего Unity-проекта.
        public static void BuildFullApk()
        {
            BuildAndroidApk("DreadDelusionPort-full.apk");
        }

        private static void BuildAndroidApk(string apkFileName)
        {
            // --- PlayerSettings под Android/A51 ---
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, AndroidIdentifier);
            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel34;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            // IL2CPP again: dummy .exe plugin assemblies are gone after UPM migration (M3),
            // entry-assembly failure of run 49010414735 should not reproduce.
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetGraphicsAPIs(
                BuildTarget.Android,
                new[] { GraphicsDeviceType.Vulkan });

            // FPS без изменения картинки.
            // Pre-transform: поворот в ландшафт делает сама игра, а не композитор Android.
            PlayerSettings.vulkanEnablePreTransform = true;
            PlayerSettings.Android.optimizedFramePacing = true;
            PlayerSettings.SetMobileMTRendering(BuildTargetGroup.Android, true);
            PlayerSettings.gcIncremental = true;
            // Medium: повторная проверка после UPM-миграции (OOM был на dummy-сборках).
            PlayerSettings.SetManagedStrippingLevel(
                BuildTargetGroup.Android, ManagedStrippingLevel.Medium);

            // Landscape-lock (игра горизонтальная, A51 — 2400x1080)
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;

            // --- Сцены полного билда: все 26 сцен, PreBoot — точка входа ---
            // В batchmode на свежем проекте AssetDatabase может ещё не видеть сцены
            // (run 48996706684: "is an incorrect path for a scene file") — форсим импорт и поиск.
            // --- Диагностика контейнера: файлы на диске vs AssetDatabase ---
            Debug.Log($"[PortBuild] dataPath={Application.dataPath}");
            try
            {
                var topDirs = Directory.GetDirectories(Application.dataPath);
                Debug.Log($"[PortBuild] Assets subdirs ({topDirs.Length}): " +
                    string.Join(", ", Array.ConvertAll(topDirs, d => Path.GetFileName(d))));
                var scenesDir = Path.Combine(Application.dataPath, "__Scenes");
                Debug.Log($"[PortBuild] __Scenes dir exists: {Directory.Exists(scenesDir)}");
                if (Directory.Exists(scenesDir))
                {
                    var sceneFiles = Directory.GetFiles(scenesDir, "*.unity");
                    Debug.Log($"[PortBuild] .unity files on disk: {sceneFiles.Length} (first: {(sceneFiles.Length > 0 ? Path.GetFileName(sceneFiles[0]) : "none")})");
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[PortBuild] FS diagnostics failed: {ex.Message}");
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            // Полная игра: все 26 сцен в билде (PreBoot первая — точка входа).
            // Регионы подгружаются аддитивно в рантайме proximity-стримером PortBootstrap.
            var desiredScenes = new[]
            {
                "Assets/__Scenes/DelusionPreBoot.unity",
                "Assets/__Scenes/DelusionBoot.unity",
                "Assets/__Scenes/DelusionMain.unity",
                "Assets/__Scenes/DelusionMenu.unity",
                "Assets/__Scenes/DelusionAudio.unity",
                "Assets/__Scenes/DelusionCredits.unity",
                "Assets/__Scenes/DelusionCombatTest.unity",
                "Assets/__Scenes/REGION_Starting.unity",
                "Assets/__Scenes/REGION_Hallowshire.unity",
                "Assets/__Scenes/REGION_Endless.unity",
                "Assets/__Scenes/REGION_Clockwork.unity",
                "Assets/__Scenes/REGION_Underlands.unity",
                "Assets/__Scenes/REGION_Cradle.unity",
                "Assets/__Scenes/REGION_MushroomIsle.unity",
                "Assets/__Scenes/REGION_ObservatoryIsle.unity",
                "Assets/__Scenes/REGION_DemoIsle.unity",
                "Assets/__Scenes/REGION_WikkanIsle.unity",
                "Assets/__Scenes/REGION_MinesHallow.unity",
                "Assets/__Scenes/REGION_MinesEndless.unity",
                "Assets/__Scenes/REGION_PlayerHouse.unity",
                "Assets/__Scenes/REGION_DungeonEmberian.unity",
                "Assets/__Scenes/REGION_DungeonEndless.unity",
                "Assets/__Scenes/REGION_DesertIsland.unity",
                "Assets/__Scenes/REGION_GodWarIsland.unity",
                "Assets/__Scenes/REGION_CreatureIsland.unity",
                "Assets/__Scenes/REGION_TinyIslands.unity",
            };
            foreach (var sp in desiredScenes)
            {
                var sa = AssetDatabase.LoadAssetAtPath<SceneAsset>(sp);
                Debug.Log($"[PortBuild] scene '{sp}' asset = {(sa != null ? "FOUND" : "MISSING")}");
                if (sa == null)
                {
                    throw new Exception($"[PortBuild] required scene not found in AssetDatabase: '{sp}'");
                }
            }
            // Камера/игрок в Main: дамп в лог билда (куда смотрит камера в плеере).
            try
            {
                EditorSceneManager.OpenScene("Assets/__Scenes/DelusionMain.unity", OpenSceneMode.Single);
                foreach (var cam in UnityEngine.Object.FindObjectsOfType<Camera>(true))
                {
                    var path = cam.gameObject.name;
                    var t = cam.transform.parent;
                    while (t != null) { path = t.name + "/" + path; t = t.parent; }
                    Debug.Log($"[PortBuild] CAM path={path} enabled={cam.enabled} active={cam.gameObject.activeInHierarchy} tag={cam.tag} pos={cam.transform.position} clear={cam.clearFlags}");
                }
                foreach (var b in UnityEngine.Object.FindObjectsOfType<Cinemachine.CinemachineBrain>(true))
                {
                    string active = b.ActiveVirtualCamera != null ? b.ActiveVirtualCamera.Name : "null";
                    Debug.Log($"[PortBuild] BRAIN {b.gameObject.name} enabled={b.enabled} activeVcam={active}");
                }
                var pm = UnityEngine.Object.FindObjectOfType<PlayerMove>();
                Debug.Log($"[PortBuild] PlayerMove in Main: {(pm != null ? pm.gameObject.name + " at " + pm.transform.position : "NOT FOUND")}");
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[PortBuild] camera dump failed: {ex.Message}");
            }

            // Центры+радиусы REGION-сцен: открываем аддитивно, меряем суммарные bounds рендереров,
            // пишем Resources/PortRegionCenters.json — рантайм-стример грузит регионы по близости к игроку.
            try
            {
                var items = new System.Text.StringBuilder();
                int itemCount = 0;
                foreach (var sp in desiredScenes)
                {
                    string fileName = Path.GetFileNameWithoutExtension(sp);
                    if (!fileName.StartsWith("REGION_"))
                    {
                        continue;
                    }
                    try
                    {
                        // Main уже открыта Single выше — аддитивно поверх неё.
                        // Центр = медиана центров рендереров, радиус = 90-й перцентиль расстояний:
                        // суммарный bounds раздували одиночные выбросы (r=25495 у CombatTest).
                        var scene = EditorSceneManager.OpenScene(sp, OpenSceneMode.Additive);
                        var centers = new System.Collections.Generic.List<Vector3>();
                        foreach (var r in UnityEngine.Object.FindObjectsOfType<Renderer>(true))
                        {
                            if (r.gameObject.scene != scene)
                            {
                                continue;
                            }
                            centers.Add(r.bounds.center);
                        }
                        if (centers.Count > 0)
                        {
                            var xs = new System.Collections.Generic.List<float>();
                            var ys = new System.Collections.Generic.List<float>();
                            var zs = new System.Collections.Generic.List<float>();
                            foreach (var c in centers) { xs.Add(c.x); ys.Add(c.y); zs.Add(c.z); }
                            xs.Sort(); ys.Sort(); zs.Sort();
                            var med = new Vector3(xs[xs.Count / 2], ys[ys.Count / 2], zs[zs.Count / 2]);
                            var dists = new System.Collections.Generic.List<float>();
                            foreach (var c in centers) dists.Add(Vector3.Distance(c, med));
                            dists.Sort();
                            float radius = dists[Mathf.Min(dists.Count - 1, (int)(dists.Count * 0.9f))];
                            if (itemCount > 0) items.Append(",");
                            items.Append("{\"scene\":\"").Append(fileName).Append("\",\"cx\":")
                                .Append(med.x.ToString("R", System.Globalization.CultureInfo.InvariantCulture))
                                .Append(",\"cy\":").Append(med.y.ToString("R", System.Globalization.CultureInfo.InvariantCulture))
                                .Append(",\"cz\":").Append(med.z.ToString("R", System.Globalization.CultureInfo.InvariantCulture))
                                .Append(",\"r\":").Append(radius.ToString("R", System.Globalization.CultureInfo.InvariantCulture))
                                .Append("}");
                            itemCount++;
                            Debug.Log($"[PortBuild] REGIONCENTER {fileName} center={med} radius={radius:F0} renders={centers.Count}");
                        }
                        EditorSceneManager.CloseScene(scene, true);
                    }
                    catch (Exception exScene)
                    {
                        Debug.LogWarning($"[PortBuild] region center scan failed for {sp}: {exScene.Message}");
                    }
                }
                string resDir = Path.Combine(Application.dataPath, "Resources");
                Directory.CreateDirectory(resDir);
                string jsonPath = Path.Combine(resDir, "PortRegionCenters.json");
                File.WriteAllText(jsonPath, "{\"items\":[" + items + "]}");
                AssetDatabase.ImportAsset("Assets/Resources/PortRegionCenters.json");
                Debug.Log($"[PortBuild] region centers written: {itemCount} -> {jsonPath}");
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[PortBuild] region center scan failed: {ex.Message}");
            }

            // ActiveInputHandler=Both через SerializedObject (API в 2022.3 нет публичного сеттера).
            try
            {
                var psObj = AssetDatabase.LoadMainAssetAtPath("ProjectSettings/ProjectSettings.asset");
                if (psObj != null)
                {
                    var so = new SerializedObject(psObj);
                    var prop = so.FindProperty("activeInputHandler");
                    if (prop != null)
                    {
                        Debug.Log($"[PortBuild] activeInputHandler was {prop.intValue}, setting 2 (Both)");
                        prop.intValue = 2;
                        so.ApplyModifiedProperties();
                    }
                    else
                    {
                        Debug.LogWarning("[PortBuild] activeInputHandler property not found in ProjectSettings");
                    }
                }
            }
            catch (Exception ex)
            {
                ReportStepFailure("activeInputHandler", ex);
            }

            // Шейдеры: dummy-шейдеры AssetRipper'а рендерят мусор (чёрные дыры/маджента).
            // Перенацеливаем материалы на настоящий URP Lit/Unlit, текстуры и цвета переносим.
            try
            {
                var lit = Shader.Find("Universal Render Pipeline/Lit");
                var unlit = Shader.Find("Universal Render Pipeline/Unlit");
                int fixedCount = 0, skipped = 0;
                var psxTexPaths = new System.Collections.Generic.HashSet<string>();
                if (lit != null)
                {
                    foreach (var g in AssetDatabase.FindAssets("t:Material"))
                    {
                        var path = AssetDatabase.GUIDToAssetPath(g);
                        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                        if (mat == null) continue;
                        string shName = mat.shader != null ? mat.shader.name : "";
                        // Скайбоксы: dummy-шейдер неба даёт чёрное небо — меняем на настоящий
                        // одноимённый шейдер движка (Shader.Find находит встроенный/пакетный).
                        if (shName.StartsWith("Skybox/"))
                        {
                            var realSky = FindRealShaderByName(shName);
                            string skyPath = realSky != null ? AssetDatabase.GetAssetPath(realSky) : null;
                            if (realSky != null && realSky != mat.shader && (skyPath == null || !skyPath.StartsWith("Assets/Shader/")))
                            {
                                mat.shader = realSky;
                                EditorUtility.SetDirty(mat);
                                fixedCount++;
                            }
                            else
                            {
                                skipped++;
                            }
                            continue;
                        }
                        if (shName.StartsWith("Universal Render Pipeline/") || shName.StartsWith("Sprites/")
                            || shName.StartsWith("UI/")
                            || shName.StartsWith("TextMeshPro/") || shName.StartsWith("Hidden/"))
                        {
                            skipped++;
                            continue;
                        }
                        // Batch17: PSX-материалы оригинала -> настоящие PortPSX шейдеры
                        // (affine UV + вершинный свет + снаппинг). Остальные: Lit для Lit-оригиналов, Unlit прочим.
                        string shLower = shName.ToLowerInvariant();
                        if (shLower.Contains("depthonly"))
                        {
                            var depthOnly = Shader.Find("PortPSX/DepthOnly");
                            if (depthOnly != null)
                            {
                                mat.shader = depthOnly;
                                EditorUtility.SetDirty(mat);
                                fixedCount++;
                                continue;
                            }
                        }
                        bool isPsx = shLower.Contains("psx") || shLower.Contains("modus");
                        Shader psxTarget = null;
                        bool psxHandled = false;
                        if (isPsx && !shLower.Contains("depthonly") && !shLower.Contains("skybox"))
                        {
                            if (shLower.Contains("add") || shLower.Contains("dodge"))
                            {
                                psxTarget = Shader.Find("PortPSX/Additive");
                            }
                            else if (!shLower.Contains("cutout")
                                && (shLower.Contains("transparent") || shLower.Contains("alphablend")))
                            {
                                psxTarget = Shader.Find("PortPSX/Transparent");
                            }
                            else
                            {
                                psxTarget = Shader.Find("PortPSX/VertexLit");
                            }
                            psxHandled = psxTarget != null;
                            if (!psxHandled)
                            {
                                Debug.LogWarning($"[PortBuild] PSX shader not found for '{shName}', falling back to Unlit");
                            }
                        }
                        var target = psxHandled ? psxTarget
                            : (shName.Contains("Lit") && lit != null) ? lit
                            : (unlit != null ? unlit : lit);
                        Texture mainTex = null;
                        if (mat.HasProperty("_MainTex")) mainTex = mat.GetTexture("_MainTex");
                        if (mainTex == null && mat.HasProperty("_BaseMap")) mainTex = mat.GetTexture("_BaseMap");
                        // Аудит чёрного кадра: у дамми-шейдеров _Color по умолчанию чёрный,
                        // а настоящий цвет оригинала жил в _BaseColor. Порядок: _BaseColor -> _Color,
                        // и почти-чёрный при наличии текстуры трактуем как белый (Unlit множит текстуру на цвет).
                        Color baseColor = Color.white;
                        if (mat.HasProperty("_BaseColor")) baseColor = mat.GetColor("_BaseColor");
                        else if (mat.HasProperty("_Color")) baseColor = mat.GetColor("_Color");
                        if (mainTex != null && baseColor.r + baseColor.g + baseColor.b < 0.03f)
                        {
                            baseColor = Color.white;
                        }
                        float origCutoff = mat.HasProperty("_Cutoff") ? mat.GetFloat("_Cutoff") : 0.5f;
                        int origCull = mat.HasProperty("_Cull") ? mat.GetInt("_Cull") : 2;
                        float origAlphaClip = mat.HasProperty("_AlphaClip") ? mat.GetFloat("_AlphaClip") : 0f;
                        float origAffine = mat.HasProperty("_AffineStrength") ? mat.GetFloat("_AffineStrength") : 5f;
                        float origWobble = mat.HasProperty("_VertexWobble") ? mat.GetFloat("_VertexWobble") : 0f;
                        // Флора карточками: силуэт режется альфой даже у "opaque" psx-материалов
                        // (barkFruitTree и т.п. с _AlphaClip=0 в экспорте выглядели сплошными прямоугольниками).
                        string matLower = mat.name.ToLowerInvariant();
                        bool foliageHeuristic = matLower.Contains("tree") || matLower.Contains("mush")
                            || matLower.Contains("foilage") || matLower.Contains("foliage") || matLower.Contains("fungi")
                            || matLower.Contains("grass") || matLower.Contains("flower") || matLower.Contains("nature")
                            || matLower.Contains("leaf") || matLower.Contains("vine") || matLower.Contains("canopy")
                            || matLower.Contains("plant") || matLower.Contains("bark");
                        // Эвристика по имени материала применяется только если у текстуры реально есть альфа-канал
                        // (иначе «земля» с именем nature/plant не должна получать alpha-clip и дыры).
                        bool wantAlphaClip = origAlphaClip > 0.5f || shLower.Contains("cutout")
                            || (psxHandled && foliageHeuristic && TextureHasAlpha(mainTex));
                        mat.shader = target;
                        // Старые ключевые слова dummy-шейдеров ломают компиляцию Lit (маджента) — чистим.
                        mat.shaderKeywords = System.Array.Empty<string>();
                        if (mainTex != null && mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", mainTex);
                        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", baseColor);
                        if (psxHandled)
                        {
                            // PortPSX шейдеры живут на _MainTex/_Color как оригиналы.
                            if (mainTex != null)
                            {
                                string texPath = AssetDatabase.GetAssetPath(mainTex);
                                if (!string.IsNullOrEmpty(texPath)) psxTexPaths.Add(texPath);
                            }
                            if (mainTex != null && mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", mainTex);
                            if (mat.HasProperty("_Color")) mat.SetColor("_Color", baseColor);
                            if (mat.HasProperty("_NoFog")) mat.SetFloat("_NoFog", shLower.Contains("nofog") ? 1f : 0f);
                            if (mat.HasProperty("_Unlit")) mat.SetFloat("_Unlit", shLower.Contains("unlit") ? 1f : 0f);
                            if (mat.HasProperty("_AffineStrength")) mat.SetFloat("_AffineStrength", origAffine);
                            if (mat.HasProperty("_VertexWobble")) mat.SetFloat("_VertexWobble", origWobble);
                            bool isTransparentTarget = psxTarget.name.Contains("Transparent") || psxTarget.name.Contains("Additive");
                            mat.renderQueue = isTransparentTarget ? 3000 : (wantAlphaClip ? 2450 : 2000);
                        }
                        // AUDIT-006 (частично): переносим cutout/cull, иначе листва и окна рендерятся непрозрачными квадратами.
                        // (Shader.HasProperty в 2022.3 нет — проверяем через материал, шейдер уже заменён.)
                        if (mat.HasProperty("_Cutoff")) mat.SetFloat("_Cutoff", origCutoff);
                        if (mat.HasProperty("_Cull")) mat.SetInt("_Cull", origCull);
                        if (wantAlphaClip)
                        {
                            if (mat.HasProperty("_AlphaClip")) mat.SetFloat("_AlphaClip", 1f);
                            mat.EnableKeyword("_ALPHATEST_ON");
                        }
                        EditorUtility.SetDirty(mat);
                        fixedCount++;
                    }
                    AssetDatabase.SaveAssets();
                }
                Debug.Log($"[PortBuild] materials retargeted to URP: {fixedCount}, skipped: {skipped}");

                // Batch20: PSX-текстуры — point-фильтр без мипов (оригинальный PSX-сэмплинг,
                // убирает плавание/мерцание мипов на земле и воде под углом).
                try
                {
                    int texFixed = 0;
                    foreach (var tp in psxTexPaths)
                    {
                        var imp = AssetImporter.GetAtPath(tp) as TextureImporter;
                        if (imp != null && imp.textureType == TextureImporterType.Default)
                        {
                            if (imp.filterMode != FilterMode.Point || imp.mipmapEnabled)
                            {
                                imp.filterMode = FilterMode.Point;
                                imp.mipmapEnabled = false;
                                imp.SaveAndReimport();
                                texFixed++;
                            }
                        }
                    }
                    Debug.Log($"[PortBuild] PSX textures point/no-mip: {texFixed} of {psxTexPaths.Count}");
                }
                catch (Exception exTex)
                {
                    Debug.LogWarning($"[PortBuild] PSX texture filter pass failed: {exTex.Message}");
                }

                // Аудит чёрного кадра (подтверждено): шейдеры renderer-data оригинала —
                // DummyShaderTextExporter-заглушки AssetRipper (Assets/Shader/*). Финальный
                // CoreBlit URP таким шейдером даёт чёрный экран при живом рендере в RT.
                // Заменяем каждый dummy-шейдер настоящим пакетным по имени шейдера.
                try
                {
                    foreach (var rguid in AssetDatabase.FindAssets("t:UniversalRendererData"))
                    {
                        var rpath = AssetDatabase.GUIDToAssetPath(rguid);
                        var rd = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.UniversalRendererData>(rpath);
                        if (rd == null) continue;
                        var rso = new SerializedObject(rd);
                        var shadersProp = rso.FindProperty("shaders");
                        if (shadersProp == null) continue;
                        int replaced = 0, unresolved = 0;
                        var shaderFields = new[]
                        {
                            "blitPS", "copyDepthPS", "screenSpaceShadowPS", "samplingPS",
                            "stencilDeferredPS", "fallbackErrorPS", "fallbackLoadingPS", "materialErrorPS",
                            "coreBlitPS", "coreBlitColorAndDepthPS", "blitHDROverlay",
                            "cameraMotionVector", "objectMotionVector", "dataDrivenLensFlare",
                            "terrainDetailLitPS", "terrainDetailGrassPS"
                        };
                        foreach (var fieldName in shaderFields)
                        {
                            var fp = shadersProp.FindPropertyRelative(fieldName);
                            if (fp == null)
                            {
                                continue;
                            }
                            var sh = fp.objectReferenceValue as Shader;
                            if (sh == null)
                            {
                                continue;
                            }
                            string ap = AssetDatabase.GetAssetPath(sh);
                            if (ap != null && ap.StartsWith("Assets/Shader/"))
                            {
                                var real = FindRealShaderByName(sh.name);
                                if (real != null && real != sh)
                                {
                                    fp.objectReferenceValue = real;
                                    replaced++;
                                }
                                else
                                {
                                    unresolved++;
                                    Debug.LogWarning($"[PortBuild] renderer shader '{sh.name}' ({ap}) not found in packages");
                                }
                            }
                        }
                        rso.ApplyModifiedProperties();
                        Debug.Log($"[PortBuild] renderer-data {rpath}: dummy shaders replaced={replaced} unresolved={unresolved}");
                    }
                    AssetDatabase.SaveAssets();
                }
                catch (Exception exRd)
                {
                    Debug.LogWarning($"[PortBuild] renderer-data shader replace failed: {exRd.Message}");
                }

                var pipeAsset = AssetDatabase.LoadMainAssetAtPath("Assets/MonoBehaviour/DreadPipeline.asset");
                Debug.Log($"[PortBuild] pipeline asset: {(pipeAsset != null ? pipeAsset.GetType().FullName : "NULL")} lit={(lit != null)} unlit={(unlit != null)}");
                if (pipeAsset != null)
                {
                    var so = new SerializedObject(pipeAsset);
                    var rp = so.FindProperty("m_RenderScale");
                    if (rp != null && rp.floatValue > 0.47f)
                    {
                        rp.floatValue = 0.45f;
                        so.ApplyModifiedProperties();
                        Debug.Log("[PortBuild] URP renderScale set to 0.45 (A51 budget, batch35 perf)");
                    }
                    // AUDIT-024: m_MSAA=0 недопустим (1=None) — значение ассета не трогаем.
                }

                // Аудит чёрного кадра (batch11): renderer-data оригинала ссылается на dummy-шейдеры
                // blit/copyDepth из экспорта AssetRipper — финальный блит URP может быть чёрным.
                // Создаём чистый пайплайн из настоящих пакетных шейдеров; при ошибке — фолбэк на DreadPipeline.
                try
                {
                    var pipeObj = CreateCleanPipeline();
                    if (pipeObj == null)
                    {
                        pipeObj = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.RenderPipelineAsset>("Assets/MonoBehaviour/DreadPipeline.asset");
                        Debug.LogWarning("[PortBuild] clean pipeline creation failed, falling back to DreadPipeline");
                    }
                    Debug.Log($"[PortBuild] DreadPipeline render asset: {(pipeObj != null ? pipeObj.GetType().FullName : "NULL")}");
                    if (pipeObj != null)
                    {
                        GraphicsSettings.defaultRenderPipeline = pipeObj;
                        var qObj2 = AssetDatabase.LoadMainAssetAtPath("ProjectSettings/QualitySettings.asset");
                        if (qObj2 != null)
                        {
                            var qso2 = new SerializedObject(qObj2);
                            var arr2 = qso2.FindProperty("m_QualitySettings");
                            if (arr2 != null)
                            {
                                for (int i = 0; i < arr2.arraySize; i++)
                                {
                                    var rpProp = arr2.GetArrayElementAtIndex(i).FindPropertyRelative("customRenderPipeline");
                                    if (rpProp != null && rpProp.objectReferenceValue == null)
                                    {
                                        rpProp.objectReferenceValue = pipeObj;
                                    }
                                }
                                qso2.ApplyModifiedProperties();
                                Debug.Log("[PortBuild] quality levels customRenderPipeline assigned (all)");
                            }
                        }
                    }
                }
                catch (Exception exPipe)
                {
                    ReportStepFailure("pipeline assign", exPipe);
                }

                // Тени off + mipmaps ×½ на всех уровнях качества (бюджет A51, см. S46).
                int prevLevel = QualitySettings.GetQualityLevel();
                for (int i = 0; i < QualitySettings.names.Length; i++)
                {
                    QualitySettings.SetQualityLevel(i, false);
                    QualitySettings.shadows = ShadowQuality.Disable;
                }
                QualitySettings.SetQualityLevel(prevLevel, true);
                QualitySettings.globalTextureMipmapLimit = 1;
                Debug.Log("[PortBuild] shadows OFF all levels, globalTextureMipmapLimit=1");
            }
            catch (Exception ex)
            {
                ReportStepFailure("material retarget", ex);
            }

            EditorBuildSettings.scenes = System.Array.ConvertAll(
                desiredScenes, p => new EditorBuildSettingsScene(p, true));

            // --- Сборка ---
            var projectRoot = Directory.GetParent(Application.dataPath).FullName;
            var outDir = Path.Combine(projectRoot, "build-output");
            Directory.CreateDirectory(outDir);
            var outPath = Path.Combine(outDir, apkFileName);

            var options = new BuildPlayerOptions
            {
                scenes = desiredScenes,
                locationPathName = outPath,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                // PORT_RELEASE=1 — сборка без Development (без профайлера/скрипт-дебага).
                options = IsReleaseRequested()
                    ? BuildOptions.None
                    : BuildOptions.Development,
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"[PortBuild] result={report.summary.result} size={report.summary.totalSize} errors={report.summary.totalErrors}");
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new Exception($"Android build failed: {report.summary.result}, errors={report.summary.totalErrors}");
            }
            Debug.Log($"[PortBuild] APK written: {outPath}");
        }

        // Shader.Find по hidden-шейдерам URP в редакторе часто возвращает null —
        // ищем настоящий пакетный ассет по токену имени и сверяем точное имя шейдера.
        private static Shader FindRealShaderByName(string shaderName)
        {
            var byFind = Shader.Find(shaderName);
            // Shader.Find может вернуть сам dummy-ассет; проверяем путь ниже при необходимости.
            string token = shaderName;
            int slash = shaderName.LastIndexOf('/');
            if (slash >= 0 && slash + 1 < shaderName.Length)
            {
                token = shaderName.Substring(slash + 1);
            }
            foreach (var candGuid in AssetDatabase.FindAssets(token + " t:Shader"))
            {
                string candPath = AssetDatabase.GUIDToAssetPath(candGuid);
                if (candPath == null || candPath.StartsWith("Assets/Shader/"))
                {
                    continue;
                }
                var cand = AssetDatabase.LoadAssetAtPath<Shader>(candPath);
                if (cand != null && cand.name == shaderName)
                {
                    return cand;
                }
            }
            return byFind;
        }

        // Чистый URP-пайплайн из пакетных шейдеров (без dummy-шейдеров экспорта).
        private static UnityEngine.Rendering.RenderPipelineAsset CreateCleanPipeline()
        {
            try
            {
                string dir = Path.Combine(Application.dataPath, "PortBuild");
                Directory.CreateDirectory(dir);
                string rendererPath = "Assets/PortBuild/PortRenderer.asset";
                string pipelinePath = "Assets/PortBuild/PortPipeline.asset";
                // Рендерер тоже клонируем из оригинала (postProcessData и пр. поля не null),
                // шейдеры заменяем ниже, фичи чистим.
                var rendererData = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.UniversalRendererData>(rendererPath);
                if (rendererData == null)
                {
                    if (!AssetDatabase.CopyAsset("Assets/MonoBehaviour/DreadPipeline_Renderer.asset", rendererPath))
                    {
                        Debug.LogWarning("[PortBuild] clean pipeline: CopyAsset DreadPipeline_Renderer failed");
                        return null;
                    }
                    AssetDatabase.ImportAsset(rendererPath);
                    rendererData = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.UniversalRendererData>(rendererPath);
                }
                // Batch15: НЕ CreateInstance с нуля — у чистого ассета null-поля (global settings и др.)
                // дают NRE в SetupPerFrameShaderConstants каждый кадр (batch13-лог: 1802 за сессию).
                // Клонируем оригинальный DreadPipeline целиком, подменяем только renderer-data.
                var pipe = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>(pipelinePath);
                if (pipe == null)
                {
                    if (!AssetDatabase.CopyAsset("Assets/MonoBehaviour/DreadPipeline.asset", pipelinePath))
                    {
                        Debug.LogWarning("[PortBuild] clean pipeline: CopyAsset DreadPipeline failed");
                        return null;
                    }
                    AssetDatabase.ImportAsset(pipelinePath);
                    pipe = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>(pipelinePath);
                }
                if (rendererData == null || pipe == null)
                {
                    Debug.LogWarning("[PortBuild] clean pipeline: asset creation returned null");
                    return null;
                }
                // Явно назначаем пакетные шейдеры рендерера (поля shaders.* из оригинального renderer-data).
                var rso = new SerializedObject(rendererData);
                var shadersProp = rso.FindProperty("shaders");
                if (shadersProp != null)
                {
                    var map = new[]
                    {
                        Tuple.Create("blitPS", "Hidden/Universal Render Pipeline/Blit"),
                        Tuple.Create("copyDepthPS", "Hidden/Universal Render Pipeline/CopyDepth"),
                        Tuple.Create("samplingPS", "Hidden/Universal Render Pipeline/Sampling"),
                        Tuple.Create("stencilDeferredPS", "Hidden/Universal Render Pipeline/StencilDeferred"),
                        Tuple.Create("fallbackErrorPS", "Hidden/Universal Render Pipeline/FallbackError"),
                        Tuple.Create("fallbackLoadingPS", "Hidden/Universal Render Pipeline/FallbackLoading"),
                        Tuple.Create("materialErrorPS", "Hidden/Universal Render Pipeline/MaterialError"),
                        Tuple.Create("coreBlitPS", "Hidden/Universal/CoreBlit"),
                        Tuple.Create("coreBlitColorAndDepthPS", "Hidden/Universal/CoreBlitColorAndDepth"),
                        Tuple.Create("blitHDROverlay", "Hidden/Universal/BlitHDROverlay"),
                        Tuple.Create("cameraMotionVector", "Hidden/Universal Render Pipeline/CameraMotionVectors"),
                        Tuple.Create("objectMotionVector", "Hidden/Universal Render Pipeline/ObjectMotionVectors"),
                        Tuple.Create("dataDrivenLensFlare", "Hidden/Universal Render Pipeline/LensFlareDataDriven")
                    };
                    foreach (var pair in map)
                    {
                        var fp = shadersProp.FindPropertyRelative(pair.Item1);
                        var sh = FindRealShaderByName(pair.Item2);
                        if (fp != null && sh != null)
                        {
                            fp.objectReferenceValue = sh;
                        }
                        else
                        {
                            Debug.LogWarning($"[PortBuild] clean renderer shader {pair.Item1} not found by name '{pair.Item2}'");
                        }
                    }
                    rso.ApplyModifiedProperties();
                    // Чистим фичи клона (RetroRenderFeature оригинала — dummy, не нужен).
                    var feats = rso.FindProperty("m_RendererFeatures");
                    if (feats != null)
                    {
                        feats.arraySize = 0;
                    }
                    rso.ApplyModifiedProperties();
                    // Guard: критические шейдеры блита должны быть назначены, иначе чистый
                    // пайплайн даст чёрный экран хуже оригинала — фолбэк на DreadPipeline.
                    foreach (var critical in new[] { "blitPS", "coreBlitPS", "copyDepthPS" })
                    {
                        var fp2 = shadersProp.FindPropertyRelative(critical);
                        if (fp2 == null || fp2.objectReferenceValue == null)
                        {
                            Debug.LogWarning($"[PortBuild] clean pipeline aborted: critical shader '{critical}' unresolved");
                            return null;
                        }
                    }
                }
                var so = new SerializedObject(pipe);
                var list = so.FindProperty("m_RendererDataList");
                if (list != null)
                {
                    list.arraySize = 1;
                    list.GetArrayElementAtIndex(0).objectReferenceValue = rendererData;
                }
                var defIdx = so.FindProperty("m_DefaultRendererIndex");
                if (defIdx != null) defIdx.intValue = 0;
                var rs = so.FindProperty("m_RenderScale");
                if (rs != null) rs.floatValue = 0.45f;
                var batcher = so.FindProperty("m_UseSRPBatcher");
                if (batcher != null) batcher.boolValue = true;
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(pipe);
                EditorUtility.SetDirty(rendererData);
                AssetDatabase.SaveAssets();
                Debug.Log("[PortBuild] clean pipeline created: Assets/PortBuild/PortPipeline.asset");
                return pipe;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[PortBuild] clean pipeline creation failed: {ex.Message}");
                return null;
            }
        }
    }
}
