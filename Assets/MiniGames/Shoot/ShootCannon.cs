using UnityEngine;
using UnityEngine.InputSystem;

public class ShootCannon : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float limitX = 8f;

    void Update()
    {
        // Follow the mouse left and right
        Vector2 mouse = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector3 position = transform.position;
        position.x = Mathf.Clamp(mouse.x, -limitX, limitX);
        transform.position = position;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Vector3 spawnPosition = transform.position + new Vector3(0f, 0.8f, 0f);
            // Spawn as a child of the mini-game, so it is removed when the mini-game ends
            Instantiate(bulletPrefab, spawnPosition, Quaternion.identity, transform.parent);
        }
    }
}
