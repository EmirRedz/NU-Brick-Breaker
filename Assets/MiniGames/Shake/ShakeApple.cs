using UnityEngine;

public class ShakeApple : MonoBehaviour
{
    public float fallSpeed = 9f;
    public float groundY = -3.95f;
    public bool falling;

    void Update()
    {
        if (falling && transform.position.y > groundY)
        {
            transform.position += Vector3.down * fallSpeed * Time.deltaTime;
        }
    }
}
