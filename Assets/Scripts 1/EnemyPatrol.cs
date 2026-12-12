
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 2f;
    private bool movingRight = true;

    [Header("Detector de suelo")]
    public Transform groundCheck;
    public float groundDistance = 0.5f;
    public float forwardOffset = 0.4f;

    [Header("Detector de paredes")]
    public float wallDistance = 0.2f;

    [Header("Capas")]
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Collider2D enemyCollider;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyCollider = GetComponent<Collider2D>();

        if (rb == null)
            Debug.LogError("Falta Rigidbody2D en el enemigo.");

        if (enemyCollider == null)
            Debug.LogError("Falta Collider2D en el enemigo.");
    }

    void FixedUpdate()
    {
        if (rb == null || enemyCollider == null)
            return;

        Vector2 direction = movingRight
            ? Vector2.right
            : Vector2.left;

        // DETECTOR DE PARED
        Vector2 wallOrigin = new Vector2(
            movingRight
                ? enemyCollider.bounds.max.x + 0.02f
                : enemyCollider.bounds.min.x - 0.02f,
            enemyCollider.bounds.center.y
        );

        RaycastHit2D wallInfo = Physics2D.Raycast(
            wallOrigin,
            direction,
            wallDistance,
            groundLayer
        );

        bool wallDetected = wallInfo.collider != null;

        // DETECTOR DE VACIO
        bool groundDetected = true;

        if (groundCheck != null)
        {
            Vector2 groundOrigin =
                (Vector2)groundCheck.position +
                direction * forwardOffset;

            RaycastHit2D groundInfo = Physics2D.Raycast(
                groundOrigin,
                Vector2.down,
                groundDistance,
                groundLayer
            );

            groundDetected = groundInfo.collider != null;

            Debug.DrawRay(
                groundOrigin,
                Vector2.down * groundDistance,
                groundDetected ? Color.green : Color.red
            );
        }

        // CAMBIAR DIRECCION UNA SOLA VEZ
        if (wallDetected || !groundDetected)
        {
            Flip();
        }

        // MOVIMIENTO
        float movement = movingRight ? speed : -speed;

        rb.linearVelocity = new Vector2(
            movement,
            rb.linearVelocity.y
        );

        Debug.DrawRay(
            wallOrigin,
            direction * wallDistance,
            wallDetected ? Color.red : Color.yellow
        );
    }

    void Flip()
    {
        movingRight = !movingRight;

        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}

