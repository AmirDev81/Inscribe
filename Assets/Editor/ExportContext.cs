using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Inscribe.Editor
{
    public static class ExportContext
    {
        // Folders to skip (third-party code)
        static readonly string[] Skip = { "/Plugins/", "/ThirdParty/", "/TextMesh Pro/" };

        [MenuItem("Tools/Export Project Context")]
        public static void Export()
        {
            var sb = new StringBuilder();
            var pipeline = GraphicsSettings.currentRenderPipeline;
            sb.AppendLine("# Unity " + Application.unityVersion);
            sb.AppendLine("# Render pipeline: " + (pipeline ? pipeline.name : "Built-in"));
            sb.AppendLine();

            var scene = SceneManager.GetActiveScene();
            sb.AppendLine("# SCENE TREE: " + scene.name);
            foreach (var go in scene.GetRootGameObjects())
                Walk(go.transform, 0, sb);
            sb.AppendLine();

            sb.AppendLine("# SCRIPTS");
            foreach (var file in Directory.GetFiles("Assets", "*.cs", SearchOption.AllDirectories))
            {
                var path = file.Replace('\\', '/');
                if (path.EndsWith("ExportContext.cs")) continue;
                if (ShouldSkip(path)) continue;
                sb.AppendLine("=== " + path + " ===");
                sb.AppendLine(File.ReadAllText(file));
            }

            var outPath = Path.GetFullPath("ProjectContext.txt");
            File.WriteAllText(outPath, sb.ToString());
            Debug.Log("Exported to " + outPath);
            EditorUtility.RevealInFinder(outPath);
        }

        static bool ShouldSkip(string path)
        {
            foreach (var s in Skip)
                if (path.Contains(s)) return true;
            return false;
        }

        static void Walk(Transform t, int depth, StringBuilder sb)
        {
            sb.Append(' ', depth * 2).Append(t.name);
            if (!t.gameObject.activeSelf) sb.Append(" (inactive)");
            var comps = new List<string>();
            foreach (var c in t.GetComponents<Component>())
                if (c != null && !(c is Transform)) comps.Add(c.GetType().Name);
            if (comps.Count > 0) sb.Append(" [").Append(string.Join(", ", comps)).Append("]");
            sb.AppendLine();
            foreach (Transform child in t) Walk(child, depth + 1, sb);
        }
    }
}