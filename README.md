# Brick Breaker – Hackathon Template

A small, working Brick Breaker game made in Unity 6. Your team copies it and turns it into your own game.

## How to start

1. Clone this repository, or click **Use this template** on GitHub to make your own copy.
2. Open **Unity Hub**, click **Add** (or **Open**), and pick the project folder. Open it with **Unity 6**.
3. In the Project window, open `Assets/Scenes/Main.unity`.
4. Press **Play**.

## Controls

| Key | What it does |
|---|---|
| A / D or ← / → | Move the paddle |
| Space | Launch the ball |
| R | Restart after a win or a loss |

## The scripts

All scripts are in `Assets/Scripts`.

- **Paddle.cs**: moves the paddle with A/D or the arrow keys and keeps it between the walls.
- **Ball.cs**: waits on the paddle until you press Space, keeps the ball at the same speed, and bounces it off the paddle at an angle that depends on where it hits.
- **Brick.cs**: breaks after `hits` hits and gives `points` to the score.
- **KillZone.cs**: sits under the paddle. When the ball falls in, you lose a life.
- **GameManager.cs**: keeps the score and lives, updates the HUD, shows the win or lose panel, and restarts with R.
- **MyBrick.cs**: a starter script for your own brick. It is not used in the scene yet. Read the comments at the top.

## The one rule

A brick counts towards the win **only** if:

1. it has the `Brick` tag, and
2. it calls `GameManager.Instance.BrickBroken(points)` when it breaks.

If you make a brick that should not count (for example, an unbreakable wall), give it a different tag.

## Your team

**Game name:**

**Team names:**

**Controls:**

**What we added:**

-

**Assets we used and where they came from:**

-
