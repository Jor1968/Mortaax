using UnityEngine;
using System.Collections;

public class ComportamientoExplosivo : ComportamientoObjetoBase
{
    public GameObject Explosion;
    public Rigidbody2D cuerpo;
    public AudioSource siseoMecha;
    public AudioSource boom;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        /*if (!siseoMecha.isPlaying)
            {
                siseoMecha.Play();
            }
        */
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void explotar()
    {
        if (!boom.isPlaying)
            {
                boom.Play();
            }
        //cuerpo.bodyType = RigidbodyType2D.Static;
        cuerpo.mass = 500;
        cuerpo.constraints = RigidbodyConstraints2D.FreezeAll;
        Explosion.SetActive(true);
        StartCoroutine("EmpezarConteoBorrar");
        
        
    }
}
