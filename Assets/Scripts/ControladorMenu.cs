using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

public class ControladorMenu : MonoBehaviour
{
    public VideoPlayer marioSavio;
    public GameObject menuCompras;
    public GameObject menuAyudaImagen;
    public Button startButton;
    public LogicaJuego logica_Juego;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            mostrarAyuda();
        }
        
        /*
       if(marioSavio!= null){
        if(marioSavio.isPaused){
        marioSavio.targetCameraAlpha = 0;
        }
       }
    */
    }
    void IniciarJuego()
    {
        SceneManager.LoadSceneAsync("Assets/Scenes/nivel47.unity");
    }

    public void onExitButtonClick(){
        Application.Quit();
    }
    public void onstartButtonButtonClick(){
        IniciarJuego();
    }
    public void onClickVolverMenu()
    {
     SceneManager.LoadSceneAsync("Assets/Scenes/MainMenu.unity");
    }
    public void onClickTogglearMenuCompras()
    {
     menuCompras.SetActive(!menuCompras.activeSelf);
    }
    public void comprarCarne()
    {
        logica_Juego.spawnCarne();
    }
    public void comprarMunicion()
    {
        logica_Juego.spawnMunicion();
    }
    public void mostrarAyuda()
    {
        menuAyudaImagen.SetActive(!menuAyudaImagen.activeSelf);
    }

}
