using UnityEngine;
using UnityEngine.InputSystem;

public class CopyArrows : MonoBehaviour
{
    public SpriteRenderer[] arrows;
    public Color doneColor = Color.green;

    // 0 = up, 1 = down, 2 = left, 3 = right
    int[] directions;
    int next;

    void Start()
    {
        // Pick a random direction for every arrow and turn the sprite to match
        directions = new int[arrows.Length];
        for (int i = 0; i < arrows.Length; i++)
        {
            directions[i] = Random.Range(0, 4);
            arrows[i].transform.rotation = Quaternion.Euler(0f, 0f, Angle(directions[i]));
        }
    }

    void Update()
    {
        int pressed = PressedArrow();
        if (pressed == -1)
        {
            return;
        }

        if (pressed == directions[next])
        {
            arrows[next].color = doneColor;
            next++;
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

    // The triangle sprite points down, so turn it to point the right way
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
        return 0f;
    }
}
