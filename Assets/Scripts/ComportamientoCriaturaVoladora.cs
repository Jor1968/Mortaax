using Unity.VisualScripting;
using UnityEngine;

public class ComportamientoCriaturaVoladora : ComportamientoObjetoBase
{
    public GameObject objetoLoot;
    public GameObject CasaSpawn;
    public Animator animador;
    public float velocidad;
    public bool rencoroso;
    public bool agresivo;
    public Transform JugadorPosicion;
    public AudioSource oww;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animador.Play("Idle");
    }

    // Update is called once per frame
    void Update()
    {
        if(JugadorPosicion != null)
        {
            Vector2 direccion = (JugadorPosicion.position - transform.position).normalized;
            transform.position = Vector2.MoveTowards(transform.position,JugadorPosicion.position,velocidad * Time.deltaTime);
        }
        
    }
    void encontrarJugador()
    {
         JugadorPosicion = GameObject.FindGameObjectWithTag("Player").transform;
    }
    void chequearBronca()
    {
        if (rencoroso && JugadorPosicion == null)
            {
              encontrarJugador();
            }
    }
        private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.CompareTag("AtaqueMinar"))
        {
            Dañar(2);
            if (!oww.isPlaying)
            {
                oww.Play();
            }
            chequearBronca();
        }
        else if (collision.collider.CompareTag("Proyectil"))
        {
            Dañar(2);
            if (!oww.isPlaying)
            {
                oww.Play();
            }
            chequearBronca();
        }
        else if(collision.collider.CompareTag("Explosion"))
        {
            Dañar(8);
            if (!oww.isPlaying)
            {
                oww.Play();
            }
            chequearBronca();
        }

    }
        void OnTriggerEnter2D(Collider2D objeto)
    {

        if(objeto.CompareTag("Player") && agresivo)
        {
            JugadorPosicion = objeto.transform;
            if (!oww.isPlaying)
            {
                oww.Play();
            }
        }
        
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if(rencoroso == false){
        JugadorPosicion = null;
        }
    }
    public override void Morir()
    {
        GameObject clone = Instantiate(objetoLoot, transform.position, Quaternion.identity);
        if (CasaSpawn != null)
        {
            CasaSpawn.GetComponent<CreadorDeObjetos>().StartCoroutine("TemporizadorSpawn");
        }
        Destroy(gameObject);

    }
}
