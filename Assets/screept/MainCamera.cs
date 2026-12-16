
using UnityEngine;
using UnityEngine.InputSystem;

public class MainCamera : MonoBehaviour
{
    public GameObject personaje;

    public float sensibilidadRaton = 10f;

    private InputSystem_Actions accionesInput;

    private void Awake()
    {
        accionesInput = new InputSystem_Actions();
        accionesInput.Enable();
    }

    private void LateUpdate()
    {
        transform.position = personaje.transform.position - new Vector3(0, -1, 0);

        if (accionesInput.Player.W.IsPressed())
        {
            float objetivoX = personaje.transform.localEulerAngles.x - 60;
            float objetivoY = personaje.transform.localEulerAngles.y;

            float x = Mathf.LerpAngle(transform.localEulerAngles.x, objetivoX, 5 * Time.deltaTime);
            float y = Mathf.LerpAngle(transform.localEulerAngles.y, objetivoY, 5 * Time.deltaTime);

            transform.localEulerAngles = new Vector3(x, y, 0);
        }
        else
        {
            // Obtener el movimiento del ratón
            float movimientoHorizontalRaton = Mouse.current.delta.x.ReadValue();
            float movimientoVerticalRaton = -Mouse.current.delta.y.ReadValue();

            // Aplicar la rotación al Pivot
            transform.localEulerAngles +=
                new Vector3(movimientoVerticalRaton, movimientoHorizontalRaton, 0)
                * sensibilidadRaton * Time.deltaTime;
        }
    }
}
