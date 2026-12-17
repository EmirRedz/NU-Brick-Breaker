using UnityEngine;
using UnityEngine.InputSystem;

public class ShakeTree : MonoBehaviour
{
    public Transform crown;
    public ShakeApple[] apples;
    public int shakesPerApple = 4;
    public float minMouseSpeed = 3f;

    int shakes;
    int dropped;
    float lastSide;

    void Update()
    {
        float moveX = Mouse.current.delta.ReadValue().x;
        if (Mathf.Abs(moveX) < minMouseSpeed)
        {
            return;
        }

        // One shake = the mouse changes direction
        float side = Mathf.Sign(moveX);
        if (side != lastSide)
        {
            lastSide = side;
            shakes++;
            crown.rotation = Quaternion.Euler(0f, 0f, side * 4f);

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
