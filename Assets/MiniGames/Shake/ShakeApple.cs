using UnityEngine;

// SHAKE! One apple in the tree. It hangs still until ShakeTree.cs sets "falling" to true.
public class ShakeApple : MonoBehaviour
{
    public float fallSpeed = 9f;
    // The height where the apple stops, so it lands on the grass
    public float groundY = -3.95f;
    // Public, so that ShakeTree can change it
    public bool falling;

    void Update()
    {
        // && means "and": fall only if it was shaken loose AND it isn't on the ground yet
        if (falling && transform.position.y > groundY)
        {
            transform.position += Vector3.down * fallSpeed * Time.deltaTime;
        }
    }
}
