
using UnityEngine;

public class CamaraDistancia : MonoBehaviour
{
    public Camera camaraPrincipal;

    public float distanciaMaximaCamara = 3f;
    public float radioDeteccionObstaculos = 0.2f;

    private void LateUpdate()
    {
        // Dirección desde el Pivot hacia la cámara
        Vector3 direccionCamara = -transform.forward;

        RaycastHit informacionObstaculo;

        // Detectar obstáculos entre el Pivot y la cámara
        if (Physics.SphereCast(
            transform.position,
            radioDeteccionObstaculos,
            direccionCamara,
            out informacionObstaculo,
            distanciaMaximaCamara))
        {
            // Calcular la distancia segura
            float distanciaCamara = Mathf.Max(
                0.1f,
                informacionObstaculo.distance - radioDeteccionObstaculos
            );

            camaraPrincipal.transform.localPosition =
                Vector3.back * distanciaCamara;
        }
        else
        {
            // Recuperar la distancia máxima
            camaraPrincipal.transform.localPosition =
                Vector3.back * distanciaMaximaCamara;
        }
    }
}
