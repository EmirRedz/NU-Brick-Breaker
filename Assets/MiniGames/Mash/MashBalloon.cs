using UnityEngine;
using UnityEngine.InputSystem;

// MASH! Press Space again and again to blow up the balloon. 10 presses wins.
// Good example for: counting key presses. One of the shortest mini-games, so a good first read.
public class MashBalloon : MonoBehaviour
{
    public int pressesNeeded = 10;
    // How much bigger the balloon gets with every press
    public float growPerPress = 0.2f;

    // How many times Space was pressed so far
    int presses;

    void Update()
    {
        // wasPressedThisFrame is true only once per press, so holding Space down doesn't help.
        // You have to let go and press again.
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            presses++;
            // Blow the balloon up a little more
            transform.localScale = transform.localScale + new Vector3(growPerPress, growPerPress, 0f);
            if (presses >= pressesNeeded)
            {
                MiniGameManager.Instance.Win();
            }
        }
    }
}
