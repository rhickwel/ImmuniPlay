
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Ch5SymptomGameManager : MonoBehaviour
{
    public enum Disease
    {
        Measles,
        Mumps,
        Rubella
    }

    [System.Serializable]
    public class SymptomQuestion
    {
        [Header("Symptom Image")]
        public Texture2D symptomImage;

        [Header("Symptom Animation")]
        public RuntimeAnimatorController symptomAnimator;

        [Header("Question")]
        [TextArea(2, 5)]
        public string symptomDescription;

        public Disease correctAnswer;
    }

    [Header("Questions")]
    [SerializeField] private SymptomQuestion[] questions;

    [Header("Symptom Display")]
    [SerializeField] private Image symptomDisplay;
    [SerializeField] private Animator symptomAnimator;
    [SerializeField] private TMP_Text symptomDescriptionText;

    [Header("Answer Buttons")]
    [SerializeField] private Button measlesButton;
    [SerializeField] private Button mumpsButton;
    [SerializeField] private Button rubellaButton;

    [Header("Feedback Objects")]
    [SerializeField] private GameObject checkObject;
    [SerializeField] private CanvasGroup checkCanvasGroup;
    [SerializeField] private GameObject wrongObject;
    [SerializeField] private CanvasGroup wrongCanvasGroup;

    [Header("Feedback Animation")]
    [SerializeField] private float popDuration = 0.3f;
    [SerializeField] private float holdDuration = 0.5f;
    [SerializeField] private float fadeDuration = 0.25f;
    [SerializeField] private float initialScale = 0.5f;
    [SerializeField] private float overshootScale = 1.2f;

    [Header("Wrong Animation")]
    [SerializeField] private float shakeAmount = 10f;
    [SerializeField] private float shakeDuration = 0.2f;

    private List<int> questionOrder = new List<int>();

    private int currentQuestionIndex;
    private int score;

    private bool isProcessingAnswer;
    private bool hasAnswered;

    private Sprite currentRuntimeSprite;

    private RectTransform checkRect;
    private RectTransform wrongRect;

    private Vector3 checkOriginalScale;
    private Vector3 wrongOriginalScale;

    private void Awake()
    {
        checkRect = checkObject.GetComponent<RectTransform>();
        wrongRect = wrongObject.GetComponent<RectTransform>();

        checkOriginalScale = checkRect.localScale;
        wrongOriginalScale = wrongRect.localScale;

        PrepareFeedback(checkObject, checkCanvasGroup);
        PrepareFeedback(wrongObject, wrongCanvasGroup);
    }

    private void Start()
    {
        measlesButton.onClick.AddListener(
            () => SubmitAnswer(Disease.Measles));

        mumpsButton.onClick.AddListener(
            () => SubmitAnswer(Disease.Mumps));

        rubellaButton.onClick.AddListener(
            () => SubmitAnswer(Disease.Rubella));

        InitializeGame();
    }

    private void PrepareFeedback(
        GameObject feedbackObject,
        CanvasGroup canvasGroup)
    {
        feedbackObject.SetActive(false);

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    private void InitializeGame()
    {
        score = 0;
        currentQuestionIndex = 0;

        hasAnswered = false;
        isProcessingAnswer = false;

        questionOrder.Clear();

        for (int i = 0; i < questions.Length; i++)
        {
            questionOrder.Add(i);
        }

        ShuffleQuestions();
        LoadQuestion();
    }

    private void ShuffleQuestions()
    {
        for (int i = 0; i < questionOrder.Count; i++)
        {
            int randomIndex = Random.Range(
                i, questionOrder.Count);

            int temp = questionOrder[i];

            questionOrder[i] = questionOrder[randomIndex];

            questionOrder[randomIndex] = temp;
        }
    }

    private void LoadQuestion()
    {
        if (currentQuestionIndex >= questions.Length)
        {
            FinishGame();
            return;
        }

        hasAnswered = false;
        isProcessingAnswer = false;

        SetAnswerButtons(true);

        int questionIndex =
            questionOrder[currentQuestionIndex];

        SymptomQuestion question = questions[questionIndex];

        // Remove previous runtime sprite
        if (currentRuntimeSprite != null)
        {
            Destroy(currentRuntimeSprite);
            currentRuntimeSprite = null;
        }

        // Display Texture2D through UI Image
        if (question.symptomImage != null)
        {
            Texture2D texture = question.symptomImage;

            currentRuntimeSprite = Sprite.Create(
                texture,
                new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f)
            );

            symptomDisplay.sprite = currentRuntimeSprite;
            symptomDisplay.enabled = true;
        }
        else
        {
            symptomDisplay.sprite = null;
            symptomDisplay.enabled = false;
        }

        // Change symptom Animator Controller
        symptomAnimator.runtimeAnimatorController =
            question.symptomAnimator;

        symptomAnimator.Rebind();
        symptomAnimator.Update(0f);

        // Display description
        symptomDescriptionText.text =
            question.symptomDescription;
    }

    private void SubmitAnswer(Disease selectedAnswer)
    {
        if (isProcessingAnswer || hasAnswered)
            return;

        int questionIndex =
            questionOrder[currentQuestionIndex];

        SymptomQuestion question = questions[questionIndex];

        bool isCorrect =
            selectedAnswer == question.correctAnswer;

        isProcessingAnswer = true;

        SetAnswerButtons(false);

        if (isCorrect)
        {
            hasAnswered = true;
            score++;

            StartCoroutine(ShowCorrectFeedback());
        }
        else
        {
            StartCoroutine(ShowWrongFeedback());
        }
    }

    // CORRECT FEEDBACK
    private IEnumerator ShowCorrectFeedback()
    {
        checkObject.SetActive(true);

        checkRect.localScale = checkOriginalScale * initialScale;
        checkCanvasGroup.alpha = 0f;

        // Pop animation
        float elapsed = 0f;

        while (elapsed < popDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / popDuration);

            float scale = Mathf.Lerp(
                initialScale,
                overshootScale,
                EaseOutBack(t)
            );

            checkRect.localScale = checkOriginalScale * scale;
            checkCanvasGroup.alpha = t;

            yield return null;
        }

        // Settle to normal scale
        elapsed = 0f;

        while (elapsed < 0.12f)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / 0.12f);

            float scale = Mathf.Lerp(
                overshootScale, 1f, EaseOutBack(t)
            );

            checkRect.localScale = checkOriginalScale * scale;

            yield return null;
        }

        checkRect.localScale = checkOriginalScale;

        // Hold
        yield return WaitUnscaled(holdDuration);

        // Fade and shrink
        elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / fadeDuration);

            checkCanvasGroup.alpha = 1f - t;

            checkRect.localScale = Vector3.Lerp(
                checkOriginalScale,
                checkOriginalScale * 0.7f,
                t
            );

            yield return null;
        }

        checkObject.SetActive(false);

        checkCanvasGroup.alpha = 0f;
        checkRect.localScale = checkOriginalScale;

        // Move to next question
        LoadNextQuestion();
    }

    // WRONG FEEDBACK
    private IEnumerator ShowWrongFeedback()
    {
        wrongObject.SetActive(true);

        wrongRect.localScale = wrongOriginalScale * initialScale;
        wrongCanvasGroup.alpha = 0f;

        // Pop animation
        float elapsed = 0f;

        while (elapsed < popDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / popDuration);

            float scale = Mathf.Lerp(
                initialScale,
                overshootScale,
                EaseOutBack(t)
            );

            wrongRect.localScale = wrongOriginalScale * scale;
            wrongCanvasGroup.alpha = t;

            yield return null;
        }

        // Settle
        wrongRect.localScale = wrongOriginalScale;

        // Shake animation
        elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / shakeDuration);

            float shake = Mathf.Sin(t * Mathf.PI * 6f)
                          * shakeAmount
                          * (1f - t);

            wrongRect.anchoredPosition =
                Vector2.right * shake;

            yield return null;
        }

        wrongRect.anchoredPosition = Vector2.zero;

        // Hold
        yield return WaitUnscaled(holdDuration);

        // Fade and shrink
        elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / fadeDuration);

            wrongCanvasGroup.alpha = 1f - t;

            wrongRect.localScale = Vector3.Lerp(
                wrongOriginalScale,
                wrongOriginalScale * 0.7f,
                t
            );

            yield return null;
        }

        wrongObject.SetActive(false);

        wrongCanvasGroup.alpha = 0f;
        wrongRect.localScale = wrongOriginalScale;
        wrongRect.anchoredPosition = Vector2.zero;

        // Allow player to try again
        isProcessingAnswer = false;

        SetAnswerButtons(true);
    }

    private IEnumerator WaitUnscaled(float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
    }

    private float EaseOutBack(float t)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;

        return 1f + c3 * Mathf.Pow(t - 1f, 3f)
                   + c1 * Mathf.Pow(t - 1f, 2f);
    }

    private void LoadNextQuestion()
    {
        currentQuestionIndex++;
        LoadQuestion();
    }

    private void SetAnswerButtons(bool interactable)
    {
        measlesButton.interactable = interactable;
        mumpsButton.interactable = interactable;
        rubellaButton.interactable = interactable;
    }

    private void FinishGame()
    {
        symptomDisplay.enabled = false;
        symptomDescriptionText.text = "";

        SetAnswerButtons(false);

        Debug.Log(
            $"Symptom Game Finished! Score: {score}/{questions.Length}"
        );

        // Add completion panel here.
    }

    private void OnDestroy()
    {
        if (currentRuntimeSprite != null)
            Destroy(currentRuntimeSprite);
    }
}
