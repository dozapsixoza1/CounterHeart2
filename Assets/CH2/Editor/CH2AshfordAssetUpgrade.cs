#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Replaces ASHFORD's temporary street props with imported Victorian Street models.
// Import the pack into Assets/CH2/Imported/VictorianStreet first, then run this tool.
public static class CH2AshfordAssetUpgrade
{
    const string ImportedFolder = "Assets/CH2/Imported/VictorianStreet";

    [MenuItem("Tools/CH2/Upgrade ASHFORD With Imported Models")]
    public static void Upgrade()
    {
        var scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || scene.path != "Assets/CH2/Scenes/CH2_Ashford.unity")
        {
            EditorUtility.DisplayDialog("ASHFORD asset upgrade",
                "Open Assets/CH2/Scenes/CH2_Ashford.unity first. This tool does not rebuild or replace the map.", "OK");
            return;
        }

        var models = FindImportedModels();
        if (models.Count == 0)
        {
            EditorUtility.DisplayDialog("No imported models found",
                "No model assets were found under " + ImportedFolder +
                ". Import the Victorian Street FBX/glTF files there, then run this tool again.", "OK");
            return;
        }

        int replaced = 0;
        replaced += ReplaceGroup(models, new[] { "gas lamp", "street lamp", "streetlamp", "gaslight" },
            "Gas Lamp", new[] {
                new Vector3(-12f, .2f, 6.5f), new Vector3(-2f, .2f, -6.5f),
                new Vector3(9f, .2f, 6.5f), new Vector3(13f, .2f, -6.5f)
            }, new Vector3(.65f, 3.4f, .65f));

        replaced += ReplaceGroup(models, new[] { "hand cart", "handcart", "cart" },
            "Hand Cart", new[] { new Vector3(5.8f, .2f, -4.8f) }, new Vector3(1.9f, 1.5f, 1.3f));

        replaced += ReplaceGroup(models, new[] { "bench", "street bench" },
            "Bench", new[] { new Vector3(4.7f, .2f, 7.7f), new Vector3(-5.5f, .2f, -7.7f) },
            new Vector3(2f, 1.3f, .8f));

        replaced += ReplaceGroup(models, new[] { "ale cask", "barrel", "cask" },
            "Barrel", new[] { new Vector3(-14f, .2f, -4.5f), new Vector3(14f, .2f, 4.5f) },
            new Vector3(1f, 1.2f, 1f));

        replaced += ReplaceGroup(models, new[] { "nailed crate", "wooden crate", "crate" },
            "Crate", new[] {
                new Vector3(-3.4f, .2f, -1.6f), new Vector3(3.1f, .2f, 1.7f),
                new Vector3(-11.5f, .2f, 2.4f), new Vector3(-8.1f, .2f, -2.6f),
                new Vector3(11.5f, .2f, -2.4f), new Vector3(8.1f, .2f, 2.6f)
            }, new Vector3(1.25f, 1.3f, 1.15f));

        if (replaced > 0)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        EditorUtility.DisplayDialog("ASHFORD asset upgrade",
            replaced + " imported model instance(s) placed. Review scale, pivots, colliders and lighting in Unity before gameplay testing.",
            "OK");
    }

    static List<GameObject> FindImportedModels()
    {
        var result = new List<GameObject>();
        if (!AssetDatabase.IsValidFolder(ImportedFolder)) return result;
        foreach (string guid in AssetDatabase.FindAssets("t:GameObject", new[] { ImportedFolder }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (asset != null && !result.Contains(asset)) result.Add(asset);
        }
        return result;
    }

    static int ReplaceGroup(List<GameObject> models, string[] hints, string placeholderHint,
        Vector3[] positions, Vector3 targetSize)
    {
        // Remove both the old blockout props and previous imported instances so the
        // command is safe to run repeatedly without stacking duplicate models.
        DestroySceneObjectsContaining("ASHFORD Imported " + placeholderHint);
        DestroySceneObjectsContaining(placeholderHint);

        var model = ChooseModel(models, hints);
        if (model == null)
        {
            Debug.LogWarning("ASHFORD: no imported model matched " + String.Join(", ", hints));
            return 0;
        }

        int count = 0;
        foreach (var position in positions)
        {
            GameObject instance;
            try { instance = PrefabUtility.InstantiatePrefab(model) as GameObject; }
            catch { instance = null; }
            if (instance == null) instance = UnityEngine.Object.Instantiate(model);
            instance.name = "ASHFORD Imported " + placeholderHint + " - " + model.name;
            instance.transform.position = position;
            FitToSize(instance, targetSize);
            AddStaticMeshColliders(instance);
            foreach (var t in instance.GetComponentsInChildren<Transform>(true))
                GameObjectUtility.SetStaticEditorFlags(t.gameObject,
                    StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
            count++;
        }
        Debug.Log("ASHFORD: placed " + count + " instance(s) from " + AssetDatabase.GetAssetPath(model));
        return count;
    }

    // glTFast imports may expose original filenames with prefixes and underscores.
    static string Normalize(string value)
    {
        return value.ToLowerInvariant().Replace("_", " ").Replace("-", " ")
            .Replace(".", " ").Trim();
    }

    static void AddStaticMeshColliders(GameObject root)
    {
        foreach (var filter in root.GetComponentsInChildren<MeshFilter>(true))
        {
            if (filter.sharedMesh == null || filter.GetComponent<Collider>() != null) continue;
            var collider = filter.gameObject.AddComponent<MeshCollider>();
            collider.sharedMesh = filter.sharedMesh;
        }
    }

    static GameObject ChooseModel(List<GameObject> models, string[] hints)
    {
        GameObject best = null;
        int bestScore = 0;
        foreach (var candidate in models)
        {
            string name = Normalize(candidate.name);
            int score = 0;
            foreach (var hint in hints)
            {
                string normalizedHint = Normalize(hint);
                if (name.Contains(normalizedHint)) score = Math.Max(score, normalizedHint.Length);
            }
            if (score > bestScore) { best = candidate; bestScore = score; }
        }
        return best;
    }

    static void FitToSize(GameObject instance, Vector3 target)
    {
        var renderers = instance.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0) return;
        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
        Vector3 size = bounds.size;
        float sx = size.x > .001f ? target.x / size.x : 1f;
        float sy = size.y > .001f ? target.y / size.y : 1f;
        float sz = size.z > .001f ? target.z / size.z : 1f;
        float uniform = Mathf.Min(sx, Mathf.Min(sy, sz));
        instance.transform.localScale *= uniform;
        // Re-seat the model so its measured bottom rests on the street.
        renderers = instance.GetComponentsInChildren<Renderer>(true);
        bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
        instance.transform.position += Vector3.up * (instance.transform.position.y - bounds.min.y);
    }

    static void DestroySceneObjectsContaining(string hint)
    {
        var roots = SceneManager.GetActiveScene().GetRootGameObjects();
        foreach (var root in roots)
        {
            var all = root.GetComponentsInChildren<Transform>(true);
            foreach (var t in all)
            {
                if (t == null || !t.gameObject.scene.IsValid()) continue;
                if (t.name.IndexOf(hint, StringComparison.OrdinalIgnoreCase) >= 0)
                    UnityEngine.Object.DestroyImmediate(t.gameObject);
            }
        }
    }
}
#endif
