using UnityEngine;

public class AvoidBlock : MonoBehaviour
{
    public float speed = 6f;
    // 1 = moves right, -1 = moves left
    public float direction = 1f;

    void Update()
    {
        transform.position += Vector3.right * direction * speed * Time.deltaTime;

        if (Mathf.Abs(transform.position.x) > 11f)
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
