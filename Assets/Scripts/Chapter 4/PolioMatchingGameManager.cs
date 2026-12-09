
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PolioMatchingGameManager : MonoBehaviour
{
    [Header("Starting Dots")]
    [SerializeField] private ConnectionPoint[] startDots;

    [Header("Correct Matching End Dots")]
    [SerializeField] private ConnectionPoint[] correctEndDots;

    [Header("Confirm Button")]
    [SerializeField] private Button confirmButton;

    [Header("Indicators")]
    [SerializeField] private CanvasGroup correctIndicator;
    [SerializeField] private CanvasGroup wrongIndicator;

    [Header("Indicator Animation")]
    [SerializeField] private float fadeInDuration = 0.2f;
    [SerializeField] private float holdDuration = 0.6f;
    [SerializeField] private float fadeOutDuration = 0.25f;
    [SerializeField] private float startScale = 0.85f;
    [SerializeField] private float peakScale = 1.08f;

    [Header("Correct Answer SFX")]
    [SerializeField] private AudioClip correctAnswerSFX;
    [Range(0f, 1f)]
    [SerializeField] private float correctSFXVolume = 1f;

    [Header("Wrong Answer SFX")]
    [SerializeField] private AudioClip wrongAnswerSFX;
    [Range(0f, 1f)]
    [SerializeField] private float wrongSFXVolume = 1f;

    [Header("Success Actions")]
    [SerializeField] private float successDelay = 0.5f;
    [SerializeField] private GameObject[] objectsToShow;
    [SerializeField] private GameObject[] objectsToHide;

    private Coroutine indicatorCoroutine;
    private bool isChecking = false;

    private void OnEnable()
    {
        ConnectionPoint.OnConnectionChanged += CheckConnections;
    }

    private void OnDisable()
    {
        ConnectionPoint.OnConnectionChanged -= CheckConnections;

        if (indicatorCoroutine != null)
        {
            StopCoroutine(indicatorCoroutine);
            indicatorCoroutine = null;
        }

        isChecking = false;
    }

    private void Start()
    {
        if (confirmButton != null)
            confirmButton.gameObject.SetActive(false);

        HideIndicator(correctIndicator);
        HideIndicator(wrongIndicator);

        CheckConnections();
    }

    // CHECK CONNECTIONS
    public void CheckConnections()
    {
        if (startDots == null || startDots.Length == 0)
        {
            confirmButton?.gameObject.SetActive(false);
            return;
        }

        bool allConnected = true;

        foreach (ConnectionPoint dot in startDots)
        {
            if (dot == null || !dot.IsConnected())
            {
                allConnected = false;
                break;
            }
        }

        if (confirmButton != null)
            confirmButton.gameObject.SetActive(allConnected && !isChecking);
    }

    // CONFIRM ANSWERS
    public void OnConfirm()
    {
        if (isChecking)
            return;

        if (startDots == null ||
            correctEndDots == null ||
            startDots.Length != correctEndDots.Length)
        {
            Debug.LogError("Please check your StartDots and CorrectEndDots arrays.");
            return;
        }

        bool allCorrect = true;

        for (int i = 0; i < startDots.Length; i++)
        {
            if (startDots[i] == null || correctEndDots[i] == null)
            {
                allCorrect = false;
                continue;
            }

            ConnectionPoint connectedEnd = startDots[i].GetConnectedPoint();

            bool isCorrect = connectedEnd == correctEndDots[i];

            if (isCorrect)
            {
                Debug.Log(startDots[i].name + " is CORRECT!");
            }
            else
            {
                Debug.Log(startDots[i].name + " is INCORRECT!");
                allCorrect = false;
            }
        }

        isChecking = true;

        if (confirmButton != null)
            confirmButton.gameObject.SetActive(false);

        if (allCorrect)
        {
            Debug.Log("PERFECT! All answers are correct!");

            // Play correct answer SFX.
            if (correctAnswerSFX != null && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(
                    correctAnswerSFX,
                    correctSFXVolume
                );
            }

            indicatorCoroutine = StartCoroutine(
                CorrectFeedbackAndContinue()
            );
        }
        else
        {
            Debug.Log("Some answers are incorrect. Try again!");

            // Play wrong answer SFX.
            if (wrongAnswerSFX != null && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(
                    wrongAnswerSFX,
                    wrongSFXVolume
                );
            }

            indicatorCoroutine = StartCoroutine(
                WrongFeedbackAndReset()
            );
        }
    }

    // CORRECT ANSWER: SHOW INDICATOR THEN CONTINUE
    private IEnumerator CorrectFeedbackAndContinue()
    {
        yield return StartCoroutine(AnimateIndicator(correctIndicator));

        yield return new WaitForSeconds(successDelay);

        foreach (GameObject obj in objectsToShow)
        {
            if (obj != null)
                obj.SetActive(true);
        }

        foreach (GameObject obj in objectsToHide)
        {
            if (obj != null)
                obj.SetActive(false);
        }

        Debug.Log("Success actions completed!");

        indicatorCoroutine = null;
    }

    // WRONG ANSWER: SHOW INDICATOR THEN RESET CONNECTIONS
    private IEnumerator WrongFeedbackAndReset()
    {
        yield return StartCoroutine(AnimateIndicator(wrongIndicator));

        foreach (ConnectionPoint dot in startDots)
        {
            if (dot != null)
                dot.ResetConnection();
        }

        Debug.Log("All connections have been reset. Try again!");

        isChecking = false;

        CheckConnections();

        indicatorCoroutine = null;
    }

    // INDICATOR ANIMATION
    private IEnumerator AnimateIndicator(CanvasGroup indicator)
    {
        if (indicator == null)
            yield break;

        indicator.gameObject.SetActive(true);

        RectTransform rect = indicator.GetComponent<RectTransform>();

        indicator.alpha = 0f;
        rect.localScale = Vector3.one * startScale;

        // FADE IN
        float elapsed = 0f;

        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.SmoothStep(
                0f, 1f,
                Mathf.Clamp01(elapsed / fadeInDuration)
            );

            indicator.alpha = t;

            float scale = Mathf.Lerp(startScale, peakScale, t);
            rect.localScale = Vector3.one * scale;

            yield return null;
        }

        indicator.alpha = 1f;
        rect.localScale = Vector3.one;

        // HOLD
        yield return new WaitForSeconds(holdDuration);

        // FADE OUT
        elapsed = 0f;

        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.SmoothStep(
                0f, 1f,
                Mathf.Clamp01(elapsed / fadeOutDuration)
            );

            indicator.alpha = 1f - t;

            yield return null;
        }

        HideIndicator(indicator);
    }

    // HIDE INDICATOR
    private void HideIndicator(CanvasGroup indicator)
    {
        if (indicator == null) return;

        indicator.alpha = 0f;
        indicator.gameObject.SetActive(false);
    }
}
