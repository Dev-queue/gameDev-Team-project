using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    [System.NonSerialized] public bool inputLocked;
    public float movespeed;
    public float jumpheight;
    public KeyCode spacebar;
    public KeyCode L;
    public KeyCode R;
    public Transform groundCheck;
    public float groundcheckerRadius;
    public LayerMask WhatIsGround;
    private bool grounded;
   private Animator anim;
    private bool hasAnimParameters;
    public bool IsGrounded { get { return grounded; } }
    // Start is called before the first frame update
    void Start()
    {
        anim=GetComponent<Animator>();
        // The shared Mira controller plays states directly and has no Speed/Height/Grounded parameters.
        hasAnimParameters = anim != null && anim.runtimeAnimatorController != null && anim.parameterCount > 0;
    }

    // Update is called once per frame
    void Update()
    {
        if(!inputLocked && Input.GetKeyDown(spacebar) && grounded){
            Jump();
        }
        if(!inputLocked && Input.GetKey(L)){
            GetComponent<Rigidbody2D>().velocity=new Vector2(-movespeed,GetComponent<Rigidbody2D>().velocity.y);
            if(GetComponent<SpriteRenderer>()!=null){GetComponent<SpriteRenderer>().flipX=true;}
        }
        if(!inputLocked && Input.GetKey(R)){
            GetComponent<Rigidbody2D>().velocity=new Vector2(movespeed,GetComponent<Rigidbody2D>().velocity.y);
            if(GetComponent<SpriteRenderer>()!=null){GetComponent<SpriteRenderer>().flipX=false;}
        }
        // No arrow key on the ground: stop, so Mira doesn't slide off small ledges.
        // (Not while she is going up, so a jump or a knock-back isn't cut short.)
        if(!inputLocked && grounded && !Input.GetKey(L) && !Input.GetKey(R) && GetComponent<Rigidbody2D>().velocity.y<=0.01f){
            GetComponent<Rigidbody2D>().velocity=new Vector2(0,GetComponent<Rigidbody2D>().velocity.y);
        }
     if(hasAnimParameters){
     anim.SetFloat("Speed",Mathf.Abs(GetComponent<Rigidbody2D>().velocity.x));
     anim.SetFloat("Height", GetComponent<Rigidbody2D>().velocity.y);
     anim.SetBool("Grounded", grounded);
     }
    }
     
    void Jump(){
        GetComponent<Rigidbody2D>().velocity= new Vector2(GetComponent<Rigidbody2D>().velocity.x,jumpheight);
       
    }

 
 

     void FixedUpdate(){
        grounded=Physics2D.OverlapCircle(groundCheck.position,groundcheckerRadius,WhatIsGround);
    }
}
