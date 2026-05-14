using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void PlayLevel1()
    {
        GameManager.Instance.currentLevel = 1;

        GameManager.Instance.infiniteMode = false;

        GameManager.Instance.ConfigureGame();

        SceneManager.LoadScene("GameScene");
    }

    public void PlayLevel2()
    {
        GameManager.Instance.currentLevel = 2;

        GameManager.Instance.infiniteMode = false;

        GameManager.Instance.ConfigureGame();

        SceneManager.LoadScene("GameScene");
    }

    public void PlayLevel3()
    {
        GameManager.Instance.currentLevel = 3;

        GameManager.Instance.infiniteMode = false;

        GameManager.Instance.ConfigureGame();

        SceneManager.LoadScene("GameScene");
    }

    public void PlayInfinite()
    {
        GameManager.Instance.infiniteMode = true;

        SceneManager.LoadScene("GameScene");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}