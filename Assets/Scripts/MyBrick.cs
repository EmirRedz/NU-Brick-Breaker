using UnityEngine;

// YOUR BRICK: make a brick that does something new.
// Ideas: it moves side to side, it explodes, it speeds the ball up, it changes colour when hit.
// How to use it:
//   1. Duplicate the Brick prefab and rename it.
//   2. Remove the Brick script from it and add this script instead.
//   3. Keep the "Brick" tag if the player must break it to win.
public class MyBrick : MonoBehaviour
{
    public int points = 20;

    bool broken;

    void Update()
    {
        // Something that happens every frame, for example moving
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Ball") || broken)
        {
            return;
        }

        // What happens when the ball hits it? Write your idea here.

        broken = true;
        GameManager.Instance.BrickBroken(points);
        Destroy(gameObject);
    }
}
