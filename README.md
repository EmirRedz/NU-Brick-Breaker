# Mini-Game Pack – Hackathon Template

A collection of tiny 5-second games that play one after another, faster and faster. Your team makes new mini-games, and at the end we put every team's games together into one class collection.

## How to start

1. Open **Unity Hub**, click **Add** (or **Open**), and pick the project folder. Open it with **Unity 6**.
2. In the Project window, open `Assets/Scenes/Main.unity`.
3. Press **Play**, then press **Space**.

## How the game works

1. A big word tells you what to do ("Dodge!") and which input to use (keyboard, mouse or both).
2. A random mini-game plays for 5 seconds while the timer bar at the top shrinks. It is never the same game twice in a row.
3. Win and you get 1 point and the game gets a little faster. Lose and you lose 1 of your 3 lives.
4. With no lives left it's game over. Press **R** to play again.

The mini-games in the pack so far. Each one is a folder in `Assets/MiniGames/`, so open any of them to see how it works:

| Mini-game | Input | How to win |
|---|---|---|
| **Dodge!** | A / D or ← / → | Don't touch a falling spike for 5 seconds |
| **Click!** | Mouse | Click the bouncing target 3 times before time runs out |
| **Mash!** | Space | Press Space 10 times to blow up the balloon |
| **Stop!** | Space | Press Space while the needle is over the green zone |
| **Catch!** | A / D or ← / → | Move the basket under the falling apple |
| **Jump!** | Space | Jump over every crate for 5 seconds |
| **Copy!** | Arrow keys or WASD | Press the three arrows in order. A wrong key loses |
| **Pop!** | Mouse | Click all five balloons |
| **Drag!** | Mouse | Drag the bone onto the dog |
| **Avoid!** | Mouse | Your dot follows the mouse. Don't touch a red bar for 5 seconds |
| **Shake!** | Mouse | Shake the mouse left and right until all three apples fall |
| **Shoot!** | Mouse + Space | Aim the cannon with the mouse and press Space to hit the duck |

## Make your own mini-game

1. Make a new folder: `Assets/MiniGames/<YourGameName>/`
2. Duplicate `Dodge.prefab` or `Click.prefab` into it and rename it.
3. Set **instruction**, **input**, **duration** and **winOnTimeout** on its `MiniGame` component.
4. Replace the example scripts with your own. Start from `Assets/Scripts/MyMiniGame.cs`.
5. Call `MiniGameManager.Instance.Win()` or `MiniGameManager.Instance.Lose()`.
6. Add your prefab to the **Mini Games** list on the `MiniGameManager` object in `Main.unity`.

If your game calls neither, the timer decides: with **winOnTimeout** ticked, surviving until the end is a win (like Dodge!). Without it, running out of time is a loss (like Click!).

### Prefab rules

- The root of the prefab sits at (0, 0, 0) and has the `MiniGame` component.
- Everything your mini-game needs is inside the prefab. Don't put a camera, EventSystem, Canvas or manager in it.
- Anything your game spawns must be spawned as a **child of the prefab**, so it is removed when the mini-game ends (see `SpikeSpawner.cs`).
- Give your prefab its own full-screen background: a Square sprite scaled (18, 10), Order in Layer −10, in your own colour.
- Mouse clicks on objects: use `Collider2D.OverlapPoint`, as in `ClickTarget.cs`. `OnMouseDown` does not work in this project.

## Rules for your team

- Make at least **one keyboard game** and **one mouse game** (or one that uses both).
- Give every file and prefab a **unique name that starts with your team name**, for example `Rockets_Jump.prefab` in `Assets/MiniGames/Rockets_Jump/`. That way the mentors can merge every team's games at the end without clashes.

## Your team

**Team name:**

**Team members:**

**Our mini-games:**

| Name | Input | How to win |
|---|---|---|
| | | |

**Assets we used and where they came from:**

-
