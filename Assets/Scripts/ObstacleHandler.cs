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

    void Start()
    {
        playerController = GetComponent<PlayerController>();
        animator         = GetComponentInChildren<Animator>();
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (!isDead && hit.gameObject.CompareTag(obstacleTag))
            StartCoroutine(HandleDeath());
    }

    IEnumerator HandleDeath()
    {
        isDead = true;

        playerController.enabled = false;
        GetComponent<CharacterController>().enabled = false;

        animator.speed = 1f;
        animator.Play(deathAnim, 0, 0f);

        float clipLength = GetClipLength(deathAnim);
        yield return new WaitForSeconds(clipLength);

        Vector3 posicion = transform.position;
        gameObject.SetActive(false);

        if (burbujas != null)
            Instantiate(burbujas, posicion, Quaternion.identity);
    }

    float GetClipLength(string clipName)
    {
        foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            if (clip.name == clipName) return clip.length;

        return 1f;
    }
}