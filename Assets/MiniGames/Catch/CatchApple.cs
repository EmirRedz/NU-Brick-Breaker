using UnityEngine;

// CATCH! The falling apple. Touching the basket wins, hitting the floor loses.
// Good example for: a game that can call both Win() and Lose().
public class CatchApple : MonoBehaviour
{
    public float fallSpeed = 3.5f;
    // The apple starts somewhere between -rangeX and rangeX
    public float rangeX = 7f;

    void Start()
    {
        // Drop from a new spot every time, just above the top of the screen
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

    // Unity calls this by itself when another collider touches this one. It only works when
    // one of the two colliders has "Is Trigger" ticked and one of the objects has a Rigidbody2D.
    // Here the apple is the trigger and the basket has the Rigidbody2D.
    void OnTriggerEnter2D(Collider2D other)
    {
        // The basket has the "Player" tag
        if (other.CompareTag("Player"))
        {
            MiniGameManager.Instance.Win();
        }
    }
}
