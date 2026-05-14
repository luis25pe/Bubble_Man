using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;

    public GameObject creditsPanel;

    public GameObject optionsPanel;

    [Header("Audio")]
    public AudioClip clickSound;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    void PlayClickSound()
    {
        if (
            AudioManager.Instance.sfxEnabled &&
            audioSource != null &&
            clickSound != null
        )
        {
            audioSource.PlayOneShot(clickSound);
        }
    }

    // -------------------
    // PLAY
    // -------------------

    public void PlayLevel1()
    {
        PlayClickSound();

        Debug.Log("Jugando Nivel 1");

        GameManager.Instance.currentLevel = 1;

        GameManager.Instance.infiniteMode = false;

        GameManager.Instance.ConfigureGame();

        SceneManager.LoadScene("GameScene");
    }

    public void PlayLevel2()
    {
        PlayClickSound();

        Debug.Log("Jugando Nivel 2");

        GameManager.Instance.currentLevel = 2;

        GameManager.Instance.infiniteMode = false;

        GameManager.Instance.ConfigureGame();

        SceneManager.LoadScene("GameScene");
    }

    public void PlayLevel3()
    {
        PlayClickSound();

        Debug.Log("Jugando Nivel 3");

        GameManager.Instance.currentLevel = 3;

        GameManager.Instance.infiniteMode = false;

        GameManager.Instance.ConfigureGame();

        SceneManager.LoadScene("GameScene");
    }

    public void PlayInfinite()
    {
        PlayClickSound();

        Debug.Log("Modo Infinito");

        GameManager.Instance.infiniteMode = true;

        SceneManager.LoadScene("GameScene");
    }

    // -------------------
    // CREDITS
    // -------------------

    public void OpenCredits()
    {
        PlayClickSound();

        Debug.Log("Abriendo Créditos");

        mainMenuPanel.SetActive(false);

        optionsPanel.SetActive(false);

        creditsPanel.SetActive(true);
    }

    // -------------------
    // OPTIONS
    // -------------------

    public void OpenOptions()
    {
        PlayClickSound();

        Debug.Log("Abriendo Opciones");

        mainMenuPanel.SetActive(false);

        creditsPanel.SetActive(false);

        optionsPanel.SetActive(true);
    }

    // -------------------
    // BACK
    // -------------------

    public void BackToMenu()
    {
        PlayClickSound();

        Debug.Log("Volviendo al Menú Principal");

        creditsPanel.SetActive(false);

        optionsPanel.SetActive(false);

        mainMenuPanel.SetActive(true);
    }

    // -------------------
    // EXIT
    // -------------------

    public void ExitGame()
    {
        PlayClickSound();

        Debug.Log("Salir");

        Application.Quit();
    }
}