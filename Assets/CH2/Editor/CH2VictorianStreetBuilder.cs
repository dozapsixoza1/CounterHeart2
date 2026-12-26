#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CH2VictorianStreetBuilder
{
    const string Root = "Assets/CH2/ThirdParty/VictorianStreet/Models/";
    const string ScenePath = "Assets/CH2/Scenes/CH2_VictorianStreet.unity";

    [MenuItem("Tools/CH2/Build Victorian Street Map")]
    public static void Build()
    {
        if (!AssetDatabase.IsValidFolder("Assets/CH2/Scenes"))
        {
            if (!AssetDatabase.IsValidFolder("Assets/CH2")) AssetDatabase.CreateFolder("Assets", "CH2");
            AssetDatabase.CreateFolder("Assets/CH2", "Scenes");
        }

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientLight = new Color(.48f, .49f, .51f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(.48f, .46f, .42f);
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = .006f;

        var sun = new GameObject("Late Afternoon Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.15f;
        sun.color = new Color(1f, .91f, .78f);
        sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

        var cobbles = Load("VI_012_Floor_Cobbles");
        var wall = Load("VI_001_Wall_Brick_2m");
        var windowWall = Load("VI_003_Wall_Brick_Window");
        var doorWall = Load("VI_004_Wall_Brick_Door");
        var crate = Load("VI_044_Crate_Nailed");
        var lamp = Load("VI_081_Gas_Street_Lamp");
        var cask = Load("VI_025_Ale_Cask");
        var bench = Load("VI_083_Street_Bench");
        var rail = Load("VI_082_Railing_Embankment");
        var trough = Load("VI_084_Horse_Trough");
        var cart = Load("VI_085_Hand_Cart");
        var table = Load("VI_022_Pub_Table");

        // Cobblestone play space: 32 x 24 metres.
        if (cobbles != null)
            for (int x = -8; x < 8; x++)
                for (int z = -6; z < 6; z++)
                    Place(cobbles, "Cobblestone", new Vector3(x * 2f + 2f, .3f, z * 2f), Quaternion.identity, Vector3.one, true);

        // Victorian brick street fronts, with alternating windows and entrances.
        for (int i = 0; i < 16; i++)
        {
            float x = -14f + i * 2f;
            GameObject module = (i == 3 || i == 12) ? doorWall : (i % 3 == 1 ? windowWall : wall);
            Place(module, "North Street Front", new Vector3(x + 2f, 0f, 10f), Quaternion.identity, Vector3.one, true);
            Place(module, "South Street Front", new Vector3(x + 2f, 0f, -10f), Quaternion.Euler(0f, 180f, 0f), Vector3.one, true);
        }

        // Close the ends and add rear building mass so players stay inside the map.
        for (int i = 0; i < 10; i++)
        {
            float z = -9f + i * 2f;
            Place(wall, "East End Wall", new Vector3(16f, 0f, z), Quaternion.Euler(0f, 90f, 0f), Vector3.one, true);
            Place(wall, "West End Wall", new Vector3(-16f, 0f, z + 2f), Quaternion.Euler(0f, -90f, 0f), Vector3.one, true);
        }

        // Main lane cover and two readable bombsite pockets.
        Place(crate, "Mid Cover Crate 1", new Vector3(-3.2f, 0f, -1.4f), Quaternion.Euler(0f, 18f, 0f), Vector3.one, true);
        Place(crate, "Mid Cover Crate 2", new Vector3(3.3f, 0f, 1.5f), Quaternion.Euler(0f, -14f, 0f), Vector3.one, true);
        Place(crate, "A Site Crate 1", new Vector3(-11.5f, 0f, 2.8f), Quaternion.Euler(0f, 35f, 0f), Vector3.one, true);
        Place(crate, "A Site Crate 2", new Vector3(-7.2f, 0f, -2.8f), Quaternion.identity, Vector3.one, true);
        Place(crate, "B Site Crate 1", new Vector3(11.4f, 0f, -2.7f), Quaternion.Euler(0f, -25f, 0f), Vector3.one, true);
        Place(crate, "B Site Crate 2", new Vector3(7.1f, 0f, 2.8f), Quaternion.identity, Vector3.one, true);

        // Street furniture and landmarks.
        Place(lamp, "Street Lamp North A", new Vector3(-12f, 0f, 7.4f), Quaternion.identity, Vector3.one, true);
        Place(lamp, "Street Lamp South A", new Vector3(12f, 0f, -7.4f), Quaternion.identity, Vector3.one, true);
        Place(lamp, "Street Lamp Mid", new Vector3(0f, 0f, 7.2f), Quaternion.identity, Vector3.one, true);
        Place(cask, "A Cask", new Vector3(-13f, 0f, -3.8f), Quaternion.identity, Vector3.one, true);
        Place(cask, "B Cask", new Vector3(13f, 0f, 3.8f), Quaternion.identity, Vector3.one, true);
        Place(bench, "North Bench", new Vector3(5f, 0f, 8.3f), Quaternion.identity, Vector3.one, true);
        Place(rail, "A Site Railing", new Vector3(-13.5f, 0f, 5f), Quaternion.identity, Vector3.one, true);
        Place(rail, "B Site Railing", new Vector3(13.5f, 0f, -5f), Quaternion.Euler(0f, 180f, 0f), Vector3.one, true);
        Place(trough, "Street Trough", new Vector3(0f, 0f, -7.8f), Quaternion.identity, Vector3.one, true);
        Place(cart, "Hand Cart", new Vector3(5.8f, 0f, -4.8f), Quaternion.Euler(0f, -18f, 0f), Vector3.one, true);
        Place(table, "Pub Table", new Vector3(-5.7f, 0f, 7.8f), Quaternion.identity, Vector3.one, true);

        var a = Site("Bombsite A", new Vector3(-10f, .035f, 0f), new Color(.78f, .18f, .12f));
        var b = Site("Bombsite B", new Vector3(10f, .035f, 0f), new Color(.15f, .38f, .78f));
        var ct = Spawn("CT Spawn", new Vector3(0f, 0f, -8.5f), new Color(.16f, .42f, .82f));
        var t = Spawn("T Spawn", new Vector3(0f, 0f, 8.5f), new Color(.82f, .28f, .12f));

        // Training targets stay near the central lane for the prototype build.
        for (int i = 0; i < 3; i++)
        {
            var target = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            target.name = "Training Target " + (i + 1);
            target.transform.position = new Vector3(-2f + i * 2f, 1f, 3.5f);
            target.transform.localScale = new Vector3(.8f, 1f, .8f);
            target.AddComponent<CH2Target>();
            target.GetComponent<Renderer>().sharedMaterial = Mat(new Color(.72f, .16f, .12f));
        }

        var player = new GameObject("CH2 Player");
        player.transform.position = new Vector3(0f, 1f, -8.5f);
        var cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f; cc.radius = .34f; cc.center = new Vector3(0f, .9f, 0f);
        var cameraObject = new GameObject("Player Camera");
        cameraObject.transform.SetParent(player.transform);
        cameraObject.transform.localPosition = new Vector3(0f, 1.55f, 0f);
        cameraObject.tag = "MainCamera";
        var cam = cameraObject.AddComponent<Camera>();
        cam.fieldOfView = 78f;
        cameraObject.AddComponent<AudioListener>();
        var controller = player.AddComponent<CH2PlayerController>();
        controller.playerCamera = cam;
        var weapon = cameraObject.AddComponent<CH2Weapon>();
        weapon.aimCamera = cam;
        var mobile = player.AddComponent<CH2MobileControls>();
        mobile.player = controller; mobile.weapon = weapon;
        var ui = player.AddComponent<CH2GameUI>();
        ui.player = controller; ui.weapon = weapon; ui.counterCTSpawn = ct; ui.counterTSpawn = t;

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("CH2 Victorian Street created. Check imported OBJ materials and colliders before playtesting.");
    }

    static GameObject Load(string name)
    {
        string path = Root + name + "/model.obj";
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (model == null) Debug.LogWarning("Missing Victorian Street model: " + path);
        return model;
    }

    static GameObject Place(GameObject prefab, string name, Vector3 pos, Quaternion rot, Vector3 scale, bool collider)
    {
        if (prefab == null) return null;
        var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        instance.name = name;
        instance.transform.SetPositionAndRotation(pos, rot);
        instance.transform.localScale = scale;
        if (collider)
        {
            foreach (var filter in instance.GetComponentsInChildren<MeshFilter>())
            {
                var mesh = filter.sharedMesh;
                if (mesh == null) continue;
                var mc = filter.gameObject.GetComponent<MeshCollider>();
                if (mc == null) mc = filter.gameObject.AddComponent<MeshCollider>();
                mc.sharedMesh = mesh;
            }
        }
        return instance;
    }

    static Transform Spawn(string name, Vector3 pos, Color color)
    {
        var root = new GameObject(name);
        root.transform.position = pos;
        var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        marker.name = name + " Marker";
        marker.transform.SetParent(root.transform);
        marker.transform.localPosition = new Vector3(0f, .03f, 0f);
        marker.transform.localScale = new Vector3(1.2f, .04f, 1.2f);
        marker.GetComponent<Renderer>().sharedMaterial = Mat(color);
        Object.DestroyImmediate(marker.GetComponent<Collider>());
        return root.transform;
    }

    static Transform Site(string name, Vector3 pos, Color color)
    {
        var root = new GameObject(name);
        root.transform.position = pos;
        var pad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pad.name = name + " Zone";
        pad.transform.SetParent(root.transform);
        pad.transform.localPosition = Vector3.zero;
        pad.transform.localScale = new Vector3(4.2f, .035f, 4.2f);
        pad.GetComponent<Renderer>().sharedMaterial = Mat(new Color(color.r, color.g, color.b, .35f));
        Object.DestroyImmediate(pad.GetComponent<Collider>());
        var label = new GameObject(name + " Label").AddComponent<TextMesh>();
        label.text = name;
        label.characterSize = .35f;
        label.fontSize = 64;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.color = Color.white;
        label.transform.SetParent(root.transform);
        label.transform.localPosition = new Vector3(0f, 1.8f, 0f);
        label.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        return root.transform;
    }

    static Material Mat(Color color)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var material = new Material(shader);
        material.color = color;
        return material;
    }
}
#endif
