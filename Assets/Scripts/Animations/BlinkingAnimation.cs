
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CanvasGroup))]
public class BlinkingAnimation : MonoBehaviour
{
    [Header("Blink Settings")]
    [SerializeField] private float fadeDuration = 1f;

    private CanvasGroup canvasGroup;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    private void OnEnable()
    {
        StartCoroutine(Blink());
    }

    private IEnumerator Blink()
    {
        while (true)
        {
            // Fade In: 0 to 1
            yield return StartCoroutine(Fade(0f, 1f));

            // Fade Out: 1 to 0
            yield return StartCoroutine(Fade(1f, 0f));
        }
    }

    private IEnumerator Fade(float startAlpha, float endAlpha)
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            canvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                endAlpha,
                elapsed / fadeDuration
            );

            yield return null;
        }

        canvasGroup.alpha = endAlpha;
    }
}
