using UnityEngine;
using TMPro;
public class GameManager1 : MonoBehaviour{
    public static GameManager1 gm;
    public TMP_Text scoreText;
    public TMP_Text message;
    public int total=8;
    int score=0;
    void Awake(){
        gm=this;
    }
    void Start(){
        scoreText.text="Monedas: 0/"+total;
        message.text="";
    }
    public void AddCoin(){
        score++;
        scoreText.text="Monedas: "+score+"/"+total;
        if(score==total) message.text="GANASTE!";
    }
}
