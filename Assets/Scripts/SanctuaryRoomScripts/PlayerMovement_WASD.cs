using UnityEngine;

public class PlayerMovement_WASD : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private CapsuleCollider2D capsuleCollider2D;
    [SerializeField] private float moveSpeed = 5f;

    private float moveInput;
    private Animator animator;

    private void Start()
    {
        capsuleCollider2D = GetComponent<CapsuleCollider2D>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        if (moveInput > 0)
        {
            animator.SetBool("IsRunningRight", true);
            animator.SetBool("IsRunningLeft", false);
        }
        else if (moveInput < 0)
        {
            animator.SetBool("IsRunningRight", false);
            animator.SetBool("IsRunningLeft", true);
        }
        else
        {
            animator.SetBool("IsRunningRight", false);
            animator.SetBool("IsRunningLeft", false);
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }
}
