using UnityEngine;

public class Intercepcion : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject objetivo;
    public GameObject prediccion;

    [Header("Configuración")]
    public float velocidad = 5f;
    public float suavizadoRotacion = 2f;

    // Variables para cálculos
    private Vector3 miPosAnterior;
    private Vector3 objPosAnterior;
    private Vector3 posPrediccion;

    void Start()
    {
        // Validaciones básicas
        if (objetivo == null)
        {
            Debug.LogError("Falta asignar objetivo en " + gameObject.name);
            enabled = false;
            return;
        }

        // Inicializar posiciones
        miPosAnterior = transform.position;
        objPosAnterior = objetivo.transform.position;
    }

    void Update()
    {
        // Calcular velocidades
        Vector3 miVelocidad = (transform.position - miPosAnterior) / Time.deltaTime;
        Vector3 velObjetivo = (objetivo.transform.position - objPosAnterior) / Time.deltaTime;

        // Actualizar posiciones anteriores
        miPosAnterior = transform.position;
        objPosAnterior = objetivo.transform.position;

        // Calcular intercepción
        Vector3 distancia = objetivo.transform.position - transform.position;
        Vector3 velRelativa = velObjetivo - miVelocidad;

        // Calcular tiempo y posición de intercepción
        if (velRelativa.magnitude > 0.01f)
        {
            float tiempo = distancia.magnitude / velRelativa.magnitude;
            posPrediccion = objetivo.transform.position + (velObjetivo * tiempo);
        }
        else
        {
            posPrediccion = objetivo.transform.position;
        }

        // Mantener altura actual
        posPrediccion.y = transform.position.y;

        // Rotar suavemente hacia la predicción
        Vector3 direccion = (posPrediccion - transform.position).normalized;
        if (direccion != Vector3.zero)
        {
            Quaternion rotacion = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacion, suavizadoRotacion * Time.deltaTime);
        }

        // Mover hacia adelante
        transform.Translate(Vector3.forward * velocidad * Time.deltaTime);

        // Actualizar visualización de predicción
        if (prediccion != null)
        {
            prediccion.transform.position = posPrediccion;
        }
    }

    // Visualización para debugging (opcional)
   
}