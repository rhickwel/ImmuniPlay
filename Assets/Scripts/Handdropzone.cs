
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class HandDropZone : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Drop area. Defaults to this object's RectTransform.")]
    public RectTransform dropArea;

    [Tooltip("Red X indicator for incorrect items.")]
    public GameObject wrongItemIndicator;

    [Tooltip("Green arrow indicator.")]
    public GameObject arrow;

    [Header("Correct Drop GameObjects")]
    [Tooltip("GameObjects to hide when the correct item is dropped.")]
    public GameObject[] hideOnCorrect;

    [Tooltip("GameObjects to show when the correct item is dropped.")]
    public GameObject[] showOnCorrect;

    [Header("Settings")]
    public float wrongIndicatorSeconds = 1.2f;

    [Header("Wrong Indicator Animation")]
    [SerializeField] private float animationDuration = 0.3f;
    [SerializeField] private float startScale = 0.5f;
    [SerializeField] private float peakScale = 1.15f;

    [Header("Correct Answer SFX")]
    [SerializeField] private AudioClip correctSFX;
    [Range(0f, 1f)]
    [SerializeField] private float correctSFXVolume = 1f;

    [Header("Wrong Answer SFX")]
    [SerializeField] private AudioClip wrongSFX;
    [Range(0f, 1f)]
    [SerializeField] private float wrongSFXVolume = 1f;

    [Tooltip("Optional scene to load after a correct drop. Leave empty to stay in the current scene.")]
    public string nextSceneName;

    [Header("Events")]
    public UnityEvent onCorrectItem;
    public UnityEvent onWrongItem;

    private Coroutine wrongRoutine;
    private bool finished;

    private RectTransform wrongIndicatorRect;
    private Vector3 originalIndicatorScale;
    private bool arrowWasActive;

    private void Awake()
    {
        if (dropArea == null)
            dropArea = GetComponent<RectTransform>();

        if (wrongItemIndicator != null)
        {
            wrongIndicatorRect =
                wrongItemIndicator.GetComponent<RectTransform>();

            if (wrongIndicatorRect != null)
                originalIndicatorScale = wrongIndicatorRect.localScale;

            wrongItemIndicator.SetActive(false);
        }
    }

    public bool IsOverHand(RectTransform item, Camera cam)
    {
        if (dropArea == null || item == null)
            return false;

        Vector2 screenPoint =
            RectTransformUtility.WorldToScreenPoint(cam, item.position);

        return RectTransformUtility.RectangleContainsScreenPoint(
            dropArea, screenPoint, cam);
    }

    public void HandleDrop(ItemDraggable item)
    {
        if (finished || item == null)
            return;

        if (item.isVaccine)
            OnCorrect(item);
        else
            OnWrong(item);
    }

    private void OnCorrect(ItemDraggable item)
    {
        finished = true;

        PlayAnswerSFX(correctSFX, correctSFXVolume);

        item.locked = true;

        if (item.Rect != null && dropArea != null)
            item.Rect.position = dropArea.position;

        if (arrow != null)
            arrow.SetActive(false);

        if (wrongItemIndicator != null)
            wrongItemIndicator.SetActive(false);

        if (wrongRoutine != null)
        {
            StopCoroutine(wrongRoutine);
            wrongRoutine = null;
        }

        onCorrectItem?.Invoke();

        SetGameObjectsActive(hideOnCorrect, false);
        SetGameObjectsActive(showOnCorrect, true);

        if (!string.IsNullOrEmpty(nextSceneName))
            SceneManager.LoadScene(nextSceneName);
    }

    private void SetGameObjectsActive(GameObject[] objects, bool activeState)
    {
        if (objects == null)
            return;

        foreach (GameObject obj in objects)
        {
            if (obj != null)
                obj.SetActive(activeState);
        }
    }

    private void OnWrong(ItemDraggable item)
    {
        item.ReturnToStart();

        PlayAnswerSFX(wrongSFX, wrongSFXVolume);

        onWrongItem?.Invoke();

        if (wrongItemIndicator == null)
            return;

        if (wrongRoutine != null)
            StopCoroutine(wrongRoutine);

        wrongRoutine = StartCoroutine(ShowWrongIndicator());
    }

    private void PlayAnswerSFX(AudioClip clip, float volume)
    {
        if (clip != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(clip, volume);
        }
    }

    private IEnumerator ShowWrongIndicator()
    {
        // Remember whether the arrow was visible before the feedback.
        arrowWasActive = arrow != null && arrow.activeSelf;

        // Hide arrow during wrong answer feedback.
        if (arrow != null)
            arrow.SetActive(false);

        wrongItemIndicator.SetActive(true);

        if (wrongIndicatorRect != null)
        {
            wrongIndicatorRect.localScale =
                originalIndicatorScale * startScale;

            float elapsed = 0f;

            // Pop and bounce animation.
            while (elapsed < animationDuration)
            {
                elapsed += Time.deltaTime;

                float t = Mathf.Clamp01(elapsed / animationDuration);

                float scale;

                if (t < 0.6f)
                {
                    float popT = t / 0.6f;

                    scale = Mathf.Lerp(
                        startScale,
                        peakScale,
                        Mathf.SmoothStep(0f, 1f, popT)
                    );
                }
                else
                {
                    float bounceT = (t - 0.6f) / 0.4f;

                    scale = Mathf.Lerp(
                        peakScale,
                        1f,
                        Mathf.SmoothStep(0f, 1f, bounceT)
                    );
                }

                wrongIndicatorRect.localScale =
                    originalIndicatorScale * scale;

                yield return null;
            }

            wrongIndicatorRect.localScale = originalIndicatorScale;
        }

        // Keep the X visible after its animation.
        yield return new WaitForSeconds(wrongIndicatorSeconds);

        if (wrongItemIndicator != null)
            wrongItemIndicator.SetActive(false);

        // Restore arrow only if it was visible before.
        if (arrow != null && arrowWasActive && !finished)
            arrow.SetActive(true);

        wrongRoutine = null;
    }

    private void OnDisable()
    {
        if (wrongRoutine != null)
        {
            StopCoroutine(wrongRoutine);
            wrongRoutine = null;
        }

        if (wrongItemIndicator != null)
        {
            wrongItemIndicator.SetActive(false);

            if (wrongIndicatorRect != null)
                wrongIndicatorRect.localScale = originalIndicatorScale;
        }
    }
}
