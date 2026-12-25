using UnityEngine;

public class PlayerMovement2D : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 3f;
    public bool canMove = true;

    [Header("Animation Settings")]
    public Animator animator;
    public Transform visuals;

    private Rigidbody2D rb;
    private float moveInp;
    private Vector3 visualsBaseScale;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (visuals == null && animator != null)
            visuals = animator.transform;

        if (visuals != null)
            visualsBaseScale = visuals.localScale;
    }

    void Update()
    {
        if (!canMove)
        {
            moveInp = 0f;

            if (animator != null)
                animator.SetFloat("Speed", 0f);

            return;
        }

        moveInp = Input.GetAxisRaw("Horizontal");

        HandleFlip();

        if (animator != null)
            animator.SetFloat("Speed", Mathf.Abs(moveInp) * speed);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            moveInp * speed,
            rb.linearVelocity.y
        );
    }

    void HandleFlip()
    {
        if (visuals == null || Mathf.Abs(moveInp) < 0.01f)
            return;

        float sign = Mathf.Sign(moveInp);

        visuals.localScale = new Vector3(
            Mathf.Abs(visualsBaseScale.x) * sign,
            visualsBaseScale.y,
            visualsBaseScale.z
        );
    }
}
