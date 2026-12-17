using UnityEngine;

public class ShootDuck : MonoBehaviour
{
    public float speed = 5f;
    public float limitX = 7.5f;

    float direction = 1f;

    void Start()
    {
        // Start somewhere new, flying left or right
        Vector3 position = transform.position;
        position.x = Random.Range(-limitX, limitX);
        transform.position = position;
        if (Random.Range(0, 2) == 0)
        {
            direction = -1f;
        }
    }

    void Update()
    {
        Vector3 position = transform.position;
        position.x += direction * speed * Time.deltaTime;
        if (Mathf.Abs(position.x) > limitX)
        {
            direction = -direction;
            position.x = Mathf.Clamp(position.x, -limitX, limitX);
        }
        transform.position = position;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<ShootBullet>() != null)
        {
            MiniGameManager.Instance.Win();
        }
    }
}
