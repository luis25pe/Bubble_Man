using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsManager : MonoBehaviour
{
    public Toggle musicToggle;

    public Toggle sfxToggle;

    public Slider musicSlider;

    void Start()
    {
        // Estado inicial
        musicToggle.isOn =
            AudioManager.Instance.musicEnabled;

        sfxToggle.isOn =
            AudioManager.Instance.sfxEnabled;

        musicSlider.value =
            AudioManager.Instance.musicVolume;

        // Eventos
        musicToggle.onValueChanged.AddListener(SetMusic);

        sfxToggle.onValueChanged.AddListener(SetSFX);

        musicSlider.onValueChanged.AddListener(SetVolume);
    }

    public void SetMusic(bool enabled)
    {
        AudioManager.Instance.SetMusic(enabled);
    }

    public void SetSFX(bool enabled)
    {
        AudioManager.Instance.SetSFX(enabled);
    }

    public void SetVolume(float volume)
    {
        AudioManager.Instance.SetMusicVolume(volume);
    }
}