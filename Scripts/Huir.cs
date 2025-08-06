using UnityEngine;

public class Huir : MonoBehaviour
{
    [Header("Configuración de Huida")]
    public float velocidad = 5f;
    public Transform objetivo; // De quien huir

    [Header("Restricciones")]
    public bool mantenerAlturaY = true;

    [Header("Configuración Avanzada")]
    public float distanciaMinima = 2f; // Distancia mínima antes de empezar a huir
    public bool soloHuirCuandoCerca = false; // Solo huir cuando esté cerca

    private float alturaInicial;

    void Start()
    {
        // Guardar la altura inicial
        alturaInicial = transform.position.y;

        // Verificar que el objetivo esté asignado
        if (objetivo == null)
        {
            Debug.LogWarning("No se ha asignado un objetivo del cual huir: " + gameObject.name);
        }
    }

    void Update()
    {
        // Verificar que el objetivo existe
        if (objetivo == null) return;

        // Obtener posición actual
        Vector3 posicionActual = transform.position;
        Vector3 nuevaPosicion = posicionActual;

        // Calcular distancia si está configurado para huir solo cuando esté cerca
        if (soloHuirCuandoCerca)
        {
            float distancia = Vector3.Distance(posicionActual, objetivo.position);
            if (distancia > distanciaMinima)
            {
                return; // No huir si está lejos
            }
        }

        // Huir en X (dirección opuesta)
        if (objetivo.position.x > posicionActual.x)
        {
            nuevaPosicion.x -= velocidad * Time.deltaTime; // Alejarse hacia la izquierda
        }
        else if (objetivo.position.x < posicionActual.x)
        {
            nuevaPosicion.x += velocidad * Time.deltaTime; // Alejarse hacia la derecha
        }

        // Huir en Z (dirección opuesta)
        if (objetivo.position.z > posicionActual.z)
        {
            nuevaPosicion.z -= velocidad * Time.deltaTime; // Alejarse hacia atrás
        }
        else if (objetivo.position.z < posicionActual.z)
        {
            nuevaPosicion.z += velocidad * Time.deltaTime; // Alejarse hacia adelante
        }

        // Mantener altura inicial si está activado
        if (mantenerAlturaY)
        {
            nuevaPosicion.y = alturaInicial;
        }

        // Aplicar la nueva posición al transform
        transform.position = nuevaPosicion;
    }

    // Método opcional para visualizar la distancia mínima en el editor
    void OnDrawGizmosSelected()
    {
        if (objetivo != null && soloHuirCuandoCerca)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, distanciaMinima);
        }
    }
}