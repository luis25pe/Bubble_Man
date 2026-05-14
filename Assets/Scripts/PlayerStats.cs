using UnityEngine;
using System.Collections;

public class PlayerStats : MonoBehaviour
{
    [Header("Audio")]
    public AudioClip coinSound;

    private AudioSource audioSource;

    [Header("Vidas")]
    public int maxLives = 3;
    public int currentLives;

    [Header("Monedas")]
    public int coins = 0;

    [Header("Invencibilidad")]
    public bool isInvincible = false;

    [Header("Velocidad")]
    public float speedBoost = 20f;
    public float boostDuration = 5f;

    private PlayerController movement;

    private UIManager ui;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        currentLives = maxLives;

        ui = FindObjectOfType<UIManager>();

        movement = GetComponent<PlayerController>();
    }

    public void AddCoin()
    {
        coins++;

        if (
            AudioManager.Instance.sfxEnabled &&
            coinSound != null
        )
        {
            audioSource.PlayOneShot(coinSound);
        }

        Debug.Log("🪙 Monedas: " + coins);
    }

    public void AddLife()
    {
        if (currentLives < maxLives)
        {
            currentLives++;

            Debug.Log("❤️ Vida extra: " + currentLives);
        }
    }

    public void TakeDamage()
    {
        if (isInvincible)
            return;

        currentLives--;

        Debug.Log("💥 Vida restante: " + currentLives);

        if (currentLives <= 0)
        {
            Debug.Log("☠ GAME OVER");
        }
    }

    public IEnumerator Shield(float duration)
    {
        isInvincible = true;

        ui.ShowShield(true);

        Debug.Log("🛡 Invencible");

        yield return new WaitForSeconds(duration);

        isInvincible = false;

        ui.ShowShield(false);

        Debug.Log("❌ Fin escudo");
    }

    public IEnumerator SpeedBoost()
    {
        isInvincible = true;

        ui.ShowSpeed(true);

        float originalSpeed = movement.forwardSpeed;

        movement.forwardSpeed = speedBoost;

        Debug.Log("⚡ SPEED BOOST");

        yield return new WaitForSeconds(boostDuration);

        movement.forwardSpeed = originalSpeed;

        isInvincible = false;

        ui.ShowSpeed(false);

        Debug.Log("⚡ Fin boost");
    }
}