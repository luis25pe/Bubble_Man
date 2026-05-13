using UnityEngine;
using System.Collections;

public class PlayerStats : MonoBehaviour
{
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

    void Start()
    {
        currentLives = maxLives;

        movement = GetComponent<PlayerController>();
    }

    public void AddCoin()
    {
        coins++;

        Debug.Log("🪙 Monedas: " + coins);
    }

    public void AddLife()
    {
        currentLives++;

        Debug.Log("❤️ Vida extra: " + currentLives);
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

        Debug.Log("🛡 Invencible");

        yield return new WaitForSeconds(duration);

        isInvincible = false;

        Debug.Log("❌ Fin escudo");
    }

    public IEnumerator SpeedBoost()
    {
        isInvincible = true;

        float originalSpeed = movement.forwardSpeed;

        movement.forwardSpeed = speedBoost;

        Debug.Log("⚡ SPEED BOOST");

        yield return new WaitForSeconds(boostDuration);

        movement.forwardSpeed = originalSpeed;

        isInvincible = false;

        Debug.Log("⚡ Fin boost");
    }
}