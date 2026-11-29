using UnityEngine;
using UnityEngine.SceneManagement;

public class LogicaJuego : MonoBehaviour
{
    public int OroGremloide = 10;
    public GameObject carne;
    public GameObject lugarSpawn;
    public HUD_Codigo HUD;
    public int TesorosAgarrados = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    void Start()
    {
    HUD.actualizarOro(OroGremloide);
    HUD.actualizarTesoro(TesorosAgarrados);
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void agregar_restar_tesoros(int cantidad)
    {
        OroGremloide = OroGremloide + cantidad;
        HUD.actualizarTesoro(TesorosAgarrados);
        if(TesorosAgarrados >= 3)
            {
            GanarPartida();
            }
    }
    public void agregar_restar_oro(int cantidad)
    {
        OroGremloide = OroGremloide + cantidad;
        HUD.actualizarOro(OroGremloide);
    }
    public void spawnCarne()
    {
        if(OroGremloide >= 2){
        GameObject clonCarne = Instantiate(carne, lugarSpawn.transform.position, Quaternion.identity);
        OroGremloide = OroGremloide - 2;    
        HUD.actualizarOro(OroGremloide);
                             }
    }
        public void GanarPartida()
    {
        SceneManager.LoadSceneAsync("Assets/Scenes/PantallaVictoria.unity");
    }
}
