using UnityEngine;
using UnityEngine.SceneManagement;

public class movimiento : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;

    [Header("Salto")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float jumpForce = 11f;
    [SerializeField] private float fallMultiplier = 4.5f;
    [SerializeField] private float lowJumpMultiplier = 5.5f;
    [SerializeField] private float fallLimit = -5f;
    [SerializeField] private LayerMask sueloLayer;

    private float playerHeight;
    private float xPosLastFrame;

    private void Start()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        playerHeight = spriteRenderer.bounds.extents.y;
    }

    private void Update()
    {
        HandleMovement();
        FlipCharacterX();
        HandleJump();
        CheckFallLimit();
    }

    private void HandleMovement()
    {
        float input = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(input * speed, rb.velocity.y);
        animator.SetBool("isRunning", input != 0);
    }

    private void FlipCharacterX()
    {
        if (transform.position.x > xPosLastFrame)
        {
            spriteRenderer.flipX = false;
        }
        else if (transform.position.x < xPosLastFrame)
        {
            spriteRenderer.flipX = true;
        }
        xPosLastFrame = transform.position.x;
    }

    private void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && GetIsGrounded())
        {
            // Salta con la fuerza actual
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);

            // Aumenta la fuerza del salto para la próxima vez
            jumpForce += 2f;

            // Límite para que no sea exagerado
            if (jumpForce > 25f)
                jumpForce = 25f;
        }

        // caída más rápida
        if (rb.velocity.y < 0)
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
        else if (rb.velocity.y > 0 && !Input.GetKey(KeyCode.Space))
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.deltaTime;
        }
    }


    private bool GetIsGrounded()
    {
        return Physics2D.Raycast(transform.position, Vector2.down, playerHeight + 0.2f, sueloLayer);
    }

    private void CheckFallLimit()
    {
        if (transform.position.y < fallLimit)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private void OnDrawGizmos()
    {
        if (spriteRenderer != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, transform.position + Vector3.down * (playerHeight + 0.2f));
        }
    }
}
