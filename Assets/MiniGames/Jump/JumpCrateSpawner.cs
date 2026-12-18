using UnityEngine;

// JUMP! Sends in a new crate from the right, with a random wait in between.
// The random wait stops the player from jumping to a fixed rhythm.
public class JumpCrateSpawner : MonoBehaviour
{
    public GameObject cratePrefab;
    // The shortest and longest wait between two crates, in seconds.
    // If minTime is too short, the player can't land before the next crate arrives.
    public float minTime = 1.1f;
    public float maxTime = 1.8f;

    // Starts at 0.6, so the player gets a moment before the first crate
    float timer = 0.6f;

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            // Wait a random time before the next crate
            timer = Random.Range(minTime, maxTime);
            // transform.position is where this spawner stands: just off the right side of the screen.
            // Spawn as a child, so it is removed when the mini-game ends.
            Instantiate(cratePrefab, transform.position, Quaternion.identity, transform);
        }
    }
}
