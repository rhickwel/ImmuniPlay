using UnityEngine;
using System.Collections;

public class FadeOutTransition : TransitionBase
{
    [Header("Fade Target")]
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Fade Settings")]
    [SerializeField] private float duration = 0.5f;

    public override IEnumerator Play()
    {
        if (canvasGroup == null)
        {
            Debug.LogWarning("FadeOutTransition: CanvasGroup is not assigned.");
            yield break;
        }

        float elapsed = 0f;

        canvasGroup.alpha = 1f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / duration);

            canvasGroup.alpha = Mathf.Lerp(1f, 0f, progress);

            yield return null;
        }

        canvasGroup.alpha = 0f;
    }
}