
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class ChopSeparateEffect : MonoBehaviour
{
    [System.Serializable]
    public class Piece
    {
        public RectTransform rect;
        public Vector2 assembledPos;
        public Vector2 spreadPos;
    }

    [Header("Pieces")]
    public Piece[] pieces;

    [Header("Whole veggie to hide")]
    public GameObject wholeVeggie;

    [Header("Animation")]
    public float duration = 0.45f;
    public float startDelay = 0.05f;

    [Header("Separation SFX")]
    [SerializeField] private AudioClip separateSFX;
    [SerializeField, Range(0f, 1f)]
    private float separateSFXVolume = 0.8f;

    [Header("On Complete")]
    public UnityEvent onSeparateComplete;

    // Called by ChopController.onAllCut
    public void Separate()
    {
        Debug.Log(
            "[ChopSeparateEffect] Separate() called on " + gameObject.name,
            this
        );

        StopAllCoroutines();
        StartCoroutine(SeparateRoutine());
    }

    IEnumerator SeparateRoutine()
    {
        Debug.Log(
            "[ChopSeparateEffect] SeparateRoutine started. pieces=" +
            pieces.Length,
            this
        );

        if (startDelay > 0f)
            yield return new WaitForSeconds(startDelay);

        // Activate pieces at assembled positions
        for (int i = 0; i < pieces.Length; i++)
        {
            var p = pieces[i];

            if (p.rect == null)
            {
                Debug.LogWarning(
                    "[ChopSeparateEffect] pieces[" + i + "].rect is NULL",
                    this
                );
                continue;
            }

            p.rect.anchoredPosition = p.assembledPos;
            p.rect.gameObject.SetActive(true);

            Debug.Log(
                "[ChopSeparateEffect] Enabled " + p.rect.gameObject.name,
                this
            );
        }

        // Hide whole veggie
        if (wholeVeggie != null)
        {
            wholeVeggie.SetActive(false);

            Debug.Log(
                "[ChopSeparateEffect] Hid " + wholeVeggie.name,
                this
            );
        }

        // Play separation sound
        if (separateSFX != null)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(
                    separateSFX,
                    separateSFXVolume
                );
            }
            else
            {
                Debug.LogWarning(
                    "[ChopSeparateEffect] AudioManager not found!",
                    this
                );
            }
        }

        // Animate pieces outward
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            float k = 1f - (1f - t) * (1f - t) * (1f - t);

            foreach (var p in pieces)
            {
                if (p.rect == null)
                    continue;

                p.rect.anchoredPosition = Vector2.Lerp(
                    p.assembledPos,
                    p.spreadPos,
                    k
                );
            }

            yield return null;
        }

        // Snap pieces to final positions
        foreach (var p in pieces)
        {
            if (p.rect == null)
                continue;

            p.rect.anchoredPosition = p.spreadPos;
        }

        Debug.Log(
            "[ChopSeparateEffect] Animation done. Firing onSeparateComplete.",
            this
        );

        onSeparateComplete?.Invoke();
    }
}
