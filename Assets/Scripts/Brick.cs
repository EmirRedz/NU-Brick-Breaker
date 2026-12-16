using UnityEngine;

public class Brick : MonoBehaviour
{
    public int hits = 1;
    public int points = 10;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Ball") || hits <= 0)
        {
            return;
        }

        hits--;
        if (hits <= 0)
        {
            GameManager.Instance.BrickBroken(points);
            Destroy(gameObject);
        }
    }
}
