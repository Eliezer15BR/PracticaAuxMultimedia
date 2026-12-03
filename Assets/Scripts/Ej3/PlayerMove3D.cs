using UnityEngine;
public class PlayerMove3D : MonoBehaviour{
    public float speed=6f;
    public float jump=6f;
    public float limit=-10f;
    public Transform groundCheck;
    public float radius=0.3f;
    public LayerMask ground;
    Rigidbody rb;
    Vector3 startPos;
    Quaternion startRot;
    bool grounded;
    void Start(){
        rb=GetComponent<Rigidbody>();
        rb.freezeRotation=true;
        startPos=transform.position;
        startRot=transform.rotation;
    }
    void Update(){
        float x=Input.GetAxisRaw("Horizontal");
        float z=Input.GetAxisRaw("Vertical");
        Vector3 dir=new Vector3(x,0,z).normalized;
        rb.linearVelocity=new Vector3(dir.x*speed,rb.linearVelocity.y,dir.z*speed);
        grounded=Physics.CheckSphere(groundCheck.position,radius,ground);
        if(Input.GetButtonDown("Jump") && grounded) rb.linearVelocity=new Vector3(rb.linearVelocity.x,jump,rb.linearVelocity.z);
        if(transform.position.y<limit) Respawn();
    }
    public void Respawn(){
        transform.position=startPos;
        transform.rotation=startRot;
        rb.linearVelocity=Vector3.zero;
        rb.angularVelocity=Vector3.zero;
    }
}
