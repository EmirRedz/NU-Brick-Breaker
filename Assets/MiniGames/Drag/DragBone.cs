using UnityEngine;
using UnityEngine.InputSystem;

public class DragBone : MonoBehaviour
{
    public Collider2D dog;

    Collider2D col;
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
        Vector2 mouse = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        // Pick the bone up when you click on it, drop it when you let go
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
            transform.position = new Vector3(mouse.x, mouse.y, 0f);
            if (dog.OverlapPoint(mouse))
            {
                MiniGameManager.Instance.Win();
            }
        }
    }
}
