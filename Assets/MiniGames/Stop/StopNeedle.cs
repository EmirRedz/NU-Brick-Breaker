using UnityEngine;
using UnityEngine.InputSystem;

public class StopNeedle : MonoBehaviour
{
    public Transform zone;
    public float speed = 8f;
    public float limitX = 5.5f;

    float direction = 1f;

    void Start()
    {
        // Put the green zone somewhere new every time
        Vector3 zonePosition = zone.position;
        zonePosition.x = Random.Range(-4f, 4f);
        zone.position = zonePosition;
    }

    void Update()
    {
        // Slide from side to side
        Vector3 position = transform.position;
        position.x += direction * speed * Time.deltaTime;
        if (position.x > limitX)
        {
            position.x = limitX;
            direction = -1f;
        }
        if (position.x < -limitX)
        {
            position.x = -limitX;
            direction = 1f;
        }
        transform.position = position;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            // Is the needle inside the green zone?
            float halfWidth = zone.localScale.x / 2f;
            if (Mathf.Abs(position.x - zone.position.x) <= halfWidth)
            {
                MiniGameManager.Instance.Win();
            }
            else
            {
                MiniGameManager.Instance.Lose();
            }
        }
    }
}
