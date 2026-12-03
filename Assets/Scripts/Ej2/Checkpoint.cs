using UnityEngine;
public class Checkpoint : MonoBehaviour{
    void OnTriggerEnter2D(Collider2D other){
        if(other.CompareTag("Player")){
            GameManager2.gm.SetSpawn(transform.position);
            GetComponent<SpriteRenderer>().color=Color.green;
        }
    }
}
