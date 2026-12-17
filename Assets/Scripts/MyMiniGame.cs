using UnityEngine;
using UnityEngine.InputSystem;

// YOUR MINI-GAME
// 1. Make a new folder: Assets/MiniGames/<YourGameName>/
// 2. Duplicate Dodge.prefab or Click.prefab into it and rename it.
// 3. Set instruction, input, duration and winOnTimeout on its MiniGame component.
// 4. Replace the example scripts with your own. Start from this one.
// 5. Call MiniGameManager.Instance.Win() or MiniGameManager.Instance.Lose().
// 6. Add your prefab to the Mini Games list on the MiniGameManager object.
// Keyboard: Keyboard.current.spaceKey.wasPressedThisFrame
// Mouse:    Mouse.current.leftButton.wasPressedThisFrame
public class MyMiniGame : MonoBehaviour
{
    void Update()
    {
        // Your game logic here

        // When the player does the thing:
        // MiniGameManager.Instance.Win();

        // When the player messes up:
        // MiniGameManager.Instance.Lose();
    }
}
