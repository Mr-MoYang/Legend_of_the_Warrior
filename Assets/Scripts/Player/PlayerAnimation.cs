 using System;
 using Unity.VisualScripting;
 using UnityEngine;

 public class PlayerAnimation : MonoBehaviour
 {
     private Animator anim;
     private PhysicsCheck _physicsCheck;
     private PlayerController _playerController;
     private Rigidbody2D rb;
     private void Awake()
     {
         anim = GetComponent<Animator>();
         rb = GetComponent<Rigidbody2D>();
         _physicsCheck = GetComponent<PhysicsCheck>();
         _playerController = GetComponent<PlayerController>();
     }

     private void Update()
     {
         SetAnimation();
     }

     private void SetAnimation()
     {
         anim.SetFloat("velocityX", MathF.Abs(rb.velocity.x));
         anim.SetFloat("velocityY", rb.velocity.y);
         anim.SetBool("IsGround", _physicsCheck.isGround);
         anim.SetBool("isDead",_playerController.isDead);
         anim.SetBool("isAttach",_playerController.isAttach);
         anim.SetBool("isShift",_playerController.isShift);
     }

     public void PlayHurt()
     {
         anim.SetTrigger("hurt");
     }  
     public void PlayAttach()
     {
         anim.SetTrigger("attach");
     }
 }
