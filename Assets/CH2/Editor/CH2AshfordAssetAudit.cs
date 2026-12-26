#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

// Audits imported Victorian Street models before any live ASHFORD geometry is replaced.
public static class CH2AshfordAssetAudit
{
    const string ImportedFolder = "Assets/CH2/Imported/VictorianStreet";
    const string ReportFolder = "Assets/CH2/Reports";
    const string ReportPath = ReportFolder + "/ASHFORD_Asset_Audit.txt";

    [MenuItem("Tools/CH2/Audit ASHFORD Imported Assets")]
    public static void Audit()
    {
        if (!AssetDatabase.IsValidFolder(ImportedFolder))
        {
            EditorUtility.DisplayDialog("ASHFORD asset audit",
                "Import the Victorian Street pack into " + ImportedFolder + " first.", "OK");
            return;
        }

        var paths = AssetDatabase.FindAssets("t:GameObject", new[] { ImportedFolder })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Distinct()
            .OrderBy(p => p, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var report = new StringBuilder();
        report.AppendLine("COUNTER HEART 2 — ASHFORD IMPORTED ASSET AUDIT");
        report.AppendLine("Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        report.AppendLine("Folder: " + ImportedFolder);
        report.AppendLine("GameObject assets found: " + paths.Count);
        report.AppendLine("This is an inspection report; no scene objects were changed.");
        report.AppendLine(new string('=', 88));

        int valid = 0;
        foreach (string path in paths)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) continue;
            valid++;
            AppendAsset(report, prefab, path);
        }

        report.AppendLine();
        report.AppendLine("SUMMARY");
        report.AppendLine("Valid GameObject assets: " + valid);
        report.AppendLine("Architecture candidates: " + CountMatches(paths,
            "wall", "window", "door", "floor", "cobble", "brick", "gutter"));
        report.AppendLine("Street prop candidates: " + CountMatches(paths,
            "lamp", "cart", "bench", "cask", "barrel", "crate", "bollard", "trough"));
        report.AppendLine();
        report.AppendLine("NEXT: inspect dimensions and axis orientation in Unity before replacing live ASHFORD buildings or road.");

        if (!AssetDatabase.IsValidFolder(ReportFolder))
            Directory.CreateDirectory(ReportFolder);
        File.WriteAllText(ReportPath, report.ToString(), new UTF8Encoding(false));
        AssetDatabase.Refresh();
        Debug.Log(report.ToString());
        EditorUtility.DisplayDialog("ASHFORD asset audit complete",
            valid + " model asset(s) inspected. Report saved to " + ReportPath, "OK");
    }

    static int CountMatches(List<string> paths, params string[] words)
    {
        return paths.Count(path =>
        {
            string name = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
            return words.Any(word => name.Contains(word));
        });
    }

    static void AppendAsset(StringBuilder report, GameObject prefab, string path)
    {
        var filters = prefab.GetComponentsInChildren<MeshFilter>(true);
        var skinned = prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        var renderers = prefab.GetComponentsInChildren<Renderer>(true);
        var materials = new HashSet<Material>();

        report.AppendLine();
        report.AppendLine("ASSET: " + prefab.name);
        report.AppendLine("Path: " + path);
        report.AppendLine("Children: " + prefab.GetComponentsInChildren<Transform>(true).Length);
        report.AppendLine("MeshFilters: " + filters.Length + " | SkinnedMeshes: " + skinned.Length +
            " | Renderers: " + renderers.Length);

        foreach (var filter in filters)
        {
            if (filter.sharedMesh == null) continue;
            var b = filter.sharedMesh.bounds;
            report.AppendLine("  MESH " + filter.sharedMesh.name +
                " | vertices=" + filter.sharedMesh.vertexCount +
                " | localBounds center=" + V(b.center) + " size=" + V(b.size));
        }

        foreach (var renderer in renderers)
        {
            foreach (var material in renderer.sharedMaterials)
                if (material != null) materials.Add(material);
        }

        report.AppendLine("Materials: " + materials.Count);
        foreach (var material in materials.OrderBy(m => m.name, StringComparer.OrdinalIgnoreCase))
        {
            string shader = material.shader != null ? material.shader.name : "(missing shader)";
            report.AppendLine("  MAT " + material.name + " | shader=" + shader);
            foreach (string property in material.GetTexturePropertyNames())
            {
                var texture = material.GetTexture(property);
                if (texture != null)
                    report.AppendLine("    TEX " + property + "=" + texture.name +
                        " (" + texture.width + "x" + texture.height + ")");
            }
        }
    }

    static string V(Vector3 value)
    {
        return "(" + value.x.ToString("0.###") + ", " +
            value.y.ToString("0.###") + ", " + value.z.ToString("0.###") + ")";
    }
}
#endif
