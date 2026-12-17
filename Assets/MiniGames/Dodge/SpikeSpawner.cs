using UnityEngine;

public class SpikeSpawner : MonoBehaviour
{
    public GameObject spikePrefab;
    public float spawnEvery = 0.35f;
    public float rangeX = 7.5f;

    float timer;

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = spawnEvery;
            Vector3 position = new Vector3(Random.Range(-rangeX, rangeX), 6f, 0f);
            // Spawn as a child, so it is removed when the mini-game ends
            Instantiate(spikePrefab, position, Quaternion.identity, transform);
        }
    }
}
