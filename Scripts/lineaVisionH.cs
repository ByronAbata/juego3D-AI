using UnityEngine;

public class lineaVisionH : MonoBehaviour
{
    public float velocidad = 5f; // Velocidad de movimiento
    public Transform objetivo; // Objetivo a perseguir
    void Start()
    {

    }

    void Update()
    {
        Vector3 punto = objetivo.position-transform.position; // Calcular la dirección hacia el objetivo
        Vector3 vision = transform.position - punto; // Calcular la dirección de la visión
        vision.y = objetivo.position.y; // Asegurar que la visión esté en el mismo plano Y que el objetivo

        transform.LookAt(vision); 
        transform.Translate(Vector3.forward * velocidad * Time.deltaTime);
    }
}
