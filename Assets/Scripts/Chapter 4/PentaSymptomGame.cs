
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class DiseaseDescriptionMiniGame : MonoBehaviour
{
    [System.Serializable]
    public class DiseaseButton
    {
        [Header("Button References")]
        public Button button;

        [Tooltip("CanvasGroup attached to the button's ROOT GameObject.")]
        public CanvasGroup canvasGroup;

        public GameObject checkMark;
        public GameObject wrongMark;
    }

    [Header("Description")]
    [SerializeField] private TMP_Text descriptionText;

    [TextArea(3, 5)]
    [SerializeField] private string[] descriptions = new string[5];

    [Header("Tagalog Descriptions")]
    [TextArea(3, 5)]
    [SerializeField] private string[] descriptionsTagalog = new string[5];

    [Header("Disease Buttons")]
    [SerializeField] private DiseaseButton[] diseaseButtons = new DiseaseButton[5];

    [Header("Correct Answers")]
    [Tooltip("Button index corresponding to each description index.")]
    [SerializeField] private int[] correctAnswerIndices = new int[5];

    [Header("Randomization")]
    [SerializeField] private bool randomizeDescriptions = true;

    [Header("Wrong Answer Feedback")]
    [SerializeField] private float wrongAnswerDuration = 0.8f;
    [SerializeField] private float shakeDuration = 0.25f;
    [SerializeField] private float shakeStrength = 6f;
    [SerializeField] private float shakeSpeed = 30f;

    [Header("Wrong Answer SFX")]
    [SerializeField] private AudioClip wrongAnswerSFX;
    [Range(0f, 1f)]
    [SerializeField] private float wrongAnswerSFXVolume = 1f;

    [Header("Correct Answer Feedback")]
    [Range(0f, 1f)]
    [SerializeField] private float correctButtonAlpha = 0.5f;

    [Header("Correct Answer SFX")]
    [SerializeField] private AudioClip correctAnswerSFX;
    [Range(0f, 1f)]
    [SerializeField] private float correctAnswerSFXVolume = 1f;

    [Header("Completion Settings")]
    [SerializeField] private float completionDelay = 1.5f;

    [SerializeField] private GameObject[] enableOnComplete;
    [SerializeField] private GameObject[] disableOnComplete;

    private int currentQuestionIndex = 0;
    private int[] questionOrder;
    private Coroutine[] wrongCoroutines;
    private bool isComplete = false;
    private int lastLanguage = -1;

    private void Update()
    {
        int currentLanguage = GetCurrentLanguage();

        if (currentLanguage != lastLanguage)
        {
            lastLanguage = currentLanguage;
            ShowDescription();
        }
    }

    private int GetCurrentLanguage()
    {
        if (LanguageManager.Instance == null)
            return -1;

        return (int)LanguageManager.Instance.CurrentLanguage;
    }

    private void Start()
    {
        InitializeMiniGame();
    }

    public void InitializeMiniGame()
    {
        StopAllCoroutines();

        currentQuestionIndex = 0;
        isComplete = false;
        lastLanguage = GetCurrentLanguage();

        questionOrder = new int[descriptions.Length];
        wrongCoroutines = new Coroutine[diseaseButtons.Length];

        for (int i = 0; i < questionOrder.Length; i++)
        {
            questionOrder[i] = i;
        }

        if (randomizeDescriptions)
        {
            for (int i = questionOrder.Length - 1; i > 0; i--)
            {
                int randomIndex = Random.Range(0, i + 1);

                int temp = questionOrder[i];
                questionOrder[i] = questionOrder[randomIndex];
                questionOrder[randomIndex] = temp;
            }
        }

        for (int i = 0; i < diseaseButtons.Length; i++)
        {
            DiseaseButton disease = diseaseButtons[i];

            if (disease.button == null)
                continue;

            disease.button.interactable = true;

            if (disease.canvasGroup != null)
            {
                disease.canvasGroup.alpha = 1f;
                disease.canvasGroup.interactable = true;
                disease.canvasGroup.blocksRaycasts = true;
            }

            if (disease.checkMark != null)
                disease.checkMark.SetActive(false);

            if (disease.wrongMark != null)
                disease.wrongMark.SetActive(false);

            disease.button.onClick.RemoveAllListeners();

            int buttonIndex = i;

            disease.button.onClick.AddListener(
                () => SelectAnswer(buttonIndex)
            );
        }

        ShowDescription();
    }

    private void ShowDescription()
    {
        if (currentQuestionIndex >= questionOrder.Length)
            return;

        int actualQuestionIndex = questionOrder[currentQuestionIndex];

        bool isFilipino =
            LanguageManager.Instance != null &&
            LanguageManager.Instance.CurrentLanguage == LanguageManager.Language.Filipino;

        if (isFilipino && descriptionsTagalog != null &&
            actualQuestionIndex < descriptionsTagalog.Length &&
            !string.IsNullOrEmpty(descriptionsTagalog[actualQuestionIndex]))
        {
            descriptionText.text = descriptionsTagalog[actualQuestionIndex];
        }
        else
        {
            descriptionText.text = descriptions[actualQuestionIndex];
        }
    }

    public void SelectAnswer(int buttonIndex)
    {
        if (isComplete)
            return;

        if (buttonIndex < 0 || buttonIndex >= diseaseButtons.Length)
            return;

        if (currentQuestionIndex >= questionOrder.Length)
            return;

        int actualQuestionIndex = questionOrder[currentQuestionIndex];
        int correctButtonIndex = correctAnswerIndices[actualQuestionIndex];

        if (buttonIndex == correctButtonIndex)
        {
            CorrectAnswer(buttonIndex);
        }
        else
        {
            WrongAnswer(buttonIndex);
        }
    }

    private void CorrectAnswer(int buttonIndex)
    {
        DiseaseButton selected = diseaseButtons[buttonIndex];

        // Play correct answer SFX.
        if (correctAnswerSFX != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(
                correctAnswerSFX,
                correctAnswerSFXVolume
            );
        }

        if (selected.checkMark != null)
            selected.checkMark.SetActive(true);

        selected.button.interactable = false;

        if (selected.canvasGroup != null)
        {
            selected.canvasGroup.alpha = correctButtonAlpha;
            selected.canvasGroup.interactable = false;
            selected.canvasGroup.blocksRaycasts = false;
        }

        currentQuestionIndex++;

        if (currentQuestionIndex >= questionOrder.Length)
        {
            isComplete = true;
            StartCoroutine(CompleteMiniGame());
        }
        else
        {
            ShowDescription();
        }
    }

    private void WrongAnswer(int buttonIndex)
    {
        DiseaseButton selected = diseaseButtons[buttonIndex];

        if (selected.wrongMark == null)
            return;

        if (wrongCoroutines[buttonIndex] != null)
        {
            StopCoroutine(wrongCoroutines[buttonIndex]);
        }

        wrongCoroutines[buttonIndex] = StartCoroutine(
            WrongAnswerFeedback(buttonIndex)
        );
    }

    private IEnumerator WrongAnswerFeedback(int buttonIndex)
    {
        DiseaseButton selected = diseaseButtons[buttonIndex];
        GameObject wrongMark = selected.wrongMark;

        RectTransform rectTransform =
            selected.button.GetComponent<RectTransform>();

        Vector2 originalPosition = rectTransform.anchoredPosition;

        // Show red X.
        wrongMark.SetActive(true);

        // Play wrong answer SFX when X appears.
        if (wrongAnswerSFX != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(
                wrongAnswerSFX,
                wrongAnswerSFXVolume
            );
        }

        float elapsed = 0f;

        while (elapsed < wrongAnswerDuration)
        {
            elapsed += Time.deltaTime;

            if (elapsed < shakeDuration)
            {
                float progress = elapsed / shakeDuration;

                float currentStrength = Mathf.Lerp(
                    shakeStrength,
                    0f,
                    progress
                );

                float offsetX = Mathf.Sin(
                    elapsed * shakeSpeed
                ) * currentStrength;

                rectTransform.anchoredPosition = new Vector2(
                    originalPosition.x + offsetX,
                    originalPosition.y
                );
            }
            else
            {
                rectTransform.anchoredPosition = originalPosition;
            }

            yield return null;
        }

        rectTransform.anchoredPosition = originalPosition;
        wrongMark.SetActive(false);

        wrongCoroutines[buttonIndex] = null;
    }

    private IEnumerator CompleteMiniGame()
    {
        Debug.Log("Disease Description Mini-Game Completed!");

        yield return new WaitForSeconds(completionDelay);

        foreach (GameObject obj in enableOnComplete)
        {
            if (obj != null)
                obj.SetActive(true);
        }

        foreach (GameObject obj in disableOnComplete)
        {
            if (obj != null)
                obj.SetActive(false);
        }
    }

    public void RestartMiniGame()
    {
        InitializeMiniGame();
    }
}
