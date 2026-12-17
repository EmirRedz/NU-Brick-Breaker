using UnityEngine;

public class Spike : MonoBehaviour
{
    public float fallSpeed = 7f;

    void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        if (transform.position.y < -6f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            MiniGameManager.Instance.Lose();
        }
    }
}
