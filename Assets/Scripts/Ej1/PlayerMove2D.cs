using UnityEngine;
public class PlayerMove2D : MonoBehaviour{
    public float speed=6f;
    public float jump=12f;
    public Transform groundCheck;
    public float radius=0.15f;
    public LayerMask ground;
    Rigidbody2D rb;
    bool grounded;
    void Start(){
        rb=GetComponent<Rigidbody2D>();
        rb.freezeRotation=true;
    }
    void Update(){
        float x=Input.GetAxisRaw("Horizontal");
        rb.linearVelocity=new Vector2(x*speed,rb.linearVelocity.y);
        grounded=Physics2D.OverlapCircle(groundCheck.position,radius,ground);
        if(Input.GetButtonDown("Jump") && grounded) rb.linearVelocity=new Vector2(rb.linearVelocity.x,jump);
    }
}
