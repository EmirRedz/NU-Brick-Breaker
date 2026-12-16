using UnityEngine;
using UnityEngine.InputSystem;

public class Paddle : MonoBehaviour
{
    public float speed = 12f;
    public float limitX = 7.3f;

    Rigidbody2D rb;
    float move;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Read input every frame
        move = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
            move = -1f;
        }
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            move = 1f;
        }
    }

    void FixedUpdate()
    {
        // Move with physics, and stay between the walls
        Vector2 position = rb.position;
        position.x += move * speed * Time.fixedDeltaTime;
        position.x = Mathf.Clamp(position.x, -limitX, limitX);
        rb.MovePosition(position);
    }
}
