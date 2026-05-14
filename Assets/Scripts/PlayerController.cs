using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float forwardSpeed = 10f;
    public float laneDistance = 3f;
    public float laneChangeSpeed = 10f;

    private int desiredLane = 1;

    [Header("Jump")]
    public float jumpForce = 12f;
    public float gravity = -25f;

    private Vector3 velocity;

    [Header("Slide / Crouch")]
    public float slideDuration = 1f;
    public float crouchHeight = 1f;
    public float normalHeight = 2f;

    private bool isSliding = false;
    private bool isJumping = false;
    private bool isCrouching = false;

    [Header("Animaciones")]
    public string runAnim = "Armature_001|Correr";
    public string jumpAnim = "Armature_001|Saltar";
    public string crouchAnim = "Armature_001|Agachar";

    private Animator animator;
    private CharacterController controller;

    public AudioClip jumpSound;

    private AudioSource audioSource;
    

    void Start()
    {

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        else
        {
            Debug.LogWarning("⚠️ Ya hay un AudioSource en Player, se usará ese para reproducir el sonido de salto");
        }

        if (GameManager.Instance != null)
        {
            forwardSpeed = GameManager.Instance.playerSpeed;
        }

        controller = GetComponent<CharacterController>();
        if (controller == null)
        {
            controller = gameObject.AddComponent<CharacterController>();
        }
        controller.height = normalHeight;
        controller.center = new Vector3(0f, normalHeight / 2f, 0f);

        animator = GetComponentInChildren<Animator>();

        if (controller == null) Debug.LogError("❌ No hay CharacterController en Player");
        if (animator == null) Debug.LogError("❌ No hay Animator en Player ni en sus hijos");
    }

    void Update()
    {
        if (controller == null || animator == null) return;

        HandleLaneMovement();
        HandleJump();
        HandleSlide();
        HandleCrouch();
        ApplyGravity();
        MovePlayer();
        HandleAnimations();
    }

    // ─── Movimiento ───────────────────────────────────────────────

    void MovePlayer()
    {
        Vector3 move = Vector3.forward * forwardSpeed;

        // Posición X objetivo del carril
        float targetX = (desiredLane - 1) * laneDistance;

        // Mover suavemente hacia el carril objetivo
        float newX = Mathf.MoveTowards(transform.position.x, targetX, laneChangeSpeed * Time.deltaTime);
        move.x = (newX - transform.position.x) / Time.deltaTime;

        move.y = velocity.y;

        controller.Move(move * Time.deltaTime);
    }

    void HandleLaneMovement()
    {
        if (Input.GetKeyDown(KeyCode.A))
            desiredLane = Mathf.Clamp(desiredLane - 1, 0, 2);

        if (Input.GetKeyDown(KeyCode.D))
            desiredLane = Mathf.Clamp(desiredLane + 1, 0, 2);
    }

    // ─── Salto ────────────────────────────────────────────────────

    void HandleJump()
    {
        if (controller.isGrounded && velocity.y <= 0)
        {
            if (isJumping)
            {
                // Aterrizó
                isJumping = false;
                animator.speed = 1f;
                animator.Play(runAnim, 0, 0f);
            }

            if (Input.GetKeyDown(KeyCode.Space) && !isCrouching)
            {
                velocity.y = jumpForce;
                isJumping = true;
                animator.speed = 1f;
                animator.Play(jumpAnim, 0, 0f);
                if (AudioManager.Instance.sfxEnabled &&
                audioSource != null &&
                jumpSound != null
                )
                {
                    audioSource.PlayOneShot(jumpSound);
                }
                else if (audioSource == null)
                {
                    Debug.LogWarning("⚠️ No hay AudioSource en Player para reproducir el sonido de salto");
                }
                else if (jumpSound == null)
                {
                    Debug.LogWarning("⚠️ No hay AudioClip asignado para el sonido de salto en Player");
                }
            }
        }
    }

    void ApplyGravity()
    {
        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        velocity.y += gravity * Time.deltaTime;
    }

    // ─── Slide / Agacharse ────────────────────────────────────────

    void HandleSlide()
    {
        // Slide con S (comportamiento original del Código 1)
        if (Input.GetKeyDown(KeyCode.S) && !isSliding && !isCrouching)
            StartCoroutine(Slide());
    }

    System.Collections.IEnumerator Slide()
    {
        isSliding = true;
        isCrouching = true;

        controller.height = crouchHeight;
        controller.center = new Vector3(0f, crouchHeight / 2f, 0f);

        animator.speed = 1f;
        animator.Play(crouchAnim, 0, 0f);

        yield return new WaitForSeconds(slideDuration);

        controller.height = normalHeight;
        controller.center = new Vector3(0f, normalHeight / 2f, 0f);

        animator.speed = 1f;
        animator.Rebind();
        animator.Play(runAnim, 0, 0f);

        isSliding = false;
        isCrouching = false;
    }

    void HandleCrouch()
    {
        // Agacharse con DownArrow (comportamiento del Código 2)
        if (Input.GetKeyDown(KeyCode.DownArrow) && controller.isGrounded && !isJumping && !isSliding)
        {
            isCrouching = true;
            controller.height = crouchHeight;
            controller.center = new Vector3(0f, crouchHeight / 2f, 0f);
            animator.speed = 1f;
            animator.Play(crouchAnim, 0, 0f);
        }

        if (isCrouching && !isSliding)
        {
            AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
            bool animTerminada = info.IsName(crouchAnim) && info.normalizedTime >= 0.95f;

            if (animTerminada)
            {
                animator.speed = 0f; // Congelar en último frame

                if (!Input.GetKey(KeyCode.DownArrow))
                {
                    isCrouching = false;
                    controller.height = normalHeight;
                    controller.center = new Vector3(0f, normalHeight / 2f, 0f);
                    animator.speed = 1f;
                    animator.Rebind();
                    animator.Play(runAnim, 0, 0f);
                }
            }
        }
    }

    // ─── Animaciones ──────────────────────────────────────────────

    void HandleAnimations()
    {
        if (isJumping)
        {
            animator.speed = 1f;
            animator.Play(jumpAnim);
        }
    }
}