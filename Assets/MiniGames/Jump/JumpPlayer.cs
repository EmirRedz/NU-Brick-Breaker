using UnityEngine;
using UnityEngine.InputSystem;

public class JumpPlayer : MonoBehaviour
{
    public float jumpSpeed = 11f;
    public Collider2D ground;

    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Only jump when standing on the ground
        if (Keyboard.current.spaceKey.wasPressedThisFrame && rb.IsTouching(ground))
        {
            rb.linearVelocity = new Vector2(0f, jumpSpeed);
        }
    }
}
