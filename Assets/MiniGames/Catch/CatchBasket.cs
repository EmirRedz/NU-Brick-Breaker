using UnityEngine;
using UnityEngine.InputSystem;

public class CatchBasket : MonoBehaviour
{
    public float speed = 10f;
    public float limitX = 7.5f;

    void Update()
    {
        float move = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
            move = -1f;
        }
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            move = 1f;
        }

        Vector3 position = transform.position;
        position.x += move * speed * Time.deltaTime;
        position.x = Mathf.Clamp(position.x, -limitX, limitX);
        transform.position = position;
    }
}
