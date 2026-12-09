
using UnityEngine;
using TMPro;

public class ChapterCompleteScreen : MonoBehaviour
{
    //====================================================
    // UI
    //====================================================

    [Header("Chapter Complete UI")]
    public TMP_Text chapterTitleText;
    public TMP_Text descriptionText;

    //====================================================
    // CHARACTER
    //====================================================

    [Header("Character")]
    public Transform characterContainer;

    //====================================================
    // QUIZ
    //====================================================

    [Header("Quiz")]
    public ChapterQuizManager quizManager;

    //====================================================
    // NEXT SCREEN
    //====================================================

    [Header("Next Screen")]
    public GameObject greatWorkScreen;

    //====================================================
    // CHAPTER DATA
    //====================================================

    [Header("Chapter Data")]
    [HideInInspector]
    public string chapterFileName;

    //====================================================
    // PRIVATE VARIABLES
    //====================================================

    private QuizData chapterData;
    private GameObject currentCharacter;

    private int lastLanguage = -1;

    //====================================================
    // START
    //====================================================

    void Start()
    {
        // Get the chapter selected by the quiz button
        chapterFileName = QuizSceneData.chapterFileName;

        Debug.Log(
            "[ChapterComplete] Loading chapter: " +
            chapterFileName
        );

        LoadChapterData();
        ShowChapterComplete();

        // Remember the current language
        if (LanguageManager.Instance != null)
        {
            lastLanguage =
                (int)LanguageManager.Instance.CurrentLanguage;
        }
    }

    //====================================================
    // LIVE LANGUAGE CHECK
    //====================================================

    void Update()
    {
        if (LanguageManager.Instance == null)
            return;

        int currentLanguage =
            (int)LanguageManager.Instance.CurrentLanguage;

        if (currentLanguage != lastLanguage)
        {
            lastLanguage = currentLanguage;

            UpdateLocalizedTexts();
        }
    }

    //====================================================
    // LANGUAGE HELPER
    //====================================================

    bool IsFilipino()
    {
        return LanguageManager.Instance != null &&
               LanguageManager.Instance.CurrentLanguage ==
               LanguageManager.Language.Filipino;
    }

    //====================================================
    // UPDATE LOCALIZED TEXTS
    //====================================================

    void UpdateLocalizedTexts()
    {
        if (chapterData == null)
            return;

        bool filipino = IsFilipino();

        // Chapter title
        if (chapterTitleText != null)
        {
            chapterTitleText.text =
                filipino &&
                !string.IsNullOrEmpty(chapterData.titleTagalog)
                    ? chapterData.titleTagalog
                    : chapterData.title;
        }

        // Chapter description
        if (descriptionText != null)
        {
            descriptionText.text =
                filipino &&
                !string.IsNullOrEmpty(chapterData.subtitleTagalog)
                    ? chapterData.subtitleTagalog
                    : chapterData.subtitle;
        }
    }

    //====================================================
    // LOAD CHAPTER DATA
    //====================================================

    void LoadChapterData()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>(
            "Quizzes/" + chapterFileName
        );

        if (jsonFile == null)
        {
            Debug.LogError(
                "[ChapterComplete] Could not find quiz: " +
                chapterFileName
            );

            return;
        }

        chapterData = JsonUtility.FromJson<QuizData>(
            jsonFile.text
        );

        if (chapterData == null)
        {
            Debug.LogError(
                "[ChapterComplete] Failed to read JSON."
            );

            return;
        }
    }

    //====================================================
    // CONTINUE TO GREAT WORK
    //====================================================

    public void ContinueToGreatwork()
    {
        // Hide Chapter Complete screen
        gameObject.SetActive(false);

        // Show Great Work screen
        if (greatWorkScreen != null)
        {
            greatWorkScreen.SetActive(true);
        }
        else
        {
            Debug.LogError(
                "[ChapterComplete] Great Work Screen is not assigned."
            );
        }
    }

    //====================================================
    // SHOW CHAPTER COMPLETE
    //====================================================

    void ShowChapterComplete()
    {
        if (chapterData == null)
            return;

        // Update localized UI
        UpdateLocalizedTexts();

        // Show character only once
        ShowCharacter(
            chapterData.introCharacterPrefab
        );
    }

    //====================================================
    // SHOW CHARACTER
    //====================================================

    void ShowCharacter(string prefabName)
    {
        if (string.IsNullOrEmpty(prefabName))
        {
            Debug.LogWarning(
                "[ChapterComplete] No character prefab assigned."
            );

            return;
        }

        // Remove previous character
        if (currentCharacter != null)
        {
            Destroy(currentCharacter);
        }

        // Load character from Resources
        GameObject characterPrefab =
            Resources.Load<GameObject>(
                "Quiz Character Intros/" + prefabName
            );

        if (characterPrefab == null)
        {
            Debug.LogError(
                "[ChapterComplete] Could not find character prefab: " +
                prefabName
            );

            return;
        }

        // Create character
        if (characterContainer != null)
        {
            currentCharacter = Instantiate(
                characterPrefab,
                characterContainer
            );

            currentCharacter.transform.localPosition =
                Vector3.zero;

            currentCharacter.transform.localScale =
                Vector3.one;
        }
        else
        {
            currentCharacter = Instantiate(
                characterPrefab
            );
        }
    }
}
