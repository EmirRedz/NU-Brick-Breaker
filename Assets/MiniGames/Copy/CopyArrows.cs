using UnityEngine;
using UnityEngine.InputSystem;

// COPY! Press the three arrows in order, from left to right. A wrong key loses.
// Good example for: using arrays (lists) and writing your own functions.
public class CopyArrows : MonoBehaviour
{
    // The arrows on the screen, from left to right. The [] makes it an array: one variable that
    // holds many things. arrows[0] is the first one, arrows[1] the second, and so on.
    public SpriteRenderer[] arrows;
    // An arrow gets this colour when you press it correctly
    public Color doneColor = Color.green;

    // The right answer for every arrow, saved as a number:
    // 0 = up, 1 = down, 2 = left, 3 = right
    int[] directions;
    // Which arrow the player has to press now. Starts at 0, the first one.
    int next;

    void Start()
    {
        // Pick a random direction for every arrow and turn the sprite to match
        directions = new int[arrows.Length];
        for (int i = 0; i < arrows.Length; i++)
        {
            // Gives 0, 1, 2 or 3. With whole numbers the last one (4) is never picked.
            directions[i] = Random.Range(0, 4);
            arrows[i].transform.rotation = Quaternion.Euler(0f, 0f, Angle(directions[i]));
        }
    }

    void Update()
    {
        int pressed = PressedArrow();
        // No arrow was pressed in this frame, so there is nothing to check
        if (pressed == -1)
        {
            return;
        }

        // Correct! Colour this arrow and go on to the next one.
        if (pressed == directions[next])
        {
            arrows[next].color = doneColor;
            next++;
            // That was the last arrow
            if (next >= arrows.Length)
            {
                MiniGameManager.Instance.Win();
            }
        }
        else
        {
            MiniGameManager.Instance.Lose();
        }
    }

    // Which arrow was pressed this frame? -1 means none.
    int PressedArrow()
    {
        // A short name, so we don't have to write Keyboard.current eight times
        Keyboard keys = Keyboard.current;
        if (keys.upArrowKey.wasPressedThisFrame || keys.wKey.wasPressedThisFrame)
        {
            return 0;
        }
        if (keys.downArrowKey.wasPressedThisFrame || keys.sKey.wasPressedThisFrame)
        {
            return 1;
        }
        if (keys.leftArrowKey.wasPressedThisFrame || keys.aKey.wasPressedThisFrame)
        {
            return 2;
        }
        if (keys.rightArrowKey.wasPressedThisFrame || keys.dKey.wasPressedThisFrame)
        {
            return 3;
        }
        return -1;
    }

    // The triangle sprite points down, so turn it to point the right way.
    // The answer is in degrees. Positive numbers turn it counter-clockwise.
    float Angle(int direction)
    {
        if (direction == 0)
        {
            return 180f;
        }
        if (direction == 2)
        {
            return -90f;
        }
        if (direction == 3)
        {
            return 90f;
        }
        // Down: the sprite already points that way
        return 0f;
    }
}
