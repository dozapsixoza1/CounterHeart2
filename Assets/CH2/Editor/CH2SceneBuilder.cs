#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class CH2SceneBuilder
{
    [MenuItem("Tools/CH2/Create Prototype Scene")]
    public static void CreateScene()
    {
        if(!AssetDatabase.IsValidFolder("Assets/CH2"))AssetDatabase.CreateFolder("Assets","CH2");
        if(!AssetDatabase.IsValidFolder("Assets/CH2/Scenes"))AssetDatabase.CreateFolder("Assets/CH2","Scenes");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var light=new GameObject("Directional Light").AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.2f;light.transform.rotation=Quaternion.Euler(50,-30,0);
        Block("Ground",new Vector3(0,-.5f,0),new Vector3(48,1,48),new Color(.16f,.18f,.21f));
        Block("North Wall",new Vector3(0,2,24),new Vector3(48,4,1),new Color(.28f,.3f,.34f));
        Block("South Wall",new Vector3(0,2,-24),new Vector3(48,4,1),new Color(.28f,.3f,.34f));
        Block("East Wall",new Vector3(24,2,0),new Vector3(1,4,48),new Color(.28f,.3f,.34f));
        Block("West Wall",new Vector3(-24,2,0),new Vector3(1,4,48),new Color(.28f,.3f,.34f));
        for(int i=0;i<8;i++)Block("Concrete Cover "+i,new Vector3(-14+i*4,.8f,7+(i%2)*5),new Vector3(2.5f,1.6f,2.5f),new Color(.36f,.38f,.41f));
        var ct=Spawn("CT Spawn",new Vector3(-3,1,-16),Quaternion.identity,new Color(.15f,.42f,.8f));
        var t=Spawn("T Spawn",new Vector3(3,1,-16),Quaternion.identity,new Color(.8f,.28f,.12f));
        var p=new GameObject("CH2 Player");p.transform.position=new Vector3(0,1,-12);
        var cc=p.AddComponent<CharacterController>();cc.height=1.8f;cc.radius=.34f;cc.center=new Vector3(0,.9f,0);
        var co=new GameObject("Player Camera");co.transform.SetParent(p.transform);co.transform.localPosition=new Vector3(0,1.55f,0);co.tag="MainCamera";
        var cam=co.AddComponent<Camera>();cam.fieldOfView=78;co.AddComponent<AudioListener>();
        var pc=p.AddComponent<CH2PlayerController>();pc.playerCamera=cam;
        var gun=co.AddComponent<CH2Weapon>();gun.aimCamera=cam;BuildGun(co.transform);
        var controls=p.AddComponent<CH2MobileControls>();controls.player=pc;controls.weapon=gun;
        var ui=p.AddComponent<CH2GameUI>();ui.player=pc;ui.weapon=gun;ui.counterCTSpawn=ct;ui.counterTSpawn=t;
        for(int i=0;i<5;i++){var target=GameObject.CreatePrimitive(PrimitiveType.Capsule);target.name="Training Target "+(i+1);target.transform.position=new Vector3(-8+i*4,1,10);target.transform.localScale=new Vector3(.8f,1,.8f);target.AddComponent<CH2Target>();target.GetComponent<Renderer>().sharedMaterial=Mat(new Color(.78f,.17f,.13f));}
        RenderSettings.ambientLight=new Color(.42f,.44f,.48f);
        EditorSceneManager.SaveScene(scene,"Assets/CH2/Scenes/CH2_Prototype.unity");AssetDatabase.SaveAssets();
    }
    static Transform Spawn(string name,Vector3 pos,Quaternion rot,Color color){var g=new GameObject(name);g.transform.SetPositionAndRotation(pos,rot);var marker=GameObject.CreatePrimitive(PrimitiveType.Cylinder);marker.name=name+" Marker";marker.transform.SetParent(g.transform);marker.transform.localPosition=new Vector3(0,-.92f,0);marker.transform.localScale=new Vector3(1.2f,.04f,1.2f);marker.GetComponent<Renderer>().sharedMaterial=Mat(color);Object.DestroyImmediate(marker.GetComponent<Collider>());return g.transform;}
    static void BuildGun(Transform camera)
    {
        var root=new GameObject("CH2 Rifle Viewmodel").transform;root.SetParent(camera,false);root.localPosition=new Vector3(.28f,-.27f,.55f);root.localRotation=Quaternion.identity;
        Part(root,"Receiver",new Vector3(0,0,0),new Vector3(.16f,.16f,.52f),new Color(.12f,.14f,.17f));
        Part(root,"Handguard",new Vector3(0,.015f,.28f),new Vector3(.13f,.12f,.32f),new Color(.2f,.22f,.25f));
        Part(root,"Barrel",new Vector3(0,.015f,.53f),new Vector3(.045f,.045f,.28f),new Color(.08f,.09f,.1f));
        Part(root,"Stock",new Vector3(0,-.015f,-.34f),new Vector3(.12f,.13f,.25f),new Color(.16f,.17f,.19f));
        Part(root,"Magazine",new Vector3(0,-.17f,.02f),new Vector3(.095f,.22f,.13f),new Color(.09f,.1f,.12f));
        Part(root,"Sight",new Vector3(0,.115f,.08f),new Vector3(.07f,.07f,.1f),new Color(.05f,.06f,.07f));
    }
    static void Part(Transform parent,string name,Vector3 pos,Vector3 scale,Color color){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(parent,false);g.transform.localPosition=pos;g.transform.localScale=scale;g.GetComponent<Renderer>().sharedMaterial=Mat(color);Object.DestroyImmediate(g.GetComponent<Collider>());}
    static void Block(string n,Vector3 p,Vector3 s,Color c){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=n;g.transform.position=p;g.transform.localScale=s;g.GetComponent<Renderer>().sharedMaterial=Mat(c);}
    static Material Mat(Color c){Shader sh=Shader.Find("Universal Render Pipeline/Lit");if(!sh)sh=Shader.Find("Standard");var m=new Material(sh);m.color=c;return m;}
}
#endif