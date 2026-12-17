using UnityEngine;
using UnityEngine.UI;

public class AudioMenu : MonoBehaviour
{
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private void Start()
    {
        AudioManager am = AudioManager.Instance;

        // 1) Colocar los sliders en el volumen guardado (sin disparar eventos)
        masterSlider.SetValueWithoutNotify(am.GetMasterVolume());
        musicSlider.SetValueWithoutNotify(am.GetMusicVolume());
        sfxSlider.SetValueWithoutNotify(am.GetSFXVolume());

        // 2) A partir de aqui, mover un slider cambia el volumen
        masterSlider.onValueChanged.AddListener(am.SetMasterVolume);
        musicSlider.onValueChanged.AddListener(am.SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(am.SetSFXVolume);
    }
}
