// Диагностика сцены Starting: поиск MonoBehaviour с битыми string-полями
// (run 49022858010: аллокация 1970302538B при десериализации строки -> OOM в 32-битном Mono-плеере).
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace PortBuild
{
    public static class SceneDiagnostics
    {
        private static string GetPath(Transform t)
        {
            var parts = new List<string>();
            while (t != null)
            {
                parts.Add(t.name);
                t = t.parent;
            }
            parts.Reverse();
            return string.Join("/", parts);
        }

        public static void ScanStartingScene()
        {
            var scenePath = "Assets/__Scenes/REGION_Starting.unity";
            Debug.Log("[Diag] opening " + scenePath);
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            Debug.Log($"[Diag] opened roots={scene.rootCount} name={scene.name}");

            int total = 0, missing = 0, huge = 0;
            var missingExamples = new List<string>();

            foreach (var root in scene.GetRootGameObjects())
            {
                var comps = root.GetComponentsInChildren<Component>(true);
                foreach (var c in comps)
                {
                    if (c == null)
                    {
                        missing++;
                        if (missingExamples.Count < 15)
                            missingExamples.Add("[null component] on " + GetPath(root.transform));
                        continue;
                    }
                    var mb = c as MonoBehaviour;
                    if (mb == null) continue;
                    total++;

                    var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
                    foreach (var f in mb.GetType().GetFields(flags))
                    {
                        if (f.FieldType != typeof(string)) continue;
                        string v;
                        try { v = (string)f.GetValue(mb); }
                        catch (Exception ex)
                        {
                            Debug.LogWarning($"[Diag] field read threw: {mb.GetType().FullName}.{f.Name} on {GetPath(mb.transform)}: {ex.Message}");
                            continue;
                        }
                        if (v != null && v.Length > 100000)
                        {
                            huge++;
                            Debug.LogWarning($"[Diag] HUGE STRING len={v.Length} type={mb.GetType().FullName} field={f.Name} go={GetPath(mb.transform)}");
                        }
                    }
                }
            }

            Debug.Log($"[Diag] SUMMARY totalMono={total} missingComponents={missing} hugeStrings={huge}");
            foreach (var s in missingExamples) Debug.LogWarning("[Diag] missing: " + s);
            Debug.Log("[Diag] done");
        }

        public static void ScanAllAssets()
        {
            var guids = AssetDatabase.FindAssets("t:MonoBehaviour t:ScriptableObject");
            Debug.Log($"[DiagAll] assets to scan: {guids.Length}");
            int huge = 0, loaded = 0, nulls = 0;
            var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var obj = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(path);
                if (obj == null) { nulls++; continue; }
                loaded++;
                foreach (var f in obj.GetType().GetFields(flags))
                {
                    if (f.FieldType != typeof(string)) continue;
                    string v;
                    try { v = (string)f.GetValue(obj); }
                    catch (Exception ex)
                    {
                        Debug.LogWarning($"[DiagAll] field read threw: {obj.GetType().FullName}.{f.Name} asset={path}: {ex.Message}");
                        continue;
                    }
                    if (v != null && v.Length > 100000)
                    {
                        huge++;
                        Debug.LogWarning($"[DiagAll] HUGE STRING len={v.Length} type={obj.GetType().FullName} field={f.Name} asset={path}");
                    }
                }
            }
            Debug.Log($"[DiagAll] SUMMARY loaded={loaded} nulls={nulls} hugeStrings={huge}");
            Debug.Log("[DiagAll] done");
        }
    }
}
