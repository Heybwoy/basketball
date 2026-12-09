using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI tapToStartText;

    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;

    public HoopMover hoopMover;

    public float gameTime = 60f;
    public float speedIncrease = 0.4f;

    private int score = 0;
    private bool gameStarted = false;
    private bool gameOver = false;

    private float nextDifficultyTime = 45f;

    void Start()
    {
        UpdateScoreUI();
        UpdateTimerUI();

        gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (!gameStarted || gameOver)
        {
            return;
        }

        gameTime -= Time.deltaTime;

        if (gameTime <= 0f)
        {
            gameTime = 0f;
            EndGame();
        }

        UpdateTimerUI();

        // Increase difficulty every 15 seconds
        if (gameTime <= nextDifficultyTime && gameTime > 0f)
        {
            if (hoopMover != null)
            {
                hoopMover.IncreaseSpeed(speedIncrease);
            }

            nextDifficultyTime -= 15f;

            Debug.Log("Difficulty increased!");
        }
    }

    public void StartGame()
    {
        if (gameStarted)
        {
            return;
        }

        gameStarted = true;

        tapToStartText.gameObject.SetActive(false);
    }

    public void AddScore()
    {
        if (!gameStarted || gameOver)
        {
            return;
        }

        score++;

        UpdateScoreUI();

        Debug.Log("Score: " + score);
    }

    void UpdateScoreUI()
    {
        scoreText.text = "SCORE: " + score;
    }

    void UpdateTimerUI()
    {
        int seconds = Mathf.CeilToInt(gameTime);

        timerText.text = "TIME: " + seconds;

        if (seconds <= 10 && seconds > 0)
        {
            timerText.fontSize = 45;
        }
        else
        {
            timerText.fontSize = 40;
        }
    }

    void EndGame()
    {
        gameOver = true;

        gameOverPanel.SetActive(true);

        finalScoreText.text = "FINAL SCORE: " + score;

        Debug.Log("GAME OVER!");
        Debug.Log("FINAL SCORE: " + score);
    }

    public bool IsGameOver()
    {
        return gameOver;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
