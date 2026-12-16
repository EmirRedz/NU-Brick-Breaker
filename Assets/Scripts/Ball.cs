using UnityEngine;
using UnityEngine.InputSystem;

public class Ball : MonoBehaviour
{
    public float speed = 8f;
    public Transform paddle;

    Rigidbody2D rb;
    bool launched;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (launched)
        {
            return;
        }

        // Sit on top of the paddle until Space is pressed
        transform.position = paddle.position + new Vector3(0f, 0.5f, 0f);

        if (Keyboard.current.spaceKey.wasPressedThisFrame && !GameManager.Instance.isGameOver)
        {
            launched = true;
            Vector2 direction = new Vector2(Random.Range(-0.5f, 0.5f), 1f);
            rb.linearVelocity = direction.normalized * speed;
        }
    }

    void FixedUpdate()
    {
        if (!launched)
        {
            return;
        }

        // Keep the same speed, and never fly almost flat
        Vector2 direction = rb.linearVelocity.normalized;
        if (Mathf.Abs(direction.y) < 0.2f)
        {
            if (direction.y < 0f)
            {
                direction.y = -0.2f;
            }
            else
            {
                direction.y = 0.2f;
            }
        }
        rb.linearVelocity = direction.normalized * speed;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Paddle"))
        {
            // Left edge of the paddle: go left. Middle: go straight up.
            float offset = transform.position.x - collision.transform.position.x;
            float halfWidth = collision.collider.bounds.size.x / 2f;
            Vector2 direction = new Vector2(offset / halfWidth, 1f);
            rb.linearVelocity = direction.normalized * speed;
        }
    }

    public void ResetBall()
    {
        launched = false;
        rb.linearVelocity = Vector2.zero;
    }
}
