using UnityEngine;

public class VerJugador : MonoBehaviour
{
    public float velocidad = 5f; // Velocidad de movimiento
    public Transform objetivo; // Objetivo a perseguir
    public float rangoVision = 50f; // Rango de visión
    public float rangoFOV = 30f; // Ángulo de visión en grados
    public float distanciaJugador = 0f; // Distancia del jugador al que se puede ver
    public float angulo = 0f;
    private Vector3 JugadorDesdeIA;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        bool visto = false;
        distanciaJugador = Vector3.SqrMagnitude(transform.position - objetivo.position); 
        if(distanciaJugador <= (rangoVision * rangoVision))
        {
            JugadorDesdeIA = objetivo.position-transform.position;
            angulo =Vector3.Angle(transform.forward, JugadorDesdeIA);
            if(angulo <= rangoFOV)
            {
                visto = true;

            }
        }
        if (visto)
        {
            Debug.Log("Veo al jugador");
        }
        else
        {
            Debug.Log("no veo al jugador");

        }
    }
}
