using UnityEngine;

public class AvoidSpawner : MonoBehaviour
{
    public GameObject blockPrefab;
    public float spawnEvery = 0.4f;
    public float rangeY = 3.8f;

    float timer;

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = spawnEvery;

            // Come in from the left or from the right
            float direction = 1f;
            if (Random.Range(0, 2) == 0)
            {
                direction = -1f;
            }
            Vector3 position = new Vector3(-10f * direction, Random.Range(-rangeY, rangeY), 0f);
            // Spawn as a child, so it is removed when the mini-game ends
            GameObject block = Instantiate(blockPrefab, position, Quaternion.identity, transform);
            block.GetComponent<AvoidBlock>().direction = direction;
        }
    }
}
