using UnityEngine;

public class lineaVisionP : MonoBehaviour
{
    public float velocidad = 5f; // Velocidad de movimiento
    public Transform objetivo; // Objetivo a perseguir
    void Start()
    {
        
    }

    void Update()
    {
        transform.LookAt(objetivo); // Orientar hacia el objetivo
        transform.Translate(Vector3.forward * velocidad * Time.deltaTime); // Mover hacia adelante
    }
}
