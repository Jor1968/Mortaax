using UnityEngine;

public class ComportamientoTorreta : ComportamientoObjetoBase
{
    public GameObject cañon;
    public GameObject proyectil;
    public GameObject objetoLoot;
    public Transform JugadorPosicion;
    public AudioSource golpeMetal;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //encontrarJugador();
        
    }

    // Update is called once per frame
    void Update()
    {
        if(JugadorPosicion != null)
        {
            Vector2 direccion = (JugadorPosicion.position - transform.position);
            cañon.transform.right = -direccion;
        }
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.CompareTag("AtaqueMinar"))
        {
            Dañar(2);
            if (!golpeMetal.isPlaying)
            {
                golpeMetal.Play();
            }
        }
        else if (collision.collider.CompareTag("Proyectil"))
        {
            Dañar(2);
            if (!golpeMetal.isPlaying)
            {
                golpeMetal.Play();
            }
        }
        else if(collision.collider.CompareTag("Explosion"))
        {
            Dañar(8);
            if (!golpeMetal.isPlaying)
            {
                golpeMetal.Play();
            }
        }

    }

    void encontrarJugador()
    {
         JugadorPosicion = GameObject.FindGameObjectWithTag("Player").transform;
    }


    void OnTriggerEnter2D(Collider2D objeto)
    {

        if(objeto.CompareTag("Player"))
        {
            JugadorPosicion = objeto.transform;
            if (!golpeMetal.isPlaying)
            {
                golpeMetal.Play();
            }
        } 
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        JugadorPosicion = null;
    
    }

        public override void Morir()
    {
        GameObject clone = Instantiate(objetoLoot, transform.position, Quaternion.identity);
        Destroy(gameObject);

    }
}
