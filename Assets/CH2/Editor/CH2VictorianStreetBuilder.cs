#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CH2VictorianStreetBuilder
{
    const string ScenePath = "Assets/CH2/Scenes/CH2_Ashford.unity";

    [MenuItem("Tools/CH2/Build ASHFORD Map")]
    public static void Build()
    {
        if (!AssetDatabase.IsValidFolder("Assets/CH2"))
            AssetDatabase.CreateFolder("Assets", "CH2");
        if (!AssetDatabase.IsValidFolder("Assets/CH2/Scenes"))
            AssetDatabase.CreateFolder("Assets/CH2", "Scenes");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientLight = new Color(.48f, .47f, .45f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(.55f, .52f, .47f);
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = .008f;

        var sun = new GameObject("ASHFORD Late Afternoon Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.25f;
        sun.color = new Color(1f, .88f, .72f);
        sun.transform.rotation = Quaternion.Euler(42f, -28f, 0f);

        var stone = Mat(new Color(.34f, .32f, .29f));
        var brick = Mat(new Color(.34f, .16f, .12f));
        var brickDark = Mat(new Color(.22f, .105f, .08f));
        var plaster = Mat(new Color(.57f, .49f, .39f));
        var trim = Mat(new Color(.17f, .15f, .13f));
        var glass = Mat(new Color(.12f, .22f, .27f));
        var wood = Mat(new Color(.24f, .13f, .075f));
        var iron = Mat(new Color(.075f, .085f, .09f));
        var cobble = Mat(new Color(.30f, .29f, .27f));

        // Main playable street, with a broad central lane and raised pavements.
        Cube("Ashford Cobblestone Foundation", new Vector3(0f, -.28f, 0f), new Vector3(34f, .5f, 26f), cobble);
        for (int x = -16; x <= 16; x += 2)
            for (int z = -12; z <= 12; z += 2)
                Cube("Individual Cobble", new Vector3(x, -.015f, z), new Vector3(1.92f, .07f, 1.92f),
                    ((x + z) % 4 == 0) ? stone : cobble);
        Cube("North Pavement", new Vector3(0f, .10f, 8.7f), new Vector3(31f, .25f, 2.1f), stone);
        Cube("South Pavement", new Vector3(0f, .10f, -8.7f), new Vector3(31f, .25f, 2.1f), stone);
        Cube("North Kerb", new Vector3(0f, .17f, 7.55f), new Vector3(31f, .28f, .22f), trim);
        Cube("South Kerb", new Vector3(0f, .17f, -7.55f), new Vector3(31f, .28f, .22f), trim);

        // Victorian-style building rows: brick lower floors, plaster upper floors,
        // dark window recesses, timber frames, sills and pitched roof silhouettes.
        for (int i = 0; i < 8; i++)
        {
            float x = -14f + i * 4f;
            BuildBuilding("North House " + (i + 1), x, 10.7f, brick, plaster, brickDark, trim, glass, wood);
            BuildBuilding("South House " + (i + 1), x, -10.7f, brick, plaster, brickDark, trim, glass, wood);
        }
        // End walls and alley closure.
        Cube("West Street End", new Vector3(-17f, 3f, 0f), new Vector3(.8f, 6f, 25f), brick);
        Cube("East Street End", new Vector3(17f, 3f, 0f), new Vector3(.8f, 6f, 25f), brick);

        // Shopfronts and landmarks.
        BuildShopSign("THE CROWN", new Vector3(-10f, 3.15f, 9.2f), wood, plaster);
        BuildShopSign("ASHFORD MARKET", new Vector3(10f, 3.15f, -9.2f), wood, plaster);
        BuildLamp(new Vector3(-12f, .2f, 6.5f), iron);
        BuildLamp(new Vector3(-2f, .2f, -6.5f), iron);
        BuildLamp(new Vector3(9f, .2f, 6.5f), iron);
        BuildLamp(new Vector3(13f, .2f, -6.5f), iron);

        // Street clutter and combat cover.
        BuildCrate(new Vector3(-3.4f, .2f, -1.6f), wood);
        BuildCrate(new Vector3(3.1f, .2f, 1.7f), wood);
        BuildCrate(new Vector3(-11.5f, .2f, 2.4f), wood);
        BuildCrate(new Vector3(-8.1f, .2f, -2.6f), wood);
        BuildCrate(new Vector3(11.5f, .2f, -2.4f), wood);
        BuildCrate(new Vector3(8.1f, .2f, 2.6f), wood);
        BuildBarrel(new Vector3(-14f, .2f, -4.5f), wood, iron);
        BuildBarrel(new Vector3(14f, .2f, 4.5f), wood, iron);
        BuildCart(new Vector3(5.8f, .2f, -4.8f), wood, iron);
        BuildBench(new Vector3(4.7f, .2f, 7.7f), wood, iron);
        BuildBench(new Vector3(-5.5f, .2f, -7.7f), wood, iron);

        var a = Site("Bombsite A", new Vector3(-11f, .02f, 0f), new Color(.78f, .18f, .12f));
        var b = Site("Bombsite B", new Vector3(11f, .02f, 0f), new Color(.15f, .38f, .78f));
        var ct = Spawn("CT Spawn", new Vector3(0f, 0f, -10.5f), new Color(.16f, .42f, .82f));
        var t = Spawn("T Spawn", new Vector3(0f, 0f, 10.5f), new Color(.82f, .28f, .12f));

        for (int i = 0; i < 3; i++)
        {
            var target = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            target.name = "ASHFORD Training Target " + (i + 1);
            target.transform.position = new Vector3(-2f + i * 2f, 1f, 3.4f);
            target.transform.localScale = new Vector3(.8f, 1f, .8f);
            target.AddComponent<CH2Target>();
            target.GetComponent<Renderer>().sharedMaterial = Mat(new Color(.72f, .16f, .12f));
        }

        var player = new GameObject("CH2 Player");
        player.transform.position = new Vector3(0f, 1f, -10.5f);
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
        var radar = player.AddComponent<CH2AshfordRadar>();
        radar.player = player.transform;
        radar.mapCenter = Vector2.zero;
        radar.mapSize = new Vector2(34f, 26f);

        // Mark the static environment for Unity's static batching and occlusion systems.
        foreach (var root in scene.GetRootGameObjects())
        {
            if (root == player || root.name.Contains("Training Target") ||
                root.name.Contains("Spawn") || root.name.Contains("Bombsite")) continue;
            foreach (var child in root.GetComponentsInChildren<Transform>(true))
                GameObjectUtility.SetStaticEditorFlags(child.gameObject,
                    StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
        }

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("ASHFORD scene generated. Check lighting, collisions and gameplay in Play Mode.");
    }

    static void BuildBuilding(string name, float x, float z, Material brick, Material plaster,
        Material dark, Material trim, Material glass, Material wood)
    {
        Cube(name + " Brick Ground Floor", new Vector3(x, 1.5f, z), new Vector3(3.9f, 3f, 3.8f), brick);
        Cube(name + " Upper Plaster", new Vector3(x, 4.45f, z), new Vector3(3.9f, 2.9f, 3.8f), plaster);
        Cube(name + " Roof", new Vector3(x, 6.15f, z), new Vector3(4.25f, .35f, 4.15f), dark);
        Cube(name + " Roof Front Slope", new Vector3(x, 6.55f, z + (z > 0 ? -.7f : .7f)),
            new Vector3(4.2f, .18f, 2.4f), dark);
        // Front-facing details on both sides of the street.
        float front = z > 0 ? z - 1.94f : z + 1.94f;
        Cube(name + " Door Recess", new Vector3(x - 1.15f, 1.15f, front), new Vector3(.95f, 2.25f, .10f), dark);
        Cube(name + " Wooden Door", new Vector3(x - 1.15f, 1.1f, front + (z > 0 ? -.07f : .07f)),
            new Vector3(.76f, 2.05f, .08f), wood);
        for (int floor = 0; floor < 2; floor++)
        {
            float y = floor == 0 ? 2.25f : 4.55f;
            float wx = x + .72f;
            Cube(name + " Window Recess " + floor, new Vector3(wx, y, front), new Vector3(1.15f, 1.35f, .12f), dark);
            Cube(name + " Window Glass " + floor, new Vector3(wx, y, front + (z > 0 ? -.08f : .08f)),
                new Vector3(.88f, 1.08f, .05f), glass);
            Cube(name + " Window Mullion V " + floor, new Vector3(wx, y, front + (z > 0 ? -.12f : .12f)),
                new Vector3(.07f, 1.12f, .05f), trim);
            Cube(name + " Window Mullion H " + floor, new Vector3(wx, y, front + (z > 0 ? -.12f : .12f)),
                new Vector3(.92f, .07f, .05f), trim);
            Cube(name + " Window Sill " + floor, new Vector3(wx, y - .68f, front), new Vector3(1.3f, .13f, .3f), trim);
        }
        Cube(name + " Cornice", new Vector3(x, 3.12f, front), new Vector3(3.95f, .16f, .18f), trim);
    }

    static void BuildShopSign(string label, Vector3 pos, Material wood, Material trim)
    {
        Cube(label + " Sign Board", pos, new Vector3(3.1f, .65f, .16f), wood);
        var text = new GameObject(label + " Sign Text").AddComponent<TextMesh>();
        text.text = label; text.fontSize = 52; text.characterSize = .12f;
        text.anchor = TextAnchor.MiddleCenter; text.alignment = TextAlignment.Center;
        text.color = new Color(.92f, .82f, .63f);
        text.transform.position = pos + new Vector3(0f, 0f, pos.z > 0 ? -.11f : .11f);
        text.transform.rotation = Quaternion.Euler(0f, pos.z > 0 ? 0f : 180f, 0f);
    }

    static void BuildLamp(Vector3 p, Material iron)
    {
        Cylinder("Gas Lamp Base", p + new Vector3(0f, .35f, 0f), new Vector3(.22f, .35f, .22f), iron);
        Cylinder("Gas Lamp Pole", p + new Vector3(0f, 1.9f, 0f), new Vector3(.075f, 1.25f, .075f), iron);
        Cube("Gas Lamp Lantern", p + new Vector3(0f, 3.15f, 0f), new Vector3(.48f, .62f, .48f), iron);
        var glow = Mat(new Color(1f, .72f, .35f));
        Cube("Warm Lamp Glass", p + new Vector3(0f, 3.15f, 0f), new Vector3(.29f, .4f, .29f), glow);
        Cube("Lamp Cap", p + new Vector3(0f, 3.52f, 0f), new Vector3(.58f, .09f, .58f), iron);
    }

    static void BuildCrate(Vector3 p, Material wood)
    {
        Cube("Wooden Supply Crate", p + new Vector3(0f, .65f, 0f), new Vector3(1.25f, 1.3f, 1.15f), wood);
        for (int i = -1; i <= 1; i++)
            Cube("Crate Plank", p + new Vector3(i * .38f, .65f, -.59f), new Vector3(.08f, 1.2f, .04f), Mat(new Color(.38f, .23f, .12f)));
    }

    static void BuildBarrel(Vector3 p, Material wood, Material iron)
    {
        Cylinder("Ale Barrel", p + new Vector3(0f, .58f, 0f), new Vector3(.48f, .58f, .48f), wood);
        for (int y = 0; y < 3; y++)
            Cylinder("Barrel Iron Hoop", p + new Vector3(0f, .25f + y * .32f, 0f),
                new Vector3(.5f, .035f, .5f), iron);
    }

    static void BuildCart(Vector3 p, Material wood, Material iron)
    {
        Cube("Hand Cart Bed", p + new Vector3(0f, .72f, 0f), new Vector3(1.8f, .18f, 1.1f), wood);
        for (int i = -1; i <= 1; i += 2)
            Cube("Cart Side", p + new Vector3(0f, 1.15f, i * .48f), new Vector3(1.8f, .75f, .12f), wood);
        for (int i = -1; i <= 1; i += 2)
            Cylinder("Cart Wheel", p + new Vector3(i * .62f, .55f, 0f), new Vector3(.62f, .12f, .62f), iron);
        Cube("Cart Handle", p + new Vector3(1.25f, .48f, 0f), new Vector3(1.1f, .1f, .12f), wood);
    }

    static void BuildBench(Vector3 p, Material wood, Material iron)
    {
        Cube("Bench Seat", p + new Vector3(0f, .62f, 0f), new Vector3(1.8f, .16f, .58f), wood);
        Cube("Bench Back", p + new Vector3(0f, 1.08f, .25f), new Vector3(1.8f, .72f, .13f), wood);
        for (int i = -1; i <= 1; i += 2)
            Cube("Bench Leg", p + new Vector3(i * .68f, .28f, 0f), new Vector3(.12f, .62f, .48f), iron);
    }

    static Transform Spawn(string name, Vector3 pos, Color color)
    {
        var root = new GameObject(name); root.transform.position = pos;
        var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        marker.name = name + " Marker"; marker.transform.SetParent(root.transform);
        marker.transform.localPosition = new Vector3(0f, .03f, 0f);
        marker.transform.localScale = new Vector3(1.2f, .04f, 1.2f);
        marker.GetComponent<Renderer>().sharedMaterial = Mat(color);
        Object.DestroyImmediate(marker.GetComponent<Collider>());
        return root.transform;
    }

    static Transform Site(string name, Vector3 pos, Color color)
    {
        var root = new GameObject(name); root.transform.position = pos;
        var pad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pad.name = name + " Zone"; pad.transform.SetParent(root.transform);
        pad.transform.localPosition = Vector3.zero; pad.transform.localScale = new Vector3(4.2f, .035f, 4.2f);
        pad.GetComponent<Renderer>().sharedMaterial = Mat(color);
        Object.DestroyImmediate(pad.GetComponent<Collider>());
        var label = new GameObject(name + " Label").AddComponent<TextMesh>();
        label.text = name; label.characterSize = .35f; label.fontSize = 64;
        label.anchor = TextAnchor.MiddleCenter; label.alignment = TextAlignment.Center; label.color = Color.white;
        label.transform.SetParent(root.transform);
        label.transform.localPosition = new Vector3(0f, 1.8f, 0f);
        label.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        return root.transform;
    }

    static GameObject Cube(string name, Vector3 p, Vector3 s, Material m)
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = name; g.transform.position = p; g.transform.localScale = s;
        g.GetComponent<Renderer>().sharedMaterial = m; return g;
    }

    static GameObject Cylinder(string name, Vector3 p, Vector3 s, Material m)
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        g.name = name; g.transform.position = p; g.transform.localScale = s;
        g.GetComponent<Renderer>().sharedMaterial = m; return g;
    }

    static Material Mat(Color color)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var material = new Material(shader); material.color = color; return material;
    }
}
#endif
