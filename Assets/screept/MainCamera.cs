
using UnityEngine;
using UnityEngine.InputSystem;

public class MainCamera : MonoBehaviour
{
    public Rigidbody personajeRigidbody;

    public float sensibilidadRaton = 10f;

    private InputSystem_Actions accionesInput;

    private void Awake()
    {
        accionesInput = new InputSystem_Actions();
        accionesInput.Enable();
    }

    private void LateUpdate()
    {
        // Seguir la posición del personaje sin heredar su rotación
        transform.position = personajeRigidbody.position
                           - new Vector3(0, -1, 0);

        // Obtener el movimiento del ratón
        float movimientoHorizontalRaton = Mouse.current.delta.x.ReadValue();
        float movimientoVerticalRaton = -Mouse.current.delta.y.ReadValue();

        // Aplicar la rotación al Pivot
        transform.localEulerAngles +=
            new Vector3(movimientoVerticalRaton, movimientoHorizontalRaton, 0)
            * sensibilidadRaton * Time.deltaTime;
    }
}
