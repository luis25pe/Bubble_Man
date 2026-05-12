using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float forwardSpeed = 8f;
    public float jumpForce    = 12f;
    public float gravity      = -25f;

    [Header("Agacharse")]
    public float crouchHeight = 1f;
    public float normalHeight = 2f;

    [Header("Animaciones")]
    public string runAnim    = "Armature_001|Correr";
    public string jumpAnim   = "Armature_001|Saltar";
    public string crouchAnim = "Armature_001|Agachar";

    private Animator            animator;
    private CharacterController cc;
    private float               verticalVelocity = 0f;
    private bool                isJumping   = false;
    private bool                isCrouching = false;

    void Start()
    {
        cc       = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();

        if (cc == null)       Debug.LogError("❌ No hay CharacterController en Player");
        if (animator == null) Debug.LogError("❌ No hay Animator en Player ni en sus hijos");
    }

    void Update()
    {
        if (cc == null || animator == null) return;

        HandleMovement();
        HandleJump();
        HandleCrouch();
        HandleAnimations();
    }

    void HandleMovement()
    {
        Vector3 move = new Vector3(0f, verticalVelocity, forwardSpeed);
        cc.Move(move * Time.deltaTime);
    }

    void HandleJump()
{
    if (cc.isGrounded && verticalVelocity <= 0)
    {
        verticalVelocity = -2f;

        if (isJumping)
        {
            // Aterrizó de verdad
            isJumping = false;
            animator.speed = 1f;
            animator.Play(runAnim, 0, 0f);
        }

        if (Input.GetKeyDown(KeyCode.Space) && !isCrouching)
        {
            verticalVelocity = jumpForce;
            isJumping = true;
            animator.speed = 1f;
            animator.Play(jumpAnim, 0, 0f);
        }
    }
    else
    {
        verticalVelocity += gravity * Time.deltaTime;
    }
}


    void HandleCrouch()
{
    if (Input.GetKeyDown(KeyCode.DownArrow) && cc.isGrounded && !isJumping)
    {
        isCrouching = true;
        cc.height = crouchHeight;
        cc.center = new Vector3(0f, crouchHeight / 2f, 0f);
        animator.speed = 1f;
        animator.Play(crouchAnim, 0, 0f);
    }

    if (isCrouching)
    {
        AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
        bool animTerminada = info.IsName(crouchAnim) && info.normalizedTime >= 0.95f;

        if (animTerminada)
        {
            animator.speed = 0f; // congelar en último frame

            // Regresar a correr cuando sueltes la tecla
            // Usamos !GetKey en vez de GetKeyUp para no perder el evento
            if (!Input.GetKey(KeyCode.DownArrow))
            {
                isCrouching = false;
                cc.height = normalHeight;
                cc.center = new Vector3(0f, normalHeight / 2f, 0f);
                animator.speed = 1f;
                animator.Rebind();
                animator.Play(runAnim, 0, 0f);
            }
        }
    }
}

void HandleAnimations()
{
    if (isJumping)
    {
        animator.speed = 1f;
        animator.Play(jumpAnim);
    }
}
}