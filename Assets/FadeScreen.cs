using UnityEngine;
using System.Collections;

public class FadeScreen : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public float fadeDuration = 3f;

    void Start()
    {
        StartCoroutine(FadeOut());
    }

    IEnumerator FadeOut()
    {
        float time = 0;

        while (time < fadeDuration)
        {
            canvasGroup.alpha = 1 - (time / fadeDuration);

            time += Time.deltaTime;

            yield return null;
        }

        canvasGroup.alpha = 0;
    }
}