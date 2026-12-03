using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class GameManager2 : MonoBehaviour{
    public static GameManager2 gm;
    public TMP_Text scoreText;
    public TMP_Text livesText;
    public TMP_Text message;
    public Transform player;
    public int total=8;
    public float limit=-10f;
    int score=0;
    int lives=3;
    bool over=false;
    Vector3 spawn;
    void Awake(){
        gm=this;
    }
    void Start(){
        spawn=player.position;
        message.text="";
        Show();
    }
    void Update(){
        if(!over && player.position.y<limit) LoseLife();
    }
    public void AddCoin(){
        if(over) return;
        score++;
        Show();
        if(score==total){
            over=true;
            message.text="GANASTE!";
        }
    }
    public void LoseLife(){
        if(over) return;
        lives--;
        Show();
        if(lives<=0){
            over=true;
            message.text="GAME OVER";
            player.gameObject.SetActive(false);
            Invoke("Restart",2f);
            return;
        }
        player.position=spawn;
        player.GetComponent<Rigidbody2D>().linearVelocity=Vector2.zero;
    }
    public void SetSpawn(Vector3 pos){
        spawn=pos;
    }
    void Restart(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    void Show(){
        scoreText.text="Monedas: "+score+"/"+total;
        livesText.text="Vidas: "+lives;
    }
}
