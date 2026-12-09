using UnityEngine;
using System.Collections;

public class HoopMover : MonoBehaviour
{
    public float speed = 2f;
    public float rangeWidth = 5f;
    public AudioSource speedUpSound;

    private float startX;

    void Start()
    {
        startX = transform.position.x;
    }

    void Update()
    {
        float x = startX + Mathf.PingPong(Time.time * speed, rangeWidth)
                         - rangeWidth / 2f;

        transform.position = new Vector3(
            x,
            transform.position.y,
            transform.position.z
        );
    }

    public void IncreaseSpeed(float amount)
    {
        StartCoroutine(SmoothIncreaseSpeed(amount));

        if (speedUpSound != null)
        {
            speedUpSound.Play();
        }
    }

    IEnumerator SmoothIncreaseSpeed(float amount)
    {
        float startSpeed = speed;
        float targetSpeed = speed + amount;
        float duration = 2f;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            speed = Mathf.Lerp(startSpeed, targetSpeed, time / duration);
            yield return null;
        }

        speed = targetSpeed;
    }
}