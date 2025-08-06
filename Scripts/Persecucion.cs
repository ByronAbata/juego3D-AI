using UnityEngine;

public class Persecucion : MonoBehaviour
{
    [Header("Configuración de Persecución")]
    public float velocidad = 5f;
    public Transform objetivo;

    [Header("Opciones")]
    public bool mantenerAlturaY = true;
    public bool usarMovimientoSuave = false;

    private float alturaInicial;

    void Start()
    {
        // Guardar la altura inicial
        alturaInicial = transform.position.y;

        // Verificar que el objetivo esté asignado
        if (objetivo == null)
        {
            Debug.LogWarning("No se ha asignado un objetivo para perseguir: " + gameObject.name);
        }
    }

    void Update()
    {
        // Verificar que el objetivo existe
        if (objetivo == null) return;

        if (usarMovimientoSuave)
        {
            MovimientoSuave();
        }
        else
        {
            MovimientoDirecto();
        }
    }

    void MovimientoDirecto()
    {
        // Obtener posición actual
        Vector3 posicionActual = transform.position;
        float x = posicionActual.x;
        float z = posicionActual.z;

        // Perseguir en X
        if (objetivo.position.x > x)
        {
            x += velocidad * Time.deltaTime;
        }
        else if (objetivo.position.x < x)
        {
            x -= velocidad * Time.deltaTime;
        }

        // Perseguir en Z
        if (objetivo.position.z > z)
        {
            z += velocidad * Time.deltaTime;
        }
        else if (objetivo.position.z < z)
        {
            z -= velocidad * Time.deltaTime;
        }

        // Aplicar nueva posición
        float y = mantenerAlturaY ? alturaInicial : posicionActual.y;
        transform.position = new Vector3(x, y, z);
    }

    void MovimientoSuave()
    {
        // Crear posición objetivo manteniendo la altura
        Vector3 destino = new Vector3(
            objetivo.position.x,
            mantenerAlturaY ? alturaInicial : objetivo.position.y,
            objetivo.position.z
        );

        // Mover suavemente hacia el objetivo
        transform.position = Vector3.MoveTowards(transform.position, destino, velocidad * Time.deltaTime);
    }

    // Visualizar el objetivo en el editor
    void OnDrawGizmosSelected()
    {
        if (objetivo != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, objetivo.position);
            Gizmos.DrawWireSphere(objetivo.position, 0.5f);
        }
    }
}