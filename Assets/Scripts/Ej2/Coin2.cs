using UnityEngine;
public class Coin2 : MonoBehaviour{
    void OnTriggerEnter2D(Collider2D other){
        if(other.CompareTag("Player")){
            GameManager2.gm.AddCoin();
            Destroy(gameObject);
        }
    }
}
