using UnityEngine;
using UnityEngine.InputSystem;

// JUMP! The player: press Space to jump over the crates.
// The Rigidbody2D does the hard part. We only give a push up, and gravity pulls the player
// back down. The player never moves left or right: the crates come to the player.
// Good example for: jumping with physics.
public class JumpPlayer : MonoBehaviour
{
    // Higher = bigger jump. How fast you fall is the Gravity Scale on the Rigidbody2D.
    public float jumpSpeed = 11f;
    // The floor. Connected in the Inspector.
    public Collider2D ground;

    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Only jump when standing on the ground. Without the IsTouching check you could press Space
        // in the air and fly away.
        if (Keyboard.current.spaceKey.wasPressedThisFrame && rb.IsTouching(ground))
        {
            // Velocity is speed with a direction: 0 sideways, jumpSpeed up.
            // No Time.deltaTime here, because the physics engine already takes care of that.
            rb.linearVelocity = new Vector2(0f, jumpSpeed);
        }
    }
}
