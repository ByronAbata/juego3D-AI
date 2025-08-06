using UnityEngine;

public class ControlCamara : MonoBehaviour
{
    [Header("Configuración de Cámara")]
    public Transform objetivo;

    [Header("Suavizado (Opcional)")]
    public bool usarSuavizado = true;
    public float velocidadRotacion = 2f;

    void Start()
    {
        // Verificar que el objetivo esté asignado
        if (objetivo == null)
        {
            Debug.LogWarning("No se ha asignado un objetivo a la cámara: " + gameObject.name);
        }
    }

    void Update()
    {
        // Verificar que el objetivo existe antes de usarlo
        if (objetivo == null) return;

        if (usarSuavizado)
        {
            // Rotación suave hacia el objetivo
            Vector3 direccion = objetivo.position - transform.position;
            Quaternion rotacionDeseada = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacionDeseada, velocidadRotacion * Time.deltaTime);
        }
        else
        {
            // Rotación directa (tu código original)
            transform.LookAt(objetivo);
        }
    }
}