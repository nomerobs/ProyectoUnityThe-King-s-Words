using UnityEngine;
using UnityEngine.UI;

public class SensibilitySlider : MonoBehaviour
{
    private Slider slider;

    public MainCamera sensibility;

    void Start()
    {
        slider = GetComponent<Slider>();

        slider.value  = sensibility.sensibilidadRaton;

        slider.onValueChanged.AddListener(ActualizarValor);
    }

    void ActualizarValor(float nuevoValor)
    {
        sensibility.sensibilidadRaton = nuevoValor;
    }
}
