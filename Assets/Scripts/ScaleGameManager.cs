using UnityEngine;
using TMPro;

public class ScaleGameManager : MonoBehaviour
{
    [Header("Weight Sliders")]
    public WeightSlider largeWeight;
    public WeightSlider smallWeight;

    // =====================================================
    // ERROR MESSAGE
    // =====================================================

    [Header("Error Message")]
    public TMP_Text errorText;

    [TextArea(2, 3)]
    public string largeWeightError =
        "PLACE THE LARGE WEIGHT ON THE GREEN LINE.";

    [TextArea(2, 3)]
    public string smallWeightError =
        "PLACE THE SMALL WEIGHT ON THE GREEN LINE.";

    [Header("Tagalog Error Messages")]

    [TextArea(2, 3)]
    public string largeWeightErrorTagalog =
        "ILAGAY ANG MALAKING TIMBANG SA BERDENG LINYA.";

    [TextArea(2, 3)]
    public string smallWeightErrorTagalog =
        "ILAGAY ANG MALIIT NA TIMBANG SA BERDENG LINYA.";

    public float errorDisplayDuration = 2f;

    // =====================================================
    // ERROR SHAKE ANIMATION
    // =====================================================

    [Header("Error Shake Animation")]
    [Tooltip("Leave empty to automatically use the Error Text RectTransform.")]
    public RectTransform errorShakeTarget;

    [Tooltip("How long the shake animation lasts.")]
    public float shakeDuration = 0.25f;

    [Tooltip("Horizontal shake distance in UI units.")]
    public float shakeStrength = 6f;

    [Tooltip("Number of shake oscillations.")]
    public int shakeVibrato = 4;

    private Vector2 errorOriginalPosition;
    private Coroutine shakeCoroutine;

    // =====================================================
    // CORRECT ANSWER SOUND
    // =====================================================

    [Header("Correct Weight SFX")]
    [Tooltip("Plays when either weight is correctly placed.")]
    public AudioClip snapPopSound;

    [Range(0f, 1f)]
    public float snapPopVolume = 1f;

    // =====================================================
    // WRONG ANSWER SOUND
    // =====================================================

    [Header("Wrong Weight SFX")]
    [Tooltip("Plays when either weight is incorrectly placed.")]
    public AudioClip errorSFX;

    [Range(0f, 1f)]
    public float errorSFXVolume = 1f;

    // =====================================================
    // DRAG HINTS
    // =====================================================

    [Header("Drag Hints")]
    public GameObject largeWeightDragHint;
    public GameObject smallWeightDragHint;

    // =====================================================
    // AFTER LARGE WEIGHT
    // =====================================================

    [Header("After Large Weight Is Placed")]
    [Tooltip("GameObjects to show after the large weight is successfully placed.")]
    public GameObject[] gameObjectsToShowAfterLargeWeight;

    [Tooltip("GameObjects to hide after the large weight is successfully placed.")]
    public GameObject[] gameObjectsToHideAfterLargeWeight;

    // =====================================================
    // AFTER SMALL WEIGHT
    // =====================================================

    [Header("After Small Weight Is Placed")]
    [Tooltip("GameObjects to show after the small weight is successfully placed.")]
    public GameObject[] gameObjectsToShowAfterSmallWeight;

    [Tooltip("GameObjects to hide after the small weight is successfully placed.")]
    public GameObject[] gameObjectsToHideAfterSmallWeight;

    // =====================================================
    // GAME STATE
    // =====================================================

    private enum ScaleStep
    {
        LargeWeight,
        SmallWeight,
        Complete
    }

    private ScaleStep currentStep;

    private float errorTimer;
    private bool showingError;

    // Tracks which error is currently displayed.
    private enum ErrorType
    {
        None,
        LargeWeight,
        SmallWeight
    }

    private ErrorType currentErrorType = ErrorType.None;

    private LanguageManager.Language lastDisplayedLanguage;

    // =====================================================
    // AWAKE
    // =====================================================

    private void Awake()
    {
        if (errorShakeTarget == null && errorText != null)
        {
            errorShakeTarget = errorText.rectTransform;
        }

        if (errorShakeTarget != null)
        {
            errorOriginalPosition =
                errorShakeTarget.anchoredPosition;
        }
    }

    // =====================================================
    // START
    // =====================================================

