using UnityEngine;

public class BallController : MonoBehaviour
{
    public float launchForce = 10f;
    public Transform spawnPoint;
    public float resetThreshold = -4.5f;

    private Rigidbody2D rb;
    private bool isBallFlying = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ResetBall();
        rb.simulated = false;
    }

    void Update()
    {
        GameManager gameManager = FindFirstObjectByType<GameManager>();

        // Do nothing if the game is over
        if (gameManager != null && gameManager.IsGameOver())
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // Player clicks/taps to shoot
        if (Input.GetMouseButtonDown(0) && !isBallFlying)
        {
            if (gameManager != null)
            {
                gameManager.StartGame();
            }

            LaunchBall();
        }

        // Reset ball after a miss
        if (isBallFlying && transform.position.y < resetThreshold)
        {
            ResetBall();
        }
    }

    void LaunchBall()
    {
        rb.simulated = true;

        rb.linearVelocity = Vector2.zero;

        rb.linearVelocity = new Vector2(0f, launchForce);

        isBallFlying = true;
    }

    public void ResetBall()
    {
        rb.linearVelocity = Vector2.zero;
        transform.position = spawnPoint.position;
        isBallFlying = false;
        rb.simulated = false;
    }

    public void ScoreBasket()
    {
        Debug.Log("BASKET!");

        ResetBall();
    }
}