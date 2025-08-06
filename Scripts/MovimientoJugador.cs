using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoJugador : MonoBehaviour
{
    public float velocidad = 15;
    public float velAngular = 60;

    private Keyboard keyboard;

    void Start()
    {
        keyboard = Keyboard.current;
    }

    void Update()
    {
        if (keyboard == null) return;

        if (keyboard.aKey.isPressed)
        {
            transform.Rotate(new Vector3(0, -velAngular * Time.deltaTime, 0));
        }
        if (keyboard.dKey.isPressed)
        {
            transform.Rotate(new Vector3(0, velAngular * Time.deltaTime, 0));
        }
        if (keyboard.wKey.isPressed)
        {
            transform.Translate(new Vector3(0, 0, velocidad * Time.deltaTime));
        }
        if (keyboard.sKey.isPressed)
        {
            transform.Translate(new Vector3(0, 0, -velocidad * Time.deltaTime));
        }
    }
}