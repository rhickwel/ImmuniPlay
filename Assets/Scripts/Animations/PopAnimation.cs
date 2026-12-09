
using System.Collections;
using UnityEngine;

public class PopAnimation : MonoBehaviour
{
    [Header("POP ANIMATION")]
    [SerializeField] private float duration = 0.5f;
    [SerializeField] private float overshootScale = 1.08f;

    [Header("POP SFX")]
    [SerializeField] private AudioClip popSFX;
    [SerializeField, Range(0f, 1f)]
    private float popSFXVolume = 0.8f;

    [Header("SETTINGS")]
    [SerializeField] private bool playOnEnable = true;
    [SerializeField] private bool useUnscaledTime = true;

    private Vector3 originalScale;
    private Coroutine animationCoroutine;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    private void OnEnable()
    {
        if (playOnEnable)
        {
            PlayPop();
        }
    }

    public void PlayPop()
    {
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
        }

        // Play popup sound
        if (AudioManager.Instance != null && popSFX != null)
        {
            AudioManager.Instance.PlaySFX(
                popSFX,
                popSFXVolume
            );
        }

        animationCoroutine = StartCoroutine(PopRoutine());
    }

    private IEnumerator PopRoutine()
    {
        transform.localScale = Vector3.zero;

        float elapsed = 0f;

        // Phase 1: Smooth scale up
        float scaleUpDuration = duration * 0.75f;

        while (elapsed < scaleUpDuration)
        {
            elapsed += GetDeltaTime();

            float t = Mathf.Clamp01(elapsed / scaleUpDuration);

            // Smooth ease-out
            float easedT = 1f - Mathf.Pow(1f - t, 3f);

            float scale = Mathf.Lerp(
                0f,
                overshootScale,
                easedT
            );

            transform.localScale = originalScale * scale;

            yield return null;
        }

        // Phase 2: Smoothly settle to original size
        elapsed = 0f;

        float settleDuration = duration * 0.25f;

        while (elapsed < settleDuration)
        {
            elapsed += GetDeltaTime();

            float t = Mathf.Clamp01(elapsed / settleDuration);

            float easedT = Mathf.SmoothStep(0f, 1f, t);

            float scale = Mathf.Lerp(
                overshootScale,
                1f,
                easedT
            );

            transform.localScale = originalScale * scale;

            yield return null;
        }

        // Ensure exact original scale
        transform.localScale = originalScale;

        animationCoroutine = null;
    }

    private float GetDeltaTime()
    {
        return useUnscaledTime
            ? Time.unscaledDeltaTime
            : Time.deltaTime;
    }

    private void OnDisable()
    {
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
            animationCoroutine = null;
        }

        transform.localScale = originalScale;
    }
}
