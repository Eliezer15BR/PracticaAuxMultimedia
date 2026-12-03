using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class GameManager5 : MonoBehaviour{
    public static GameManager5 gm;
    public TMP_Text scoreText;
    public TMP_Text livesText;
    public TMP_Text message;
    public PlayerMove3D player;
    public Enemy[] enemies;
    public int total=6;
    int score=0;
    int lives=3;
    bool over=false;
    void Awake(){
        gm=this;
    }
    void Start(){
        message.text="";
        Show();
    }
    public void AddCoin(){
        if(over) return;
        score++;
        Show();
        if(score==total){
            over=true;
            message.text="GANASTE!";
            for(int i=0;i<enemies.Length;i++) enemies[i].gameObject.SetActive(false);
        }
    }
    public void LoseLife(){
        if(over) return;
        lives--;
        Show();
        if(lives<=0){
            over=true;
            message.text="PERDISTE";
            player.gameObject.SetActive(false);
            Invoke("Restart",2f);
            return;
        }
        player.Respawn();
        for(int i=0;i<enemies.Length;i++) enemies[i].ResetPos();
    }
    void Restart(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    void Show(){
        scoreText.text="Monedas: "+score+"/"+total;
        livesText.text="Vidas: "+lives;
    }
}
