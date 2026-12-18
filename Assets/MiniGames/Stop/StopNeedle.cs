using UnityEngine;
using UnityEngine.InputSystem;

// STOP! The needle slides from side to side. Press Space while it is over the green zone.
// You only get one try: pressing at the wrong moment loses.
// Good example for: timing games.
public class StopNeedle : MonoBehaviour
{
    // The green zone. Connected in the Inspector.
    public Transform zone;
    public float speed = 8f;
    // How far the needle slides before it turns around
    public float limitX = 5.5f;

    // 1 = moving right, -1 = moving left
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
            // The zone's position is its middle, so it reaches half its width to each side.
            // The square sprite is 1 unit wide, so its scale is the same as its width.
            float halfWidth = zone.localScale.x / 2f;
            // The distance between the needle and the middle of the zone.
            // Mathf.Abs removes the minus sign, so it works on both sides.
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
