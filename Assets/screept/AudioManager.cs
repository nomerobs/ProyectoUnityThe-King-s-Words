using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// AudioManager: va como componente en el objeto GameManager.
/// Contiene todos los audios del juego y los normaliza con el AudioMixer (Master / Music / SFX).
/// </summary>
public class AudioManager : MonoBehaviour
{
    // ------------------------------------------------------------
    // SINGLETON
    // ------------------------------------------------------------
    public static AudioManager Instance { get; private set; }

    // ------------------------------------------------------------
    // TIPOS DE AUDIO
    // ------------------------------------------------------------
    public enum SoundType { Music, SFX }

    [Serializable]
    public class Sound
    {
        public string name;
        public AudioClip clip;
        public SoundType type = SoundType.SFX;

        [Range(0f, 1f)] public float volume = 1f;   // volumen base del clip (iguala clips entre si)
        [Range(0.1f, 3f)] public float pitch = 1f;
        public bool loop = false;
    }

    // ------------------------------------------------------------
    // REFERENCIAS (Inspector)
    // ------------------------------------------------------------
    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private AudioMixerGroup musicGroup;
    [SerializeField] private AudioMixerGroup sfxGroup;

    [Header("Nombres de los parametros EXPUESTOS en el mixer")]
    [SerializeField] private string masterParam = "Master";
    [SerializeField] private string musicParam = "Music";
    [SerializeField] private string sfxParam = "SFX";   // renombra 'MyExposedParam 2' a 'SFX'

    [Header("Biblioteca de audios")]
    [SerializeField] private List<Sound> sounds = new List<Sound>();

    [Header("Ajustes")]
    [SerializeField] private int sfxPoolSize = 10;

    private const string PREF_PREFIX = "Audio_";

    // ------------------------------------------------------------
    // INTERNOS
    // ------------------------------------------------------------
    private readonly Dictionary<string, Sound> library = new Dictionary<string, Sound>();
    private readonly List<AudioSource> sfxPool = new List<AudioSource>();
    private AudioSource musicSource;
    private string currentMusic;

    // ------------------------------------------------------------
    // CICLO DE VIDA
    // ------------------------------------------------------------
    private void Awake()
    {
        // Si ya hay uno, se elimina solo este componente (no el GameManager entero)
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;

        BuildLibrary();
        CreateAudioSources();

    }

    private void Start()
    {
        LoadVolumes();
        Instance.Play("MusicBase");
    }

    // ------------------------------------------------------------
    // INICIALIZACION
    // ------------------------------------------------------------
    private void BuildLibrary()
    {
        library.Clear();
        foreach (Sound s in sounds)
        {
            if (string.IsNullOrEmpty(s.name) || s.clip == null)
            {
                Debug.LogWarning("[Audio] Hay un sonido sin nombre o sin clip en la lista.");
                continue;
            }

            if (library.ContainsKey(s.name))
            {
                Debug.LogWarning($"[Audio] Nombre duplicado: '{s.name}'");
                continue;
            }

            library.Add(s.name, s);
        }
    }

    private void CreateAudioSources()
    {
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.outputAudioMixerGroup = musicGroup;

        for (int i = 0; i < sfxPoolSize; i++)
        {
            sfxPool.Add(CreatePooledSource());
        }
    }

    private AudioSource CreatePooledSource()
    {
        AudioSource src = gameObject.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.outputAudioMixerGroup = sfxGroup;
        return src;
    }

    // ------------------------------------------------------------
    // REPRODUCCION
    // ------------------------------------------------------------

    /// <summary>Reproduce un sonido por nombre. Si es musica, la manda al canal de musica.</summary>
    public void Play(string soundName)
    {
        if (!TryGetSound(soundName, out Sound s)) return;

        if (s.type == SoundType.Music)
        {
            PlayMusic(soundName);
            return;
        }

        AudioSource src = GetFreeSource();
        src.clip = s.clip;
        src.volume = s.volume;
        src.pitch = s.pitch;
        src.loop = s.loop;
        src.Play();
    }

    /// <summary>Efecto de un solo disparo (no se corta con otros). Ideal para golpes, monedas, pasos...</summary>
    public void PlayOneShot(string soundName)
    {
        if (!TryGetSound(soundName, out Sound s)) return;

        AudioSource src = GetFreeSource();
        src.pitch = s.pitch;
        src.PlayOneShot(s.clip, s.volume);
    }

    public void PlayMusic(string soundName)
    {
        if (!TryGetSound(soundName, out Sound s)) return;
        if (currentMusic == soundName && musicSource.isPlaying) return;

        currentMusic = soundName;
        musicSource.clip = s.clip;
        musicSource.volume = s.volume;
        musicSource.pitch = s.pitch;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
        currentMusic = null;
    }

    public void PauseMusic() => musicSource.Pause();
    public void ResumeMusic() => musicSource.UnPause();

    public void StopAllSFX()
    {
        foreach (AudioSource src in sfxPool) src.Stop();
    }

    // ------------------------------------------------------------
    // VOLUMENES (sliders: Min 0.0001, Max 1)
    // ------------------------------------------------------------
    public void SetMasterVolume(float v) => SetVolume(masterParam, v);
    public void SetMusicVolume(float v) => SetVolume(musicParam, v);
    public void SetSFXVolume(float v) => SetVolume(sfxParam, v);

    public float GetMasterVolume() => GetVolume(masterParam);
    public float GetMusicVolume() => GetVolume(musicParam);
    public float GetSFXVolume() => GetVolume(sfxParam);

    private void SetVolume(string param, float linear)
    {
        linear = Mathf.Clamp(linear, 0.0001f, 1f);

        // Lineal (0-1) a decibelios (-80 a 0)
        if (!mixer.SetFloat(param, Mathf.Log10(linear) * 20f))
        {
            Debug.LogWarning($"[Audio] El parametro '{param}' no esta expuesto en el mixer.");
            return;
        }

        PlayerPrefs.SetFloat(PREF_PREFIX + param, linear);
    }

    private float GetVolume(string param)
    {
        return PlayerPrefs.GetFloat(PREF_PREFIX + param, 1f);
    }

    private void LoadVolumes()
    {
        SetMasterVolume(GetVolume(masterParam));
        SetMusicVolume(GetVolume(musicParam));
        SetSFXVolume(GetVolume(sfxParam));
    }

    // ------------------------------------------------------------
    // UTILIDADES
    // ------------------------------------------------------------
    private bool TryGetSound(string soundName, out Sound s)
    {
        if (!library.TryGetValue(soundName, out s))
        {
            Debug.LogWarning($"[Audio] No existe el sonido '{soundName}'");
            return false;
        }
        return true;
    }

    private AudioSource GetFreeSource()
    {
        foreach (AudioSource src in sfxPool)
        {
            if (!src.isPlaying) return src;
        }

        AudioSource extra = CreatePooledSource();
        sfxPool.Add(extra);
        return extra;
    }
}