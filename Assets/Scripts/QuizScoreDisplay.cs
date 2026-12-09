
using UnityEngine;
using TMPro;

public class QuizScoreDisplay : MonoBehaviour
{
    [Header("Chapter Parents")]
    public GameObject chapter1;
    public GameObject chapter2;
    public GameObject chapter3;
    public GameObject chapter4;
    public GameObject chapter5;

    private LanguageManager.Language lastKnownLanguage;

    private void Start()
    {
        if (LanguageManager.Instance != null)
        {
            lastKnownLanguage = LanguageManager.Instance.CurrentLanguage;
        }

        UpdateQuizScores();
    }

    private void Update()
    {
        if (LanguageManager.Instance == null)
            return;

        LanguageManager.Language currentLanguage =
            LanguageManager.Instance.CurrentLanguage;

        // Detect language changes
        if (currentLanguage != lastKnownLanguage)
        {
            lastKnownLanguage = currentLanguage;
            UpdateQuizScores();
        }
    }

    public void UpdateQuizScores()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError("[QuizScoreDisplay] SaveManager not found!");
            return;
        }

        bool isFilipino =
            LanguageManager.Instance != null &&
            LanguageManager.Instance.CurrentLanguage ==
            LanguageManager.Language.Filipino;

        string chapterLabel = isFilipino ? "Kabanata" : "Chapter";

        // Find TMP inside each chapter
        TMP_Text chapter1Text = chapter1 != null
            ? chapter1.GetComponentInChildren<TMP_Text>(true) : null;

        TMP_Text chapter2Text = chapter2 != null
            ? chapter2.GetComponentInChildren<TMP_Text>(true) : null;

        TMP_Text chapter3Text = chapter3 != null
            ? chapter3.GetComponentInChildren<TMP_Text>(true) : null;

        TMP_Text chapter4Text = chapter4 != null
            ? chapter4.GetComponentInChildren<TMP_Text>(true) : null;

        TMP_Text chapter5Text = chapter5 != null
            ? chapter5.GetComponentInChildren<TMP_Text>(true) : null;

        // Get scores
        int score1 = SaveManager.Instance.GetQuizScore("Chapter1");
        int score2 = SaveManager.Instance.GetQuizScore("Chapter2");
        int score3 = SaveManager.Instance.GetQuizScore("Chapter3");
        int score4 = SaveManager.Instance.GetQuizScore("Chapter4");
        int score5 = SaveManager.Instance.GetQuizScore("Chapter5");

        // Display scores
        if (chapter1Text != null)
            chapter1Text.text = $"{chapterLabel} 1: {score1}/5";

        if (chapter2Text != null)
            chapter2Text.text = $"{chapterLabel} 2: {score2}/5";

        if (chapter3Text != null)
            chapter3Text.text = $"{chapterLabel} 3: {score3}/5";

        if (chapter4Text != null)
            chapter4Text.text = $"{chapterLabel} 4: {score4}/5";

        if (chapter5Text != null)
            chapter5Text.text = $"{chapterLabel} 5: {score5}/5";
    }
}
