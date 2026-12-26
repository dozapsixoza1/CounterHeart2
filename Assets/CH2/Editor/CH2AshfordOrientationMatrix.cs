#if UNITY_EDITOR
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Places architectural imports in a rotation matrix so their Unity up-axis and facing
// can be selected visually before any production ASHFORD geometry is replaced.
public static class CH2AshfordOrientationMatrix
{
    const string ImportedFolder = "Assets/CH2/Imported/VictorianStreet";
    const string ScenePath = "Assets/CH2/Scenes/CH2_Ashford.unity";
    const string RootName = "ASHFORD ORIENTATION MATRIX";

    [MenuItem("Tools/CH2/Build ASHFORD Orientation Matrix")]
    public static void Build()
    {
        var scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || scene.path != ScenePath)
        {
            EditorUtility.DisplayDialog("ASHFORD orientation matrix",
                "Open " + ScenePath + " first.", "OK");
            return;
        }

        var models = FindModels();
        var wall = Choose(models, "wall brick window", "wall window", "wall brick 2m", "wall brick");
        var road = Choose(models, "floor cobbles gutter", "cobbles gutter", "floor cobbles", "cobbles");
        if (wall == null && road == null)
        {
            EditorUtility.DisplayDialog("No architecture assets",
                "Import the Victorian Street glTF pack into " + ImportedFolder + " first.", "OK");
            return;
        }

        var old = GameObject.Find(RootName);
        if (old != null) Object.DestroyImmediate(old);
        var root = new GameObject(RootName);
        root.transform.position = new Vector3(60f, 0f, 0f);

        var report = new StringBuilder();
        report.AppendLine("ASHFORD ARCHITECTURE ORIENTATION MATRIX");
        report.AppendLine("Each sample uses uniform scaling only. Compare silhouette, visible front, top and dimensions.");
        report.AppendLine("Rows vary X rotation; columns vary Y rotation. Angles: 0 / 90 / 180 / 270 degrees.");
        report.AppendLine();

        if (wall != null)
        {
            report.AppendLine("WALL MODEL: " + wall.name);
            PlaceMatrix(wall, root.transform, "WALL", Vector3.zero,
                new Vector3(4f, 3f, .55f), report);
        }
        if (road != null)
        {
            report.AppendLine();
            report.AppendLine("COBBLE MODEL: " + road.name);
            PlaceMatrix(road, root.transform, "ROAD", new Vector3(0f, 0f, 25f),
                new Vector3(4f, .45f, 4f), report);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log(report.ToString());
        EditorUtility.DisplayDialog("ASHFORD orientation matrix ready",
            "Created rotation samples outside the playable map at X=60. Select the best wall and road orientation in Scene view. Full measured bounds are in the Console.", "OK");
    }

    static List<GameObject> FindModels()
    {
        var result = new List<GameObject>();
        if (!AssetDatabase.IsValidFolder(ImportedFolder)) return result;
        foreach (var guid in AssetDatabase.FindAssets("t:GameObject", new[] { ImportedFolder }))
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
            if (asset != null) result.Add(asset);
        }
        return result;
    }

    static GameObject Choose(List<GameObject> models, params string[] hints)
    {
        foreach (var hint in hints)
            foreach (var model in models)
                if (Normalize(model.name).Contains(Normalize(hint))) return model;
        return null;
    }

    static string Normalize(string value)
    {
        return value.ToLowerInvariant().Replace("_", " ").Replace("-", " ").Replace(".", " ").Trim();
    }

    static void PlaceMatrix(GameObject prefab, Transform parent, string prefix,
        Vector3 offset, Vector3 targetSize, StringBuilder report)
    {
        float[] angles = { 0f, 90f, 180f, 270f };
        for (int row = 0; row < angles.Length; row++)
        {
            for (int column = 0; column < angles.Length; column++)
            {
                var instance = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
                if (instance == null) instance = Object.Instantiate(prefab);
                instance.name = prefix + " X" + angles[row] + " Y" + angles[column] + " - " + prefab.name;
                instance.transform.SetParent(parent, false);
                instance.transform.localPosition = offset + new Vector3(column * 5f, 0f, row * 5f);
                instance.transform.localRotation = Quaternion.Euler(angles[row], angles[column], 0f);

                FitUniform(instance, targetSize);
                AddColliders(instance);
                Bounds b = GetBounds(instance);
                string label = prefix + " X" + angles[row] + " Y" + angles[column] +
                    "\n" + b.size.x.ToString("0.0") + " x " +
                    b.size.y.ToString("0.0") + " x " + b.size.z.ToString("0.0");
                AddLabel(parent, label, instance.transform.localPosition +
                    new Vector3(0f, targetSize.y + .7f, 0f));

                report.AppendLine(instance.name + " | measured world bounds: " +
                    b.size.x.ToString("0.###") + " x " +
                    b.size.y.ToString("0.###") + " x " +
                    b.size.z.ToString("0.###"));
            }
        }
    }

    static Bounds GetBounds(GameObject root)
    {
        var renderers = root.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0) return new Bounds(root.transform.position, Vector3.zero);
        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
        return bounds;
    }

    static void FitUniform(GameObject instance, Vector3 target)
    {
        Bounds b = GetBounds(instance);
        if (b.size.sqrMagnitude < .000001f) return;
        float scale = Mathf.Min(target.x / Mathf.Max(b.size.x, .001f),
            Mathf.Min(target.y / Mathf.Max(b.size.y, .001f), target.z / Mathf.Max(b.size.z, .001f)));
        instance.transform.localScale *= scale;
        b = GetBounds(instance);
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
        var label = new GameObject("Orientation Label - " + value.Replace("\n", " "));
        label.transform.SetParent(parent, false);
        label.transform.localPosition = position;
        var mesh = label.AddComponent<TextMesh>();
        mesh.text = value;
        mesh.fontSize = 42;
        mesh.characterSize = .1f;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.color = Color.white;
    }
}
#endif
