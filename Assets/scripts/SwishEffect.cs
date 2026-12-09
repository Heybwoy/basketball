using UnityEngine;
using TMPro;
using System.Collections;

public class SwishEffect : MonoBehaviour
{
    public TextMeshProUGUI swishText;
    public AudioSource audioSource;

    public float showTime = 0.6f;

    public void ShowSwish()
    {
        StopAllCoroutines();
        StartCoroutine(SwishAnimation());

        if (audioSource != null)
        {
            audioSource.Play();
        }
    }

    IEnumerator SwishAnimation()
    {
        swishText.gameObject.SetActive(true);

        yield return new WaitForSeconds(showTime);

        swishText.gameObject.SetActive(false);
    }
}
