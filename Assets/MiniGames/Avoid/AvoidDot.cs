using UnityEngine;
using UnityEngine.InputSystem;

// AVOID! The player's dot: it is always exactly where the mouse is.
// Good example for: following the mouse. The bars check if they hit the dot, so there is
// no Lose() in this script.
public class AvoidDot : MonoBehaviour
{
    void Update()
    {
        // Follow the mouse. Its position is in pixels on the screen, so ScreenToWorldPoint
        // turns it into world units first.
        Vector2 mouse = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        // Keep z at 0, because this is a 2D game
        transform.position = new Vector3(mouse.x, mouse.y, 0f);
    }
}
