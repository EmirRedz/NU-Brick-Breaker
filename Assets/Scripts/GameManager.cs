using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int lives = 3;
    public TMP_Text scoreText;
    public TMP_Text livesText;
    public GameObject winPanel;
    public GameObject losePanel;

    [HideInInspector] public bool isGameOver;

    int score;
    int bricksLeft;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        // Only bricks with the "Brick" tag count towards the win
        bricksLeft = GameObject.FindGameObjectsWithTag("Brick").Length;
        winPanel.SetActive(false);
        losePanel.SetActive(false);
        UpdateHUD();
    }

    void Update()
    {
        if (isGameOver && Keyboard.current.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    // Every breakable brick calls this when it breaks
    public void BrickBroken(int points)
    {
        if (isGameOver)
        {
            return;
        }

        score += points;
        bricksLeft--;
        UpdateHUD();

        if (bricksLeft <= 0)
        {
            EndGame(true);
        }
    }

    public void LoseLife()
    {
        if (isGameOver)
        {
            return;
        }

        lives--;
        UpdateHUD();

        if (lives <= 0)
        {
            EndGame(false);
        }
        else
        {
            FindFirstObjectByType<Ball>().ResetBall();
        }
    }

    void EndGame(bool won)
    {
        isGameOver = true;
        winPanel.SetActive(won);
        losePanel.SetActive(!won);
        Time.timeScale = 0f;
    }

    void UpdateHUD()
    {
        scoreText.text = "Score: " + score;
        livesText.text = "Lives: " + lives;
    }
}
