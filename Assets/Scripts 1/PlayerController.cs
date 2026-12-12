
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    [Header("Estado")]
    private Rigidbody2D rd;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private float move;
    private bool isGrounded;

    void Awake()
    {
        rd = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (animator == null)
            Debug.LogError("Falta Animator en Player.");

        if (spriteRenderer == null)
            Debug.LogError("Falta Sprite Renderer en Player.");
    }

    void Update()
    {
        // Leer movimiento horizontal
        move = 0f;

        if (Input.GetKey(KeyCode.A))
            move = -1f;

        if (Input.GetKey(KeyCode.D))
            move = 1f;

        // Animaciones Idle y Run
        if (animator != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(move));
        }

        // Cambiar direccion
        if (spriteRenderer != null)
        {
            if (move > 0)
                spriteRenderer.flipX = false;

            else if (move < 0)
                spriteRenderer.flipX = true;
        }

        // Saltar con W o espacio
        if ((Input.GetKeyDown(KeyCode.W) ||
             Input.GetKeyDown(KeyCode.Space)) && isGrounded)
        {
            rd.linearVelocity = new Vector2(
                rd.linearVelocity.x, 0f
            );

            rd.AddForce(
                Vector2.up * jumpForce,
                ForceMode2D.Impulse
            );

            isGrounded = false;

            if (animator != null)
                animator.SetBool("Jump", true);
        }
    }

    void FixedUpdate()
    {
        // Movimiento del Rigidbody
        rd.linearVelocity = new Vector2(
            move * moveSpeed,
            rd.linearVelocity.y
        );
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Suelo"))
        {
            isGrounded = true;

            if (animator != null)
                animator.SetBool("Jump", false);
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Suelo"))
        {
            isGrounded = false;
        }
    }
}
