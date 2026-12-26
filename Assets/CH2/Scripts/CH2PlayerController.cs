using UnityEngine;
[RequireComponent(typeof(CharacterController))]
public class CH2PlayerController:MonoBehaviour{
 public Camera playerCamera; public float moveSpeed=5.2f,gravity=-18f,jumpHeight=1.15f,lookSensitivity=.12f,maxLookAngle=82f;
 CharacterController controller;Vector3 verticalVelocity;float pitch;Vector2 mobileMove,mobileLook;bool jumpQueued;
 void Awake(){controller=GetComponent<CharacterController>();if(!playerCamera)playerCamera=GetComponentInChildren<Camera>();}
 void Update(){Vector2 move=mobileMove;if(move.sqrMagnitude<.01f)move=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));move=Vector2.ClampMagnitude(move,1);controller.Move((transform.right*move.x+transform.forward*move.y)*moveSpeed*Time.deltaTime);
 if(controller.isGrounded&&verticalVelocity.y<0)verticalVelocity.y=-2;if((Input.GetKeyDown(KeyCode.Space)||jumpQueued)&&controller.isGrounded)verticalVelocity.y=Mathf.Sqrt(jumpHeight*-2*gravity);jumpQueued=false;verticalVelocity.y+=gravity*Time.deltaTime;controller.Move(verticalVelocity*Time.deltaTime);
 Vector2 look=mobileLook;if(Input.GetMouseButton(1))look+=new Vector2(Input.GetAxis("Mouse X"),Input.GetAxis("Mouse Y"))*5;if(look.sqrMagnitude>.0001f){transform.Rotate(Vector3.up,look.x*lookSensitivity,Space.World);pitch=Mathf.Clamp(pitch-look.y*lookSensitivity,-maxLookAngle,maxLookAngle);if(playerCamera)playerCamera.transform.localRotation=Quaternion.Euler(pitch,0,0);}mobileLook=Vector2.zero;}
 public void SetMobileMove(Vector2 v)=>mobileMove=Vector2.ClampMagnitude(v,1);public void AddMobileLook(Vector2 v)=>mobileLook+=v;public void QueueJump()=>jumpQueued=true;
}