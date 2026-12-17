using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MiniGameManager : MonoBehaviour
{
    public static MiniGameManager Instance;

    [Header("Mini-games")]
    public MiniGame[] miniGames;

    [Header("Rules")]
    public int lives = 3;
    public float introTime = 1.2f;
    public float resultTime = 0.8f;
    public float speedUpPerWin = 0.05f;
    public float maxSpeed = 2f;

    [Header("UI")]
    public TMP_Text scoreText;
    public TMP_Text livesText;
    public Image timerBar;
    public GameObject titlePanel;
    public GameObject introPanel;
    public TMP_Text instructionText;
    public TMP_Text inputText;
    public TMP_Text resultText;
    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;

    enum State { Title, Intro, Playing, Result, GameOver }
    State state = State.Title;

    int score;
    float speed = 1f;
    float timer;
    int lastIndex = -1;
    MiniGame currentGame;
    GameObject currentInstance;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        titlePanel.SetActive(true);
        introPanel.SetActive(false);
        resultText.gameObject.SetActive(false);
        gameOverPanel.SetActive(false);
        timerBar.fillAmount = 1f;
        UpdateHUD();
    }

    void Update()
    {
        if (state == State.Title)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                StartIntro();
            }
        }
        else if (state == State.Intro)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                StartMiniGame();
            }
        }
        else if (state == State.Playing)
        {
            timer -= Time.deltaTime;
            timerBar.fillAmount = timer / currentGame.duration;
            if (timer <= 0f)
            {
                if (currentGame.winOnTimeout)
                {
                    Win();
                }
                else
                {
                    Lose();
                }
            }
        }
        else if (state == State.Result)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                if (lives <= 0)
                {
                    GameOver();
                }
                else
                {
                    StartIntro();
                }
            }
        }
        else if (state == State.GameOver)
        {
            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    // Mini-games call this when the player wins
    public void Win()
    {
        if (state != State.Playing)
        {
            return;
        }

        score++;
        speed = Mathf.Min(speed + speedUpPerWin, maxSpeed);
        Time.timeScale = speed;
        EndMiniGame("Nice!");
    }

    // Mini-games call this when the player loses
    public void Lose()
    {
        if (state != State.Playing)
        {
            return;
        }

        lives--;
        EndMiniGame("Miss!");
    }

    void StartIntro()
    {
        // Pick a random mini-game, but not the same one twice in a row
        int index = Random.Range(0, miniGames.Length);
        while (miniGames.Length > 1 && index == lastIndex)
        {
            index = Random.Range(0, miniGames.Length);
        }
        lastIndex = index;
        currentGame = miniGames[index];

        titlePanel.SetActive(false);
        resultText.gameObject.SetActive(false);
        introPanel.SetActive(true);
        instructionText.text = currentGame.instruction;
        inputText.text = InputLabel(currentGame.input);
        timerBar.fillAmount = 1f;

        timer = introTime;
        state = State.Intro;
    }

    void StartMiniGame()
    {
        introPanel.SetActive(false);
        currentInstance = Instantiate(currentGame.gameObject);
        timer = currentGame.duration;
        state = State.Playing;
    }

    void EndMiniGame(string message)
    {
        Destroy(currentInstance);
        resultText.text = message;
        resultText.gameObject.SetActive(true);
        UpdateHUD();

        timer = resultTime;
        state = State.Result;
    }

    void GameOver()
    {
        state = State.GameOver;
        Time.timeScale = 1f;
        resultText.gameObject.SetActive(false);
        gameOverPanel.SetActive(true);
        finalScoreText.text = "Score: " + score;
    }

    string InputLabel(InputType input)
    {
        if (input == InputType.Keyboard)
        {
            return "KEYBOARD";
        }
        if (input == InputType.Mouse)
        {
            return "MOUSE";
        }
        return "KEYBOARD + MOUSE";
    }

    void UpdateHUD()
    {
        scoreText.text = "Score: " + score;
        livesText.text = "Lives: " + lives;
    }
}