    private void Start()
    {
        currentStep = ScaleStep.LargeWeight;

        // LARGE WEIGHT SETUP

        if (largeWeight != null)
        {
            largeWeight.Lock();

            largeWeight.onSnapped.AddListener(
                OnLargeWeightSnapped
            );

            largeWeight.onInvalidDrop.AddListener(
                OnLargeWeightInvalidDrop
            );
        }

        // SMALL WEIGHT SETUP

        if (smallWeight != null)
        {
            smallWeight.Lock();

            smallWeight.onSnapped.AddListener(
                OnSmallWeightSnapped
            );

            smallWeight.onInvalidDrop.AddListener(
                OnSmallWeightInvalidDrop
            );
        }

        // DRAG HINTS

        if (largeWeightDragHint != null)
            largeWeightDragHint.SetActive(true);

        if (smallWeightDragHint != null)
            smallWeightDragHint.SetActive(false);

        HideError();

        // Begin the mini-game immediately.
        if (largeWeight != null)
            largeWeight.Unlock();
    }

    // =====================================================
    // UPDATE
    // =====================================================

    private void Update()
    {
        UpdateErrorMessage();
        UpdateErrorLanguage();
    }

    // =====================================================
    // LARGE WEIGHT SUCCESS
    // =====================================================

    private void OnLargeWeightSnapped()
    {
        if (currentStep != ScaleStep.LargeWeight)
            return;

        Debug.Log("Large weight successfully placed.");

        PlayCorrectSound();

        if (largeWeightDragHint != null)
            largeWeightDragHint.SetActive(false);

        if (largeWeight != null)
            largeWeight.Lock();

        ApplyGameObjectArrays(
            gameObjectsToShowAfterLargeWeight,
            gameObjectsToHideAfterLargeWeight
        );

        StartSmallWeightStep();
    }

    // =====================================================
    // LARGE WEIGHT INVALID DROP
    // =====================================================

    private void OnLargeWeightInvalidDrop()
    {
        if (currentStep != ScaleStep.LargeWeight)
            return;

        Debug.Log("Large weight placed incorrectly.");

        PlayErrorSound();

        ShowError(ErrorType.LargeWeight);
    }

    // =====================================================
    // START SMALL WEIGHT STEP
    // =====================================================

    private void StartSmallWeightStep()
    {
        currentStep = ScaleStep.SmallWeight;

        if (largeWeight != null)
            largeWeight.Lock();

        if (smallWeight != null)
            smallWeight.Unlock();

        if (smallWeightDragHint != null)
            smallWeightDragHint.SetActive(true);

        if (largeWeightDragHint != null)
            largeWeightDragHint.SetActive(false);
    }

    // =====================================================
    // SMALL WEIGHT SUCCESS
    // =====================================================

    private void OnSmallWeightSnapped()
    {
        if (currentStep != ScaleStep.SmallWeight)
            return;

        Debug.Log("Small weight successfully placed.");

        PlayCorrectSound();

        currentStep = ScaleStep.Complete;

        if (smallWeightDragHint != null)
            smallWeightDragHint.SetActive(false);

        if (largeWeight != null)
            largeWeight.Lock();

        if (smallWeight != null)
            smallWeight.Lock();

        ApplyGameObjectArrays(
            gameObjectsToShowAfterSmallWeight,
            gameObjectsToHideAfterSmallWeight
        );
    }

    // =====================================================
    // SMALL WEIGHT INVALID DROP
    // =====================================================

    private void OnSmallWeightInvalidDrop()
    {
        if (currentStep != ScaleStep.SmallWeight)
            return;

        Debug.Log("Small weight placed incorrectly.");

        PlayErrorSound();

        ShowError(ErrorType.SmallWeight);
    }

    // =====================================================
    // AUDIO MANAGER SFX
    // =====================================================

    private void PlayCorrectSound()
    {
        if (snapPopSound != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(
                snapPopSound,
                snapPopVolume
            );
        }
    }

    private void PlayErrorSound()
    {
        if (errorSFX != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(
                errorSFX,
                errorSFXVolume
            );
        }
    }

    // =====================================================
    // SHOW ERROR
    // =====================================================

    private void ShowError(ErrorType errorType)
    {
        if (errorText == null)
            return;

        currentErrorType = errorType;

        errorText.gameObject.SetActive(true);

        RefreshErrorText();

        errorTimer = errorDisplayDuration;
        showingError = true;

        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            shakeCoroutine = null;
        }

