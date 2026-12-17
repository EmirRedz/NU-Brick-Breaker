using UnityEngine;
using UnityEngine.InputSystem;

public class MashBalloon : MonoBehaviour
{
    public int pressesNeeded = 10;
    public float growPerPress = 0.2f;

    int presses;

    void Update()
    {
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
