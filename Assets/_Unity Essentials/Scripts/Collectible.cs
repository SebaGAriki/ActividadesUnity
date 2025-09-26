using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectible : MonoBehaviour
{
    public float rotateSpeed;
    public GameObject onCollectEffect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0, rotateSpeed);
    }
    private void OnTriggerEnter(Collider other)
    {
        //Si el GameObject "other" que colisionó conmigo tiene la etiqueta Player
        if (other.CompareTag("Player"))
        {
            // Destruye el objeto coleccionable 
            Destroy(gameObject);
            // instanciar el efecto de partículas 
            Instantiate(onCollectEffect, transform.position, transform.rotation);
        }
    }
}
