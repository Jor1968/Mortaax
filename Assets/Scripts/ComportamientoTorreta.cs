using UnityEngine;

public class ComportamientoTorreta : ComportamientoObjetoBase
{
    public GameObject cañon;
    public GameObject proyectil;
    public GameObject objetoLoot;
    public AudioSource golpeMetal;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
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
        public override void Morir()
    {
        GameObject clone = Instantiate(objetoLoot, transform.position, Quaternion.identity);
        Destroy(gameObject);

    }
}
