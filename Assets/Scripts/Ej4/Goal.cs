using UnityEngine;
using TMPro;
public class Goal : MonoBehaviour{
    public TMP_Text message;
    void Start(){
        message.text="";
    }
    void OnTriggerEnter(Collider other){
        if(other.CompareTag("Player")) message.text="NIVEL COMPLETADO!";
    }
}
