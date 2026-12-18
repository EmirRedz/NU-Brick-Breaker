using UnityEngine;

// JUMP! One crate. It slides to the left, and touching the player means you lose.
// It is the same idea as Spike.cs, but sideways.
public class JumpCrate : MonoBehaviour
{
    public float speed = 7f;

    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;

        // Past the left edge of the screen, so remove it
        if (transform.position.x < -10f)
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
