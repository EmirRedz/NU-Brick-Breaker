using UnityEngine;
using UnityEngine.InputSystem;

public class AvoidDot : MonoBehaviour
{
    void Update()
    {
        // Follow the mouse
        Vector2 mouse = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        transform.position = new Vector3(mouse.x, mouse.y, 0f);
    }
}
