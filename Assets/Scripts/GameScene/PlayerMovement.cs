using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private CapsuleCollider2D capsuleCollider2D;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform feetPos;
    [SerializeField] private float groundDistance = 0.25f;
    [SerializeField] private float jumpTime = 0.3f;

    private bool isGrounded = false;
    private bool isJumping= false;
    private float jumpTimer;
    private Animator animator;

    private void Start()
    { 
        capsuleCollider2D = GetComponent<CapsuleCollider2D>();
        animator = GetComponent<Animator>();
    }

    private void Update() 
    {
        isGrounded = Physics2D.OverlapCircle(feetPos.position, groundDistance, groundLayer);

        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            isJumping = true;
            rb.linearVelocity = Vector2.up * jumpForce;
            
        }

        if (isJumping && Input.GetButton("Jump")) 
        {
            if (jumpTimer < jumpTime)
            {
                rb.linearVelocity = Vector2.up * jumpForce;
                jumpTimer += Time.deltaTime;
                animator.SetBool("Jumping", true);
            }
            else
            {
                isJumping = false;
            }
            
        }
        if (isGrounded == true)
            {
                animator.SetBool("Jumping", false);
            }

        if (Input.GetButtonUp("Jump"))
        {
            isJumping = false;
            jumpTimer = 0;
        }    
// slide down test
        if (isGrounded && Input.GetButtonDown("Crouch"))
        {
            capsuleCollider2D.size = new Vector2(1f, 1.0f);

            capsuleCollider2D.offset = new Vector2(-0.09617183f, -0.4f);
            animator.SetBool("Sliding", true);
        }
        if (Input.GetButtonUp("Crouch"))
        {
            capsuleCollider2D.size = new Vector2(1f, 2.0f);
            capsuleCollider2D.offset = new Vector2(-0.09617183f, -0.0293859f);
            animator.SetBool("Sliding", false);
        }
    }
}
    