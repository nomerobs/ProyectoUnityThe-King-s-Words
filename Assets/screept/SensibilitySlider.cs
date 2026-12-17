using UnityEngine;
using UnityEngine.UI;

public class SensibilitySlider : MonoBehaviour
{
    private MainCamera sensibility;
    private GameManager manager;


    private Slider slider;
    private void Awake()
    {
        manager = FindFirstObjectByType<GameManager>();
    }
    void Start()
    {
        slider = GetComponent<Slider>();

        slider.value = manager.sensibilidadRespaldo;


        slider.onValueChanged.AddListener(ActualizarValor);
    }

    void ActualizarValor(float nuevoValor)
    {
        manager.sensibilidadRespaldo = nuevoValor;
        sensibility = GetComponent<MainCamera>();
        if (sensibility != null)
        {
            sensibility.sensibilidadRaton = manager.sensibilidadRespaldo;
        }
    }
}