using UnityEngine;
public class Coin1 : MonoBehaviour{
    void OnTriggerEnter2D(Collider2D other){
        if(other.CompareTag("Player")){
            GameManager1.gm.AddCoin();
            Destroy(gameObject);
        }
    }
}
