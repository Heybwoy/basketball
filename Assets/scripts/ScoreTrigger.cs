using UnityEngine;

public class ScoreTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Ball"))
        {
            return;
        }

        Rigidbody2D ballRb = other.GetComponent<Rigidbody2D>();

        if (ballRb != null && ballRb.linearVelocity.y < 0f)
        {
            Debug.Log("BASKET!");

            GameManager gameManager = FindFirstObjectByType<GameManager>();

            if (gameManager != null)
            {
                gameManager.AddScore();

                SwishEffect swish = gameManager.GetComponent<SwishEffect>();

                if (swish != null)
                {
                    swish.ShowSwish();
                }
            }

            BallController ball = other.GetComponent<BallController>();

            if (ball != null)
            {
                ball.ScoreBasket();
            }
        }
    }
}