        if (errorShakeTarget != null)
        {
            errorShakeTarget.anchoredPosition =
                errorOriginalPosition;

            shakeCoroutine = StartCoroutine(
                ShakeError()
            );
        }
    }

    // =====================================================
    // REFRESH ERROR TEXT
    // =====================================================

    private void RefreshErrorText()
    {
        if (errorText == null)
            return;

        bool isFilipino =
            LanguageManager.Instance != null &&
            LanguageManager.Instance.CurrentLanguage ==
            LanguageManager.Language.Filipino;

        switch (currentErrorType)
        {
            case ErrorType.LargeWeight:

                errorText.text =
                    isFilipino &&
                    !string.IsNullOrWhiteSpace(largeWeightErrorTagalog)
                    ? largeWeightErrorTagalog
                    : largeWeightError;

                break;

            case ErrorType.SmallWeight:

                errorText.text =
                    isFilipino &&
                    !string.IsNullOrWhiteSpace(smallWeightErrorTagalog)
                    ? smallWeightErrorTagalog
                    : smallWeightError;

                break;
        }

        lastDisplayedLanguage =
            LanguageManager.Instance != null
            ? LanguageManager.Instance.CurrentLanguage
            : default;
    }

    // =====================================================
    // UPDATE ERROR LANGUAGE
    // =====================================================

    private void UpdateErrorLanguage()
    {
        if (!showingError || currentErrorType == ErrorType.None)
            return;

        if (LanguageManager.Instance == null)
            return;

        LanguageManager.Language currentLanguage =
            LanguageManager.Instance.CurrentLanguage;

        if (currentLanguage != lastDisplayedLanguage)
        {
            RefreshErrorText();
        }
    }

    // =====================================================
    // ERROR SHAKE ANIMATION
    // =====================================================

    private System.Collections.IEnumerator ShakeError()
    {
        if (errorShakeTarget == null)
            yield break;

        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, shakeDuration);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / duration
            );

            float strength = Mathf.Lerp(
                shakeStrength,
                0f,
                progress
            );

            float offset = Mathf.Sin(
                progress * shakeVibrato * Mathf.PI * 2f
            ) * strength;

            errorShakeTarget.anchoredPosition =
                errorOriginalPosition +
                new Vector2(offset, 0f);

            yield return null;
        }

        errorShakeTarget.anchoredPosition =
            errorOriginalPosition;

        shakeCoroutine = null;
    }

    // =====================================================
    // UPDATE ERROR MESSAGE
    // =====================================================

    private void UpdateErrorMessage()
    {
        if (!showingError)
            return;

        errorTimer -= Time.unscaledDeltaTime;

        if (errorTimer <= 0f)
            HideError();
    }

    // =====================================================
    // HIDE ERROR
    // =====================================================

    private void HideError()
    {
        showingError = false;
        errorTimer = 0f;
        currentErrorType = ErrorType.None;

        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            shakeCoroutine = null;
        }

        if (errorShakeTarget != null)
        {
            errorShakeTarget.anchoredPosition =
                errorOriginalPosition;
        }

        if (errorText != null)
        {
            errorText.text = "";
            errorText.gameObject.SetActive(false);
        }
    }

    // =====================================================
    // APPLY GAMEOBJECT ARRAYS
    // =====================================================

    private void ApplyGameObjectArrays(
        GameObject[] objectsToShow,
        GameObject[] objectsToHide
    )
    {
        if (objectsToHide != null)
        {
            foreach (GameObject obj in objectsToHide)
            {
                if (obj != null)
                    obj.SetActive(false);
            }
        }

        if (objectsToShow != null)
        {
            foreach (GameObject obj in objectsToShow)
            {
                if (obj != null)
                    obj.SetActive(true);
            }
        }
    }

    // =====================================================
    // DESTROY
    // =====================================================

    private void OnDestroy()
    {
        if (largeWeight != null)
        {
            largeWeight.onSnapped.RemoveListener(
                OnLargeWeightSnapped
            );

            largeWeight.onInvalidDrop.RemoveListener(
                OnLargeWeightInvalidDrop
            );
        }

        if (smallWeight != null)
        {
            smallWeight.onSnapped.RemoveListener(
                OnSmallWeightSnapped
            );

            smallWeight.onInvalidDrop.RemoveListener(
                OnSmallWeightInvalidDrop
            );
        }
    }
}