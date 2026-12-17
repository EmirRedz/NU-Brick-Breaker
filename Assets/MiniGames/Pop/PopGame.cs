using UnityEngine;
using UnityEngine.InputSystem;

public class PopGame : MonoBehaviour
{
    public GameObject balloonPrefab;
    public int count = 5;
    public float rangeX = 7f;
    public float rangeY = 3f;
    public Color[] colors;

    GameObject[] balloons;
    int left;

    void Start()
    {
        balloons = new GameObject[count];
        for (int i = 0; i < count; i++)
        {
            Vector3 position = new Vector3(Random.Range(-rangeX, rangeX), Random.Range(-rangeY, rangeY), 0f);
            // Spawn as a child, so it is removed when the mini-game ends
            balloons[i] = Instantiate(balloonPrefab, position, Quaternion.identity, transform);
            balloons[i].GetComponent<SpriteRenderer>().color = colors[Random.Range(0, colors.Length)];
        }
        left = count;
    }

    void Update()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame)
        {
            return;
        }

        // Find the balloon under the mouse and pop it
        Vector2 mouse = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        for (int i = 0; i < balloons.Length; i++)
        {
            if (balloons[i] != null && balloons[i].GetComponent<Collider2D>().OverlapPoint(mouse))
            {
                Destroy(balloons[i]);
                balloons[i] = null;
                left--;
                if (left <= 0)
                {
                    MiniGameManager.Instance.Win();
                }
                // Only one balloon per click
                return;
            }
        }
    }
}
