using UnityEngine;
public class CH2MobileControls : MonoBehaviour
{
    public CH2PlayerController player; public CH2Weapon weapon; public float joystickRadius=90f, lookScale=.18f;
    int moveFinger=-1, lookFinger=-1; Vector2 moveOrigin, moveValue; bool fireHeld;
    void Update()
    {
        if(Input.touchCount==0){moveFinger=-1;lookFinger=-1;moveValue=Vector2.zero;if(player)player.SetMobileMove(moveValue);return;}
        for(int i=0;i<Input.touchCount;i++)
        {
            Touch t=Input.GetTouch(i);
            if(t.phase==TouchPhase.Began)
            {
                if(t.position.x<Screen.width*.48f&&moveFinger==-1){moveFinger=t.fingerId;moveOrigin=t.position;}
                else if(t.position.x>=Screen.width*.48f&&lookFinger==-1&&!IsFireZone(t.position))lookFinger=t.fingerId;
            }
            if(t.fingerId==moveFinger){moveValue=Vector2.ClampMagnitude((t.position-moveOrigin)/joystickRadius,1);if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled){moveFinger=-1;moveValue=Vector2.zero;}}
            else if(t.fingerId==lookFinger){if(player&&t.phase==TouchPhase.Moved)player.AddMobileLook(t.deltaPosition*lookScale);if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled)lookFinger=-1;}
        }
        if(player)player.SetMobileMove(moveValue);
    }
    bool IsFireZone(Vector2 p)=>p.x>Screen.width-190&&p.y<180;
    void OnGUI()
    {
        if(!Application.isMobilePlatform)return;
        float s=Mathf.Clamp(Screen.width/900f,.7f,1.25f);
        GUIStyle st=new GUIStyle(GUI.skin.button){fontSize=Mathf.RoundToInt(20*s),fontStyle=FontStyle.Bold};
        Rect fire=new Rect(Screen.width-170*s,Screen.height-150*s,130*s,105*s);
        bool now=GUI.RepeatButton(fire,"FIRE",st);
        if(now&&!fireHeld&&weapon)weapon.TryFire();
        fireHeld=now;
        if(moveFinger!=-1)
        {
            GUI.color=new Color(1,1,1,.28f);
            GUI.DrawTexture(new Rect(moveOrigin.x-joystickRadius,Screen.height-moveOrigin.y-joystickRadius,joystickRadius*2,joystickRadius*2),Texture2D.whiteTexture);
            GUI.color=Color.white;
        }
    }
}