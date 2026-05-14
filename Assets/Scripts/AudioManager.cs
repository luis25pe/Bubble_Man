using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource musicSource;

    [Header("Estado")]
    public bool musicEnabled = true;

    public bool sfxEnabled = true;

    public float musicVolume = 0.5f;

    void Awake()
    {
        // Singleton
        if (Instance == null)
        {
            Instance = this;

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);

            return;
        }

        LoadSettings();
    }

    void Start()
    {
        ApplySettings();
    }

    // -------------------
    // APPLY
    // -------------------

    public void ApplySettings()
    {
        if (musicSource != null)
        {
            musicSource.volume = musicVolume;

            musicSource.mute = !musicEnabled;
        }
    }

    // -------------------
    // MUSIC
    // -------------------

    public void SetMusic(bool enabled)
    {
        musicEnabled = enabled;

        ApplySettings();

        SaveSettings();
    }

    // -------------------
    // SFX
    // -------------------

    public void SetSFX(bool enabled)
    {
        sfxEnabled = enabled;

        SaveSettings();
    }

    // -------------------
    // VOLUME
    // -------------------

    public void SetMusicVolume(float volume)
    {
        musicVolume = volume;

        ApplySettings();

        SaveSettings();
    }

    // -------------------
    // SAVE
    // -------------------

    void SaveSettings()
    {
        PlayerPrefs.SetInt("MusicEnabled", musicEnabled ? 1 : 0);

        PlayerPrefs.SetInt("SFXEnabled", sfxEnabled ? 1 : 0);

        PlayerPrefs.SetFloat("MusicVolume", musicVolume);

        PlayerPrefs.Save();
    }

    // -------------------
    // LOAD
    // -------------------

    void LoadSettings()
    {
        musicEnabled =
            PlayerPrefs.GetInt("MusicEnabled", 1) == 1;

        sfxEnabled =
            PlayerPrefs.GetInt("SFXEnabled", 1) == 1;

        musicVolume =
            PlayerPrefs.GetFloat("MusicVolume", 0.5f);
    }
}