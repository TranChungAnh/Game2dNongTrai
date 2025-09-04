using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public bool canMove = true;

    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 moveInput;
    private Vector2 facingDirection = Vector2.down;  // Hướng đang nhìn (mặc định xuống dưới)

    public Vector2 FacingDirection => facingDirection; // Cho phép script khác đọc hướng

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (!canMove)
        {
            rb.velocity = Vector2.zero;
            SetIdleAnimation();
            return;
        }

        // Di chuyển
        Vector2 velocity = moveInput.normalized * moveSpeed;
        rb.velocity = velocity;

        bool isMoving = moveInput.sqrMagnitude > 0.01f;

        if (isMoving)
        {
            // Update hướng khi có input
            facingDirection = moveInput.normalized;
        }

        UpdateAnimations(isMoving);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();

        if (moveInput.sqrMagnitude > 0.01f)
        {
            facingDirection = moveInput.normalized;
            Debug.Log("[OnMove] Facing updated = " + facingDirection);
        }
    }


    private void SetIdleAnimation()
    {
        animator.SetBool("isMoving", false);
        animator.SetBool("isIdle", true);
    }

    private void UpdateAnimations(bool isMoving)
    {
        animator.SetBool("isMoving", isMoving);
        animator.SetBool("isIdle", !isMoving);
        animator.SetFloat("MoveX", facingDirection.x);
        animator.SetFloat("MoveY", facingDirection.y);
    }
}
