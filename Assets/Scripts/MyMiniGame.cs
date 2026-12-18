using UnityEngine;
using UnityEngine.InputSystem;

// YOUR MINI-GAME
// 1. Make a new folder: Assets/MiniGames/<YourGameName>/
// 2. Duplicate Dodge.prefab or Click.prefab into it and rename it.
// 3. Set instruction, input, duration and winOnTimeout on its MiniGame component.
// 4. Replace the example scripts with your own. Start from this one.
// 5. Call MiniGameManager.Instance.Win() or MiniGameManager.Instance.Lose().
// 6. Add your prefab to the Mini Games list on the MiniGameManager object.
//
// Copy this file instead of editing it, and give the copy a name that starts with
// your team name. The class name below must be the same as the file name.
//
// READING INPUT
// Keyboard: Keyboard.current.spaceKey.wasPressedThisFrame
// Mouse:    Mouse.current.leftButton.wasPressedThisFrame
// wasPressedThisFrame = true once per press (jump, shoot, click)
// isPressed           = true the whole time it is held down (walking, dragging)
//
// WHERE TO LOOK FOR EXAMPLES
// Move with the keyboard:      DodgePlayer.cs
// Jump with physics:           JumpPlayer.cs
// Follow the mouse:            AvoidDot.cs
// Click on an object:          ClickTarget.cs
// Drag an object:              DragBone.cs
// Spawn objects on a timer:    SpikeSpawner.cs
// Notice when objects touch:   Spike.cs
public class MyMiniGame : MonoBehaviour
{
    // Variables go here. Make them public to change them in the Inspector.

    // Start() runs once when your mini-game begins. Add it if you need to set things up.

    // Update() runs once every frame, many times per second
    void Update()
    {
        // Your game logic here

        // When the player does the thing:
        // MiniGameManager.Instance.Win();

        // When the player messes up:
        // MiniGameManager.Instance.Lose();
    }
}
