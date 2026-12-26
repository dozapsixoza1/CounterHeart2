using UnityEngine;
public class CH2Target : MonoBehaviour
{
    public float health=100f;
    Vector3 startPosition;
    void Start(){startPosition=transform.position;}
    public void TakeDamage(float amount)
    {
        health-=amount;
        if(health<=0f){transform.position=startPosition+Vector3.up*1000f;health=100f;Invoke(nameof(Respawn),1.5f);}
    }
    void Respawn(){transform.position=startPosition;}
}