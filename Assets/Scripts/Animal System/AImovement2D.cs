using UnityEngine;

[RequireComponent(typeof(Animator))]
public class AImovement2D : MonoBehaviour
{
    private Vector2 direction;
    private float stateTimer;
    private float speed = 1f;

    private Animator animator;

    private enum State { Idle, Walk }
    private State currentState = State.Idle;

    // Raycast config
    [SerializeField] private float rayDistance = 0.5f;
    [SerializeField] private LayerMask obstacleLayer;

    // 🔹 Idle & Walk random range
    [Header("Idle Settings")]
    [SerializeField] private float idleMin = 2f;
    [SerializeField] private float idleMax = 5f;

    [Header("Walk Settings")]
    [SerializeField] private float walkMin = 3f;
    [SerializeField] private float walkMax = 6f;

    // 4 hướng cố định
    private readonly Vector2[] fourDirections = new Vector2[]
    {
        Vector2.up,
        Vector2.down,
        Vector2.left,
        Vector2.right
    };

    void Start()
    {
        speed = GetComponent<Animal>().data.moveSpeed;
        animator = GetComponent<Animator>();

        SetState(State.Idle);
    }

    void Update()
    {
        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0)
        {
            if (currentState == State.Idle)
                SetState(State.Walk);
            else
                SetState(State.Idle);
        }

        if (currentState == State.Walk && direction != Vector2.zero)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, rayDistance, obstacleLayer);

            if (hit.collider != null)
            {
                Debug.Log($"{name} gặp vật cản: {hit.collider.name}");
                SetState(State.Idle); // dừng ngay lập tức
            }
            else
            {
                transform.Translate(direction * speed * Time.deltaTime);
            }
        }

        UpdateAnimation();
    }

    private void SetState(State newState)
    {
        currentState = newState;

        if (newState == State.Idle)
        {
            // 🔹 Random thời gian idle
            stateTimer = Random.Range(idleMin, idleMax);
            animator.SetBool("IsWalking", false);
        }
        else if (newState == State.Walk)
        {
            // 🔹 Random thời gian walk
            stateTimer = Random.Range(walkMin, walkMax);
            direction = fourDirections[Random.Range(0, fourDirections.Length)];
            animator.SetBool("IsWalking", true);
        }
    }

    private void UpdateAnimation()
    {
        animator.SetFloat("MoveX", direction.x);
        animator.SetFloat("MoveY", direction.y);
    }

    public void PlayProduceAnimation()
    {
        animator.SetTrigger("Produce");
    }

    private void OnDrawGizmos()
    {
        if (currentState == State.Walk && direction != Vector2.zero)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, (Vector2)transform.position + direction.normalized * rayDistance);
            Gizmos.DrawSphere((Vector2)transform.position + direction.normalized * rayDistance, 0.05f);
        }
    }
}
