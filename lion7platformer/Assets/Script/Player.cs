using UnityEngine;

public class Player : MonoBehaviour
{   
    public float speed = 5f;
    public float jumpForce = 1f;
    public Vector3 direction;

    Animator pAnimator;
    Rigidbody2D rb;
    SpriteRenderer sp;

    void Start()
    {
        pAnimator=GetComponent<Animator>();
        rb=GetComponent<Rigidbody2D>();
        sp=GetComponent<SpriteRenderer>();
        direction = Vector2.zero;
    }

    void KeyInput()
    {
        direction.x=Input.GetAxisRaw("Horizontal");
        if(direction.x<0)
        {
            sp.flipX=true;
        }
        else if(direction.x>0)
        {
            sp.flipX=false;
        }
        else
        {}
        
        direction.y=Input.GetAxisRaw("Vertical");
    }

    void Update()
    {
        KeyInput();
    }

    void FixedUpdate()
    {
        rb.linearVelocityX=speed*direction.x;
    }

}
