using UnityEngine;

public class CH2GameUI : MonoBehaviour
{
    public CH2Weapon weapon;
    public CH2PlayerController player;
    public Transform counterTSpawn, counterCTSpawn;
    public int counterTKills, counterCTKills;
    bool menuOpen=true, teamSelect, paused, scoreboard;
    string selectedTeam="CT";
    GUIStyle title, subtitle, button, small, hud;
    void Start(){Time.timeScale=0f;}
    void OnDisable(){Time.timeScale=1f;}
    void EnsureStyles()
    {
        if(title!=null)return;
        title=new GUIStyle(GUI.skin.label){fontSize=46,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter,normal={textColor=Color.white}};
        subtitle=new GUIStyle(GUI.skin.label){fontSize=15,alignment=TextAnchor.MiddleCenter,normal={textColor=new Color(.72f,.76f,.82f)}};
        button=new GUIStyle(GUI.skin.button){fontSize=19,fontStyle=FontStyle.Bold,fixedHeight=52};
        small=new GUIStyle(GUI.skin.button){fontSize=15,fontStyle=FontStyle.Bold};
        hud=new GUIStyle(GUI.skin.label){fontSize=19,fontStyle=FontStyle.Bold,normal={textColor=Color.white}};
    }
    void OnGUI()
    {
        EnsureStyles();
        float s=Mathf.Clamp(Screen.width/900f,.72f,1.3f);
        if(menuOpen||teamSelect||paused)
        {
            GUI.color=new Color(.025f,.035f,.055f,.96f);
            GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
            GUI.color=Color.white;
            float w=Mathf.Min(430*s,Screen.width-36),x=(Screen.width-w)*.5f,y=Screen.height*.2f;
            GUI.Label(new Rect(x,y,w,62*s),"COUNTER HEART 2",title);
            GUI.Label(new Rect(x,y+62*s,w,26*s),"CH2  /  TACTICAL FPS",subtitle);
            if(menuOpen)
            {
                if(GUI.Button(new Rect(x+35*s,y+120*s,w-70*s,52*s),"PLAY",button)){menuOpen=false;teamSelect=true;}
                if(GUI.Button(new Rect(x+35*s,y+181*s,w-70*s,46*s),"TRAINING MODE",small)){menuOpen=false;teamSelect=true;}
            }
            else if(teamSelect)
            {
                GUI.Label(new Rect(x,y+112*s,w,34*s),"CHOOSE YOUR SIDE",hud);
                if(GUI.Button(new Rect(x+35*s,y+157*s,(w-80*s)*.5f,58*s),"COUNTER-TERRORISTS",button))ChooseTeam("CT");
                if(GUI.Button(new Rect(x+45*s+(w-80*s)*.5f,y+157*s,(w-80*s)*.5f,58*s),"TERRORISTS",button))ChooseTeam("T");
                GUI.Label(new Rect(x,y+232*s,w,35*s),"CT: DEFEND  •  T: ATTACK",subtitle);
            }
            else
            {
                if(GUI.Button(new Rect(x+35*s,y+125*s,w-70*s,52*s),"RESUME",button))Resume();
                if(GUI.Button(new Rect(x+35*s,y+188*s,w-70*s,46*s),"MAIN MENU",small))MainMenu();
            }
            return;
        }
        float cx=Screen.width*.5f,cy=Screen.height*.5f;
        GUI.color=Color.white;
        GUI.DrawTexture(new Rect(cx-1,cy-10,2,7),Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(cx-1,cy+3,2,7),Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(cx-10,cy-1,7,2),Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(cx+3,cy-1,7,2),Texture2D.whiteTexture);
        GUI.Label(new Rect(20,16,280,34),"CH2  |  "+selectedTeam,hud);
        string ammo=weapon?(weapon.IsReloading?"RELOADING...":weapon.AmmoInMagazine+" / "+weapon.reserveAmmo):"--";
        GUI.Label(new Rect(Screen.width-205,Screen.height-68,190,38),"AMMO  "+ammo,hud);
        if(GUI.Button(new Rect(Screen.width-96,16,78,40),"Ⅱ",small))Pause();
        if(GUI.Button(new Rect(Screen.width-194,16,88,40),"SCORE",small))scoreboard=!scoreboard;
        if(Application.isMobilePlatform)
        {
            if(GUI.Button(new Rect(Screen.width-150,Screen.height-245,112,48),"RELOAD",small)&&weapon)weapon.Reload();
            if(GUI.Button(new Rect(Screen.width-150,Screen.height-185,112,48),"JUMP",small)&&player)player.QueueJump();
        }
        else if(GUI.Button(new Rect(20,Screen.height-55,112,36),"RELOAD [R]",small)&&weapon)weapon.Reload();
        if(scoreboard)DrawScoreboard(s);
    }
    void DrawScoreboard(float s)
    {
        float w=Mathf.Min(440*s,Screen.width-32),x=(Screen.width-w)*.5f,y=Screen.height*.25f;
        GUI.color=new Color(.02f,.03f,.05f,.94f);GUI.DrawTexture(new Rect(x,y,w,Screen.height*.5f),Texture2D.whiteTexture);GUI.color=Color.white;
        GUI.Label(new Rect(x,y+12,w,38),"MATCH SCORE",title);
        GUI.Label(new Rect(x+22,y+88,w*.5f,38),"CT  "+counterCTKills,hud);
        GUI.Label(new Rect(x+w*.52f,y+88,w*.45f,38),"T  "+counterTKills,hud);
        GUI.Label(new Rect(x,y+140,w,30),"TRAINING SESSION  •  5 TARGETS",subtitle);
        GUI.Label(new Rect(x,y+Screen.height*.5f-48,w,30),"Hold TAB / tap SCORE to close",subtitle);
    }
    void Update(){if(!menuOpen&&!teamSelect&&!paused&&!Application.isMobilePlatform&&Input.GetKeyDown(KeyCode.Tab))scoreboard=!scoreboard;}
    public void ChooseTeam(string team)
    {
        selectedTeam=team;teamSelect=false;paused=false;menuOpen=false;
        if(player){Transform spawn=team=="CT"?counterCTSpawn:counterTSpawn;if(spawn)player.transform.position=spawn.position;player.transform.rotation=spawn?spawn.rotation:Quaternion.identity;}
        Time.timeScale=1f;
    }
    public void Resume(){paused=false;Time.timeScale=1f;}
    public void Pause(){paused=true;Time.timeScale=0f;}
    public void MainMenu(){menuOpen=true;teamSelect=false;paused=false;Time.timeScale=0f;}
    public void AddKill(string team){if(team=="CT")counterCTKills++;else counterTKills++;}
}