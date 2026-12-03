using UnityEngine;
using UnityEngine.SceneManagement;
public class Menu : MonoBehaviour{
    void OnGUI(){
        int x=Screen.width/2-200;
        GUI.Label(new Rect(x,40,400,40),"PRACTICA 2 - ELIGE UN NIVEL");
        if(GUI.Button(new Rect(x,100,400,60),"Ej1 - Plataformas 2D")) SceneManager.LoadScene("Ej1_Plataformas2D");
        if(GUI.Button(new Rect(x,180,400,60),"Ej2 - Vidas y checkpoint 2D")) SceneManager.LoadScene("Ej2_VidasCheckpoint2D");
        if(GUI.Button(new Rect(x,260,400,60),"Ej3 - Personaje 3D")) SceneManager.LoadScene("Ej3_Personaje3D");
        if(GUI.Button(new Rect(x,340,400,60),"Ej4 - Puzzle de empuje 3D")) SceneManager.LoadScene("Ej4_PuzzleEmpuje3D");
        if(GUI.Button(new Rect(x,420,400,60),"Ej5 - Mini juego 3D")) SceneManager.LoadScene("Ej5_MiniJuego3D");
        if(GUI.Button(new Rect(x,500,400,60),"Salir")) Application.Quit();
    }
}
