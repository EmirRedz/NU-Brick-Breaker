using UnityEngine;

public class JumpCrateSpawner : MonoBehaviour
{
    public GameObject cratePrefab;
    public float minTime = 1.1f;
    public float maxTime = 1.8f;

    float timer = 0.6f;

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            // Wait a random time before the next crate
            timer = Random.Range(minTime, maxTime);
            // Spawn as a child, so it is removed when the mini-game ends
            Instantiate(cratePrefab, transform.position, Quaternion.identity, transform);
        }
    }
}
