using UnityEngine;
using UnityEngine.InputSystem;

// POP! Spawns five balloons in random places. Click them all to win.
// One script takes care of every balloon, so the balloons don't need a script of their own.
// Good example for: spawning many objects and keeping track of them.
public class PopGame : MonoBehaviour
{
    public GameObject balloonPrefab;
    // How many balloons to spawn
    public int count = 5;
    // Balloons appear between -range and range, so they are always on the screen
    public float rangeX = 7f;
    public float rangeY = 3f;
    // Every balloon gets a random colour from this list. Fill it in the Inspector.
    public Color[] colors;

    // Remember every balloon we spawn, so we can check later which one was clicked
    GameObject[] balloons;
    // How many balloons are left to pop
    int left;

    void Start()
    {
        // Make an empty array with room for "count" balloons, then fill it one by one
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
        // The ! means "not". No click in this frame, so stop here.
        if (!Mouse.current.leftButton.wasPressedThisFrame)
        {
            return;
        }

        // Find the balloon under the mouse and pop it.
        // ScreenToWorldPoint turns the mouse position from pixels into world units.
        Vector2 mouse = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        for (int i = 0; i < balloons.Length; i++)
        {
            // null means "nothing". Popped balloons are null, so skip those. This check has to come
            // first: asking a balloon that is gone for its collider would give an error.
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
