using UnityEngine;
public class BoxReset : MonoBehaviour{
    public float limit=-10f;
    Rigidbody rb;
    Vector3 startPos;
    void Start(){
        rb=GetComponent<Rigidbody>();
        rb.freezeRotation=true;
        startPos=transform.position;
    }
    void Update(){
        if(transform.position.y<limit){
            transform.position=startPos;
            rb.linearVelocity=Vector3.zero;
        }
    }
}
