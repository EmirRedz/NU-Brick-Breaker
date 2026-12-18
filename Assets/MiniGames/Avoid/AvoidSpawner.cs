using UnityEngine;

// AVOID! Sends in red bars from both sides of the screen.
// It works like SpikeSpawner.cs, but it also tells every bar which way to go.
// Good example for: changing something on an object right after you spawn it.
public class AvoidSpawner : MonoBehaviour
{
    public GameObject blockPrefab;
    // Seconds between two bars. Smaller = more bars = harder.
    public float spawnEvery = 0.4f;
    // Bars appear at a random height between -rangeY and rangeY
    public float rangeY = 3.8f;

    // Seconds left until the next bar
    float timer;

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = spawnEvery;

            // Come in from the left or from the right.
            // Random.Range(0, 2) gives 0 or 1, so it's like flipping a coin.
            float direction = 1f;
            if (Random.Range(0, 2) == 0)
            {
                direction = -1f;
            }
            // Start on the side opposite to where it's going: a bar that moves right starts on the left
            Vector3 position = new Vector3(-10f * direction, Random.Range(-rangeY, rangeY), 0f);
            // Spawn as a child, so it is removed when the mini-game ends.
            // Instantiate gives us back the new object, so we can change it.
            GameObject block = Instantiate(blockPrefab, position, Quaternion.identity, transform);
            // Find the AvoidBlock script on the new bar and set its direction
            block.GetComponent<AvoidBlock>().direction = direction;
        }
    }
}
