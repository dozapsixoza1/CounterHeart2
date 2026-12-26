#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Builds a safe, off-map inspection row for the architectural glTF assets.
// It deliberately does not replace live buildings until their imported orientation
// and dimensions have been reviewed in the Unity Editor.
public static class CH2AshfordArchitecturePreview
{
    const string ImportedFolder = "Assets/CH2/Imported/VictorianStreet";
    const string PreviewRootName = "ASHFORD ARCHITECTURE ASSET PREVIEW";

    [MenuItem("Tools/CH2/Preview ASHFORD Architecture Assets")]
    public static void BuildPreview()
    {
        var scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || scene.path != "Assets/CH2/Scenes/CH2_Ashford.unity")
        {
            EditorUtility.DisplayDialog("ASHFORD preview",
                "Open Assets/CH2/Scenes/CH2_Ashford.unity first.", "OK");
            return;
        }

        var models = FindModels();
        if (models.Count == 0)
        {
            EditorUtility.DisplayDialog("No imported models",
                "Import the Victorian Street pack into " + ImportedFolder + " first.", "OK");
            return;
        }

        var old = GameObject.Find(PreviewRootName);
        if (old != null) UnityEngine.Object.DestroyImmediate(old);

        var root = new GameObject(PreviewRootName);
        root.transform.position = new Vector3(45f, 0f, 0f);

        int placed = 0;
        placed += Place(models, root.transform, new[] { "wall brick window", "wall window" },
            "WALL WITH WINDOW", new Vector3(0f, 0f, 0f), new Vector3(4f, 3f, .5f));
        placed += Place(models, root.transform, new[] { "wall brick door", "wall door" },
            "WALL WITH DOOR", new Vector3(7f, 0f, 0f), new Vector3(4f, 3f, .5f));
        placed += Place(models, root.transform, new[] { "wall brick 2m", "wall brick" },
            "BRICK WALL MODULE", new Vector3(14f, 0f, 0f), new Vector3(4f, 3f, .5f));
        placed += Place(models, root.transform, new[] { "floor cobbles gutter", "cobbles gutter" },
            "COBBLES WITH GUTTER", new Vector3(0f, 0f, 8f), new Vector3(4f, .3f, 4f));
        placed += Place(models, root.transform, new[] { "floor cobbles", "cobbles" },
            "COBBLE MODULE", new Vector3(7f, 0f, 8f), new Vector3(4f, .3f, 4f));

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog("ASHFORD architecture preview",
            placed + " architectural asset preview(s) placed outside the playable street at X=45. Inspect their orientation, scale, materials and pivots before using them in the map.", "OK");
    }

    static List<GameObject> FindModels()
    {
        var result = new List<GameObject>();
        if (!AssetDatabase.IsValidFolder(ImportedFolder)) return result;
        foreach (var guid in AssetDatabase.FindAssets("t:GameObject", new[] { ImportedFolder }))
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
            if (asset != null && !result.Contains(asset)) result.Add(asset);
        }
        return result;
    }

    static int Place(List<GameObject> models, Transform parent, string[] hints,
        string label, Vector3 localPosition, Vector3 targetSize)
    {
        var model = Choose(models, hints);
        if (model == null)
        {
            Debug.LogWarning("ASHFORD preview: missing model for " + label);
            return 0;
        }

        var instance = PrefabUtility.InstantiatePrefab(model) as GameObject;
        if (instance == null) instance = UnityEngine.Object.Instantiate(model);
        instance.name = label + " - " + model.name;
        instance.transform.SetParent(parent, false);
        instance.transform.localPosition = localPosition;
        FitUniform(instance, targetSize);
        AddColliders(instance);
        AddLabel(parent, label, localPosition + new Vector3(0f, 3.5f, 0f));
        return 1;
    }

    static GameObject Choose(List<GameObject> models, string[] hints)
    {
        GameObject best = null;
        int bestScore = 0;
        foreach (var model in models)
        {
            string name = Normalize(model.name);
            foreach (var hint in hints)
            {
                string h = Normalize(hint);
                if (name.Contains(h) && h.Length > bestScore)
                {
                    best = model;
                    bestScore = h.Length;
                }
            }
        }
        return best;
    }

    static string Normalize(string value)
    {
        return value.ToLowerInvariant().Replace("_", " ").Replace("-", " ").Replace(".", " ").Trim();
    }

    static void FitUniform(GameObject instance, Vector3 target)
    {
        var renderers = instance.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0) return;
        Bounds b = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
        float scale = Mathf.Min(
            target.x / Mathf.Max(b.size.x, .001f),
            Mathf.Min(target.y / Mathf.Max(b.size.y, .001f), target.z / Mathf.Max(b.size.z, .001f)));
        instance.transform.localScale *= scale;
        renderers = instance.GetComponentsInChildren<Renderer>(true);
        b = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
        instance.transform.position += Vector3.up * (instance.transform.position.y - b.min.y);
    }

    static void AddColliders(GameObject root)
    {
        foreach (var filter in root.GetComponentsInChildren<MeshFilter>(true))
        {
            if (filter.sharedMesh == null || filter.GetComponent<Collider>() != null) continue;
            var collider = filter.gameObject.AddComponent<MeshCollider>();
            collider.sharedMesh = filter.sharedMesh;
        }
    }

    static void AddLabel(Transform parent, string value, Vector3 position)
    {
        var label = new GameObject("Preview Label - " + value);
        label.transform.SetParent(parent, false);
        label.transform.localPosition = position;
        var mesh = label.AddComponent<TextMesh>();
        mesh.text = value;
        mesh.fontSize = 48;
        mesh.characterSize = .12f;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.color = Color.white;
    }
}
#endif
