using UnityEngine;
public class Danger3D : MonoBehaviour{
    void OnTriggerEnter(Collider other){
        if(other.CompareTag("Player")) GameManager5.gm.LoseLife();
    }
}
