using UnityEngine;
public class Coin3D : MonoBehaviour{
    void Update(){
        transform.Rotate(0,90*Time.deltaTime,0,Space.World);
    }
    void OnTriggerEnter(Collider other){
        if(other.CompareTag("Player")){
            GameManager5.gm.AddCoin();
            Destroy(gameObject);
        }
    }
}
