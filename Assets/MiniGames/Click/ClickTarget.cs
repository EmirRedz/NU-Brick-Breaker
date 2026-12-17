using UnityEngine;
using UnityEngine.InputSystem;

public class ClickTarget : MonoBehaviour
{
    public int clicksNeeded = 3;
    public float speed = 4f;
    public float limitX = 7.5f;
    public float limitY = 3.5f;

    Vector2 direction;
    int clicks;
    Collider2D col;

    void Start()
    {
        col = GetComponent<Collider2D>();
        direction = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
        if (direction == Vector2.zero)
        {
            direction = Vector2.one.normalized;
        }
    }

    void Update()
    {
        // Bounce around the screen
        Vector3 position = transform.position;
        position.x += direction.x * speed * Time.deltaTime;
        position.y += direction.y * speed * Time.deltaTime;
        if (Mathf.Abs(position.x) > limitX)
        {
            direction.x = -direction.x;
        }
        if (Mathf.Abs(position.y) > limitY)
        {
            direction.y = -direction.y;
        }
        position.x = Mathf.Clamp(position.x, -limitX, limitX);
        position.y = Mathf.Clamp(position.y, -limitY, limitY);
        transform.position = position;

        // Was the target clicked?
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mouse = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            if (col.OverlapPoint(mouse))
            {
                clicks++;
                transform.localScale = transform.localScale * 0.85f;
                if (clicks >= clicksNeeded)
                {
                    MiniGameManager.Instance.Win();
                }
            }
        }
    }
}
