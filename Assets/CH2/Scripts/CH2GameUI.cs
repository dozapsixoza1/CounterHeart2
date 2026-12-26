using UnityEngine;

public class CH2GameUI : MonoBehaviour
{
    public CH2Weapon weapon;
    public CH2PlayerController player;
    bool menuOpen = true, paused;
    GUIStyle title, subtitle, button, small, hud;
    void Start() { Time.timeScale = 0f; }
    void OnDisable() { Time.timeScale = 1f; }
    void EnsureStyles()
    {
        if (title != null) return;
        title = new GUIStyle(GUI.skin.label) { fontSize = 48, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
        subtitle = new GUIStyle(GUI.skin.label) { fontSize = 15, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(.72f,.76f,.82f) } };
        button = new GUIStyle(GUI.skin.button) { fontSize = 20, fontStyle = FontStyle.Bold, fixedHeight = 54 };
        small = new GUIStyle(GUI.skin.button) { fontSize = 15, fontStyle = FontStyle.Bold };
        hud = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
    }
    void OnGUI()
    {
        EnsureStyles();
        float s = Mathf.Clamp(Screen.width / 900f, .72f, 1.35f);
        if (menuOpen || paused)
        {
            GUI.color = new Color(.025f,.035f,.055f,.94f);
            GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
            float w = Mathf.Min(420*s, Screen.width-36), x = (Screen.width-w)*.5f, y = Screen.height*.24f;
            GUI.Label(new Rect(x,y,w,65*s),"COUNTER HEART 2",title);
            GUI.Label(new Rect(x,y+66*s,w,28*s),"CH2  /  MOBILE FPS PROTOTYPE",subtitle);
            if (GUI.Button(new Rect(x+35*s,y+125*s,w-70*s,52*s), menuOpen ? "PLAY" : "RESUME",button)) StartGame();
            if (menuOpen && GUI.Button(new Rect(x+35*s,y+188*s,w-70*s,46*s),"TRAINING MODE",small)) StartGame();
            if (!menuOpen && GUI.Button(new Rect(x+35*s,y+188*s,w-70*s,46*s),"MAIN MENU",small)) MainMenu();
            GUI.Label(new Rect(x,y+250*s,w,40*s),"WASD / LEFT STICK  •  LOOK / SWIPE  •  FIRE",subtitle);
            return;
        }
        // Center crosshair
        float cx=Screen.width*.5f, cy=Screen.height*.5f;
        GUI.color=Color.white;
        GUI.DrawTexture(new Rect(cx-1,cy-10,2,7),Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(cx-1,cy+3,2,7),Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(cx-10,cy-1,7,2),Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(cx+3,cy-1,7,2),Texture2D.whiteTexture);
        GUI.Label(new Rect(22,18,260,34),"CH2  |  TRAINING",hud);
        string ammo = weapon ? (weapon.IsReloading ? "RELOADING..." : weapon.AmmoInMagazine+"  /  "+weapon.reserveAmmo) : "--";
        GUI.Label(new Rect(Screen.width-210,Screen.height-70,190,40),"AMMO  "+ammo,hud);
        if (GUI.Button(new Rect(Screen.width-94,18,76,42),"Ⅱ",small)) Pause();
        if (Application.isMobilePlatform)
        {
            if (GUI.Button(new Rect(Screen.width-150,Screen.height-245,112,48),"RELOAD",small) && weapon) weapon.Reload();
            if (GUI.Button(new Rect(Screen.width-150,Screen.height-185,112,48),"JUMP",small) && player) player.QueueJump();
        }
        else if (GUI.Button(new Rect(22,Screen.height-58,112,38),"RELOAD [R]",small) && weapon) weapon.Reload();
    }
    public void StartGame() { menuOpen=false; paused=false; Time.timeScale=1f; }
    public void Pause() { paused=true; Time.timeScale=0f; }
    public void MainMenu() { menuOpen=true; paused=false; Time.timeScale=0f; }
}