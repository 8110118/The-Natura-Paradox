using Unity.VisualScripting;
using UnityEngine;

public class nioraMovement : MonoBehaviour
{
    public float moveSpeed = 2f;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private float moveInput;
    public bool isInteracting = false;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    // Update is called once per frame
    private void Update()
    {
        if (isInteracting)
        {
            moveInput = 0f;
            if (animator != null) animator.SetBool("isWalking", false);
            return;
        }
        moveInput = Input.GetAxisRaw("Horizontal");
        bool isMoving = Mathf.Abs(moveInput) > 0.01f;
        if (animator != null)
            {
                animator.SetBool("isWalking", isMoving);
            }

        if (spriteRenderer != null)
            {
                if (moveInput > 0.01f) spriteRenderer.flipX = false;
                else if (moveInput < -0.01f) spriteRenderer.flipX = true;
            }
    }

    private void FixedUpdate()
    {
        if (rb != null)
            {
                rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
            }
    }

    private void OnDisable()
    {
        moveInput = 0f;
        if (rb != null) rb.linearVelocity = Vector2.zero;
        if (animator != null) animator.SetBool("isWalking", false);
    }
}
