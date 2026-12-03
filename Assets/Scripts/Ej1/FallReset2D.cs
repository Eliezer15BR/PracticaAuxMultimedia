using UnityEngine;
public class FallReset2D : MonoBehaviour{
    public float limit=-10f;
    Vector3 start;
    Rigidbody2D rb;
    void Start(){
        rb=GetComponent<Rigidbody2D>();
        start=transform.position;
    }
    void Update(){
        if(transform.position.y<limit){
            transform.position=start;
            rb.linearVelocity=Vector2.zero;
        }
    }
}
