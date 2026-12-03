using UnityEngine;
public class Enemy : MonoBehaviour{
    public float speed=3f;
    public Transform player;
    Rigidbody rb;
    Vector3 startPos;
    void Start(){
        rb=GetComponent<Rigidbody>();
        rb.freezeRotation=true;
        startPos=transform.position;
    }
    void FixedUpdate(){
        Vector3 dir=player.position-transform.position;
        dir.y=0;
        dir=dir.normalized;
        rb.linearVelocity=new Vector3(dir.x*speed,rb.linearVelocity.y,dir.z*speed);
        if(transform.position.y<-10) ResetPos();
    }
    void OnCollisionEnter(Collision other){
        if(other.gameObject.CompareTag("Player")) GameManager5.gm.LoseLife();
    }
    public void ResetPos(){
        transform.position=startPos;
        rb.linearVelocity=Vector3.zero;
    }
}
