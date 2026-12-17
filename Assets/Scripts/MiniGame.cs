using UnityEngine;

public enum InputType { Keyboard, Mouse, Both }

// Put this on the root of every mini-game prefab.
public class MiniGame : MonoBehaviour
{
    public string instruction = "Dodge!";
    public InputType input = InputType.Keyboard;
    public float duration = 5f;
    // true: surviving until time runs out is a win (Dodge!)
    // false: running out of time is a loss (Click!)
    public bool winOnTimeout = true;
}
