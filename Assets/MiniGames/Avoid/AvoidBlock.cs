using UnityEngine;

// AVOID! One red bar. It flies across the screen, and touching the dot means you lose.
// winOnTimeout is ticked on Avoid.prefab, so surviving until the time runs out is a win.
public class AvoidBlock : MonoBehaviour
{
    public float speed = 6f;
    // 1 = moves right, -1 = moves left. AvoidSpawner sets this when it spawns the bar.
    public float direction = 1f;

    void Update()
    {
        // Vector3.right times -1 points to the left, so this one line works for both directions
        transform.position += Vector3.right * direction * speed * Time.deltaTime;

        // Off the screen, on the left or on the right (Mathf.Abs removes the minus sign).
        // It has to be more than 10, because the bars spawn at 10 and -10.
        if (Mathf.Abs(transform.position.x) > 11f)
        {
            Destroy(gameObject);
        }
    }

    // Unity calls this when another collider touches this one (Spike.cs explains what it needs)
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            MiniGameManager.Instance.Lose();
        }
    }
}
