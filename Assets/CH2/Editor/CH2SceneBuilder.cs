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
        string folder="Assets/CH2/Scenes";
        if(!AssetDatabase.IsValidFolder("Assets/CH2"))AssetDatabase.CreateFolder("Assets","CH2");
        if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/CH2","Scenes");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var light=new GameObject("Directional Light").AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.15f;light.transform.rotation=Quaternion.Euler(50,-30,0);
        Block("Ground",new Vector3(0,-.5f,0),new Vector3(42,1,42),new Color(.17f,.19f,.22f));
        Block("North Wall",new Vector3(0,2,21),new Vector3(42,4,1),new Color(.29f,.31f,.35f));
        Block("South Wall",new Vector3(0,2,-21),new Vector3(42,4,1),new Color(.29f,.31f,.35f));
        Block("East Wall",new Vector3(21,2,0),new Vector3(1,4,42),new Color(.29f,.31f,.35f));
        Block("West Wall",new Vector3(-21,2,0),new Vector3(1,4,42),new Color(.29f,.31f,.35f));
        for(int i=0;i<7;i++)Block("Cover "+i,new Vector3(-12+i*4,.8f,7+(i%2)*5),new Vector3(2.5f,1.6f,2.5f),new Color(.38f,.39f,.42f));
        var p=new GameObject("CH2 Player");p.transform.position=new Vector3(0,1,-12);
        var cc=p.AddComponent<CharacterController>();cc.height=1.8f;cc.radius=.34f;cc.center=new Vector3(0,.9f,0);
        var co=new GameObject("Player Camera");co.transform.SetParent(p.transform);co.transform.localPosition=new Vector3(0,1.55f,0);co.tag="MainCamera";
        var cam=co.AddComponent<Camera>();cam.fieldOfView=78;co.AddComponent<AudioListener>();
        var pc=p.AddComponent<CH2PlayerController>();pc.playerCamera=cam;
        var gun=co.AddComponent<CH2Weapon>();gun.aimCamera=cam;
        var controls=p.AddComponent<CH2MobileControls>();controls.player=pc;controls.weapon=gun;
        var ui=p.AddComponent<CH2GameUI>();ui.player=pc;ui.weapon=gun;
        for(int i=0;i<5;i++){var t=GameObject.CreatePrimitive(PrimitiveType.Capsule);t.name="Training Target "+(i+1);t.transform.position=new Vector3(-8+i*4,1,10);t.transform.localScale=new Vector3(.8f,1,.8f);t.AddComponent<CH2Target>();t.GetComponent<Renderer>().sharedMaterial=Mat(new Color(.78f,.17f,.13f));}
        RenderSettings.ambientLight=new Color(.45f,.45f,.48f);
        EditorSceneManager.SaveScene(scene,folder+"/CH2_Prototype.unity");AssetDatabase.SaveAssets();
    }
    static void Block(string n,Vector3 p,Vector3 s,Color c){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=n;g.transform.position=p;g.transform.localScale=s;g.GetComponent<Renderer>().sharedMaterial=Mat(c);}
    static Material Mat(Color c){Shader sh=Shader.Find("Universal Render Pipeline/Lit");if(!sh)sh=Shader.Find("Standard");var m=new Material(sh);m.color=c;return m;}
}
#endif