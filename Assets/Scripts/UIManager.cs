using UnityEngine;
using UnityEngine.UI;
using TMPro;

using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Vidas")]
    public Image[] hearts;

    [Header("PowerUps")]
    public GameObject shieldIcon;
    public GameObject speedIcon;

    [Header("Game Over")]
    public GameObject gameOverPanel;

    [Header("Texto UI")]
    public TMP_Text finalScoreText;
    public TMP_Text coinsText;
    public TMP_Text distanceText;

    [Header("Referencias del jugador")]
    public PlayerStats playerStats;
    public Transform player;

    void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        if (shieldIcon != null) shieldIcon.SetActive(false);

        if (speedIcon != null) speedIcon.SetActive(false);

        if (playerStats == null)
            playerStats = FindObjectOfType<PlayerStats>();

        if (player == null && playerStats != null)
            player = playerStats.transform;
    }

    void Update()
    {
        UpdateCoins();
        UpdateDistance();
        UpdateLives();
        CheckGameOver();
    }

    void UpdateCoins()
    {
        if (coinsText != null && playerStats != null)
            coinsText.text = playerStats.coins.ToString();
    }

    void UpdateDistance()
    {
        if (distanceText == null || player == null) return;

        int distance = Mathf.FloorToInt(player.position.z);
        distanceText.text = distance + "m";
    }

    void UpdateLives()
    {
        if (hearts == null || playerStats == null) return;

        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] != null)
                hearts[i].enabled = i < playerStats.currentLives;
        }
    }

    void CheckGameOver()
    {
        if (playerStats == null) return;

        if (playerStats.currentLives <= 0)
        {
            if (gameOverPanel != null) gameOverPanel.SetActive(true);

            int score = playerStats.coins + (player != null ? Mathf.FloorToInt(player.position.z) : 0);

            if (finalScoreText != null)
                finalScoreText.text = "Score: " + score;
        }
    }

    public void ShowShield(bool active)
    {
        if (shieldIcon != null) shieldIcon.SetActive(active);
    }

    public void ShowSpeed(bool active)
    {
        if (speedIcon != null) speedIcon.SetActive(active);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

}