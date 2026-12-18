using UnityEngine;
using UnityEngine.InputSystem;

// CATCH! The basket: moves left and right with A / D or the arrow keys.
// It works the same way as DodgePlayer.cs. The apple checks if it was caught, so there is
// no Win() or Lose() in this script.
public class CatchBasket : MonoBehaviour
{
    // How far the basket moves in one second, in Unity units
    public float speed = 10f;
    // How far left and right the basket can go
    public float limitX = 7.5f;

    void Update()
    {
        // -1 = left, 1 = right, 0 = stand still
        float move = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
            move = -1f;
        }
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            move = 1f;
        }

        // Copy the position, change the copy, then put it back
        Vector3 position = transform.position;
        position.x += move * speed * Time.deltaTime;
        // Keep the basket on the screen
        position.x = Mathf.Clamp(position.x, -limitX, limitX);
        transform.position = position;
    }
}
