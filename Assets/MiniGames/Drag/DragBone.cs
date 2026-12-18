using UnityEngine;
using UnityEngine.InputSystem;

// DRAG! Hold the mouse button on the bone and drag it to the dog.
// Good example for: drag and drop.
public class DragBone : MonoBehaviour
{
    // The dog's collider. Connected in the Inspector.
    public Collider2D dog;

    Collider2D col;
    // true while the player is holding the bone
    bool dragging;

    void Start()
    {
        col = GetComponent<Collider2D>();
        // The bone starts on the left and the dog sits on the right
        transform.position = new Vector3(Random.Range(-7f, -4f), Random.Range(-3f, 3f), 0f);
        dog.transform.position = new Vector3(Random.Range(4f, 7f), Random.Range(-3f, 3f), 0f);
    }

    void Update()
    {
        // Where the mouse is, turned from screen pixels into world units
        Vector2 mouse = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        // Pick the bone up when you click on it, drop it when you let go.
        // wasPressedThisFrame is only true at the moment of the click, so you have to click
        // on the bone itself. Moving over it with the button already down doesn't count.
        if (Mouse.current.leftButton.wasPressedThisFrame && col.OverlapPoint(mouse))
        {
            dragging = true;
        }
        if (!Mouse.current.leftButton.isPressed)
        {
            dragging = false;
        }

        if (dragging)
        {
            // While it is held, the bone goes where the mouse goes
            transform.position = new Vector3(mouse.x, mouse.y, 0f);
            // The mouse (with the bone) is over the dog. You don't even have to let go.
            if (dog.OverlapPoint(mouse))
            {
                MiniGameManager.Instance.Win();
            }
        }
    }
}
