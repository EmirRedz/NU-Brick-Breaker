using UnityEngine;
using UnityEngine.InputSystem;

// SHAKE! Shake the mouse left and right until all three apples fall from the tree.
// Good example for: using how the mouse moves, instead of where it is.
public class ShakeTree : MonoBehaviour
{
    // The green top of the tree. It tilts when you shake.
    public Transform crown;
    // The apples in the order they fall
    public ShakeApple[] apples;
    // How many shakes it takes to drop one apple
    public int shakesPerApple = 4;
    // Slower movements than this don't count, so a tiny wobble is not a shake
    public float minMouseSpeed = 3f;

    // Shakes since the last apple fell
    int shakes;
    // How many apples have fallen. Also the position of the next apple in the list.
    int dropped;
    // Which way the mouse moved last time: 1 = right, -1 = left
    float lastSide;

    void Update()
    {
        // delta is how far the mouse moved since the last frame, in pixels. We only use left and right.
        float moveX = Mouse.current.delta.ReadValue().x;
        if (Mathf.Abs(moveX) < minMouseSpeed)
        {
            return;
        }

        // One shake = the mouse changes direction.
        // Mathf.Sign turns any number into 1 (moving right) or -1 (moving left).
        float side = Mathf.Sign(moveX);
        if (side != lastSide)
        {
            lastSide = side;
            shakes++;
            // Tilt the tree 4 degrees, to the other side with every shake
            crown.rotation = Quaternion.Euler(0f, 0f, side * 4f);

            // Enough shakes: start counting again and let the next apple fall
            if (shakes >= shakesPerApple)
            {
                shakes = 0;
                apples[dropped].falling = true;
                dropped++;
                if (dropped >= apples.Length)
                {
                    MiniGameManager.Instance.Win();
                }
            }
        }
    }
}
