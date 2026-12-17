using UnityEngine;

public class CatchApple : MonoBehaviour
{
    public float fallSpeed = 3.5f;
    public float rangeX = 7f;

    void Start()
    {
        // Drop from a new spot every time
        transform.position = new Vector3(Random.Range(-rangeX, rangeX), 5.5f, 0f);
    }

    void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        // It hit the floor: missed it
        if (transform.position.y < -5.5f)
        {
            MiniGameManager.Instance.Lose();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            MiniGameManager.Instance.Win();
        }
    }
}
