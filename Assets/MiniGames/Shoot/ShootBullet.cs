using UnityEngine;

public class ShootBullet : MonoBehaviour
{
    public float speed = 12f;

    void Start()
    {
        GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0f, speed);
    }

    void Update()
    {
        if (transform.position.y > 6f)
        {
            Destroy(gameObject);
        }
    }
}
