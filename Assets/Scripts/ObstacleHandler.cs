using UnityEngine;
using System.Collections;

public class ObstacleHandler : MonoBehaviour
{
    [Header("Animación")]
    public string deathAnim = "Armature_001|Muerte";

    [Header("Partículas")]
    public GameObject burbujas;

    [Header("Configuración")]
    public string obstacleTag = "Vidrio";

    private bool isDead = false;

    private PlayerController playerController;
    private Animator animator;
    private PlayerStats stats;

    public AudioClip deathSound;

    void Start()
    {
        playerController = GetComponent<PlayerController>();

        animator = GetComponentInChildren<Animator>();

        stats = GetComponent<PlayerStats>();

        if (playerController == null)
            Debug.LogError("❌ No se encontró PlayerController");

        if (animator == null)
            Debug.LogError("❌ No se encontró Animator");

        if (stats == null)
            Debug.LogError("❌ No se encontró PlayerStats");
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (!isDead && hit.gameObject.CompareTag(obstacleTag))
        {
            StartCoroutine(HandleHit());
        }
    }

    IEnumerator HandleHit()
    {
        isDead = true;

        // Quitar vida
        stats.TakeDamage();

        Debug.Log("💥 Vida restante: " + stats.currentLives);

        // Si aún tiene vidas
        if (stats.currentLives > 0)
        {
            Debug.Log("🛡 Inmunidad temporal");

            yield return new WaitForSeconds(1f);

            isDead = false;
        }
        else
        {
            StartCoroutine(HandleDeath());
        }
    }

    IEnumerator HandleDeath()
    {
        Debug.Log("☠ GAME OVER");

        // Desactivar movimiento
        playerController.enabled = false;

        GetComponent<CharacterController>().enabled = false;

        if (AudioManager.Instance.sfxEnabled && deathSound != null)
        {
            AudioSource.PlayClipAtPoint(
                deathSound,
                transform.position
            );
        }

        // Animación muerte
        animator.speed = 1f;

        animator.Play(deathAnim, 0, 0f);

        // Esperar duración animación
        float clipLength = GetClipLength(deathAnim);

        yield return new WaitForSeconds(clipLength);

        // Partículas
        Vector3 posicion = transform.position;

        gameObject.SetActive(false);

        if (burbujas != null)
        {
            Instantiate(
                burbujas,
                posicion,
                Quaternion.identity
            );
        }
    }

    float GetClipLength(string clipName)
    {
        foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip.name == clipName)
            {
                return clip.length;
            }
        }

        return 1f;
    }
}