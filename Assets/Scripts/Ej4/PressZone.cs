using UnityEngine;
public class PressZone : MonoBehaviour{
    public GameObject barrier;
    void OnTriggerEnter(Collider other){
        if(other.CompareTag("LightBox")){
            barrier.SetActive(false);
            GetComponent<Renderer>().material.color=Color.green;
        }
    }
}
