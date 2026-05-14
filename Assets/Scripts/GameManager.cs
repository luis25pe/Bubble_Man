using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Modo")]
    public bool infiniteMode = false;

    [Header("Nivel")]
    public int currentLevel = 1;

    [Header("Dificultad")]
    public float playerSpeed = 10f;

    public int obstacleAmount = 3;

    public int powerUpAmount = 2;

    void Update()
    {
        if (infiniteMode)
        {
            playerSpeed += Time.deltaTime * 0.02f;
        }
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ConfigureGame()
    {
        switch (currentLevel)
        {
            case 1:

                playerSpeed = 10f;

                obstacleAmount = 2;

                powerUpAmount = 4;

                break;

            case 2:

                playerSpeed = 14f;

                obstacleAmount = 4;

                powerUpAmount = 3;

                break;

            case 3:

                playerSpeed = 18f;

                obstacleAmount = 6;

                powerUpAmount = 2;

                break;
        }
    }
}