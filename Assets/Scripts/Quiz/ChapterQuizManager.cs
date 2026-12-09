
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ChapterQuizManager : MonoBehaviour
{
    //====================================================
    // QUESTION UI
    //====================================================

    [Header("Question UI")]
    public TMP_Text questionNumberText;
    public TMP_Text questionText;

    //====================================================
    // ANSWER BUTTONS
    //====================================================

    [Header("Answer Buttons")]
    public Button[] answerButtons;
    public TMP_Text[] answerTexts;

    //====================================================
    // QUIZ / RESULT SCENES
    //====================================================

    [Header("Quiz / Result Scenes")]
    public GameObject quizScene;
    public GameObject resultScene;

    //====================================================
    // NURSE CHARACTERS
    //====================================================

    [Header("Nurse Characters")]
    public GameObject quizNurse;
    public GameObject correctNurse;
    public GameObject wrongNurse;

    //====================================================
    // RESULT PANEL
    //====================================================

    [Header("Result Panel")]
    public GameObject resultPanel;
    public TMP_Text resultText;
    public TMP_Text explanationText;
    public Image resultIcon;

    //====================================================
    // RESULT ICONS
    //====================================================

    [Header("Result Icons")]
    public Sprite correctIcon;
    public Sprite wrongIcon;

    //====================================================
    // ANSWER AUDIO
    //====================================================

    [Header("Answer Audio")]
    [Tooltip("Sound played when the player selects the correct answer.")]
    public AudioClip correctAnswerSFX;

    [Tooltip("Sound played when the player selects the wrong answer.")]
    public AudioClip wrongAnswerSFX;

    //====================================================
    // NEXT BUTTON
    //====================================================

    [Header("Next Button")]
    public Button nextButton;

    //====================================================
    // QUIZ
    //====================================================

    [Header("Quiz")]
    public string chapterFileName = "Chapter1";
    public int maxQuestions = 5;
    public int passingScore = 3;

    //====================================================
    // QUIZ COMPLETION
    //====================================================

    public GameObject quizCompletion;
    public GameObject passedNurse;
    public GameObject failedNurse;
    public TMP_Text completionTitleText;
    public TMP_Text completionScoreText;

    [Header("Completion Buttons")]
    public Button replayQuizButton;
    public Button nextChapterButton;

    //====================================================
    // PRIVATE VARIABLES
    //====================================================

    private QuizData quizData;
    private int currentQuestion = 0;
    private int score = 0;
    private bool answerSelected = false;

    private bool resultIsShowing = false;
    private bool lastAnswerWasCorrect = false;
    private bool completionIsShowing = false;

    private int lastLanguage = -1;

    //====================================================
    // START
    //====================================================

    void Start()
    {
        Debug.Log("=================================");
        Debug.Log("[QuizManager] START");
        Debug.Log("[QuizManager] QuizSceneData.chapterFileName = "
            + QuizSceneData.chapterFileName);
        Debug.Log("[QuizManager] QuizSceneData.nextChapterScene = "
            + QuizSceneData.nextChapterScene);
        Debug.Log("[QuizManager] Inspector chapterFileName = "
            + chapterFileName);
        Debug.Log("=================================");

        // Use chapter selected by previous scene
        if (!string.IsNullOrEmpty(QuizSceneData.chapterFileName))
        {
            chapterFileName = QuizSceneData.chapterFileName;
        }

        Debug.Log("[Quiz] FINAL chapterFileName = " + chapterFileName);

        // Save the next scene as the Continue checkpoint while inside the quiz
        if (SaveManager.Instance != null &&
            !string.IsNullOrEmpty(QuizSceneData.nextChapterScene))
        {
            SaveManager.Instance.SaveCurrentScene(
                QuizSceneData.nextChapterScene
            );

            Debug.Log("[Quiz] Continue checkpoint set to: "
                + QuizSceneData.nextChapterScene);
        }

        if (quizScene != null)
            quizScene.SetActive(false);

        if (resultScene != null)
            resultScene.SetActive(false);

        if (correctNurse != null)
            correctNurse.SetActive(false);

        if (wrongNurse != null)
            wrongNurse.SetActive(false);

        if (quizNurse != null)
            quizNurse.SetActive(false);

        if (quizCompletion != null)
            quizCompletion.SetActive(false);

        if (passedNurse != null)
            passedNurse.SetActive(false);

        if (failedNurse != null)
            failedNurse.SetActive(false);

        LoadQuiz();

        // Remember the current language
        if (LanguageManager.Instance != null)
        {
            lastLanguage = (int)LanguageManager.Instance.CurrentLanguage;
        }

        if (nextButton != null)
        {
            nextButton.onClick.RemoveAllListeners();
            nextButton.onClick.AddListener(NextQuestion);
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
            UpdateLocalizedUI();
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
    // UPDATE LOCALIZED UI
    //====================================================

    void UpdateLocalizedUI()
    {
        if (quizData == null || quizData.questions == null)
            return;

        // Quiz completion screen is currently visible
        if (completionIsShowing)
        {
            UpdateCompletionTexts();
            return;
        }

        // Answer result is currently visible
        if (resultIsShowing)
        {
            UpdateResultTexts();
            return;
        }

        // Otherwise, update the current question
        if (currentQuestion >= 0 &&
            currentQuestion < quizData.questions.Length)
        {
            UpdateQuestionTexts();
        }
    }

    //====================================================
    // UPDATE QUESTION TEXTS
    //====================================================

    void UpdateQuestionTexts()
    {
        if (quizData == null ||
            quizData.questions == null ||
            currentQuestion >= quizData.questions.Length)
            return;

        Question current = quizData.questions[currentQuestion];

        bool filipino = IsFilipino();

        if (questionNumberText != null)
        {
            questionNumberText.text = filipino
                ? "Tanong " + (currentQuestion + 1)
                    + " / " + quizData.questions.Length
                : "Question " + (currentQuestion + 1)
                    + " / " + quizData.questions.Length;
        }

        if (questionText != null)
        {
            questionText.text = filipino &&
                               !string.IsNullOrEmpty(current.questionTagalog)
                ? current.questionTagalog
                : current.question;
        }

        for (int i = 0; i < answerTexts.Length; i++)
        {
            if (i < current.answers.Length &&
                answerTexts[i] != null)
            {
                answerTexts[i].text = filipino &&
                                      !string.IsNullOrEmpty(
                                          current.answers[i].textTagalog)
                    ? current.answers[i].textTagalog
                    : current.answers[i].text;
            }
        }
    }

    //====================================================
    // UPDATE RESULT TEXTS
    //====================================================

    void UpdateResultTexts()
    {
        if (quizData == null ||
            quizData.questions == null ||
            currentQuestion >= quizData.questions.Length)
            return;

        Question current = quizData.questions[currentQuestion];
        bool filipino = IsFilipino();

        if (resultText != null)
        {
            resultText.text = lastAnswerWasCorrect
                ? (filipino
                    ? "<color=#5CA938>Tama!</color>"
                    : "<color=#5CA938>Correct!</color>")
                : (filipino
                    ? "<color=#EB7560>Mali!</color>"
                    : "<color=#EB7560>Wrong!</color>");
        }

        if (explanationText != null)
        {
            explanationText.text = filipino &&
                                  !string.IsNullOrEmpty(
                                      current.explanationTagalog)
                ? current.explanationTagalog
                : current.explanation;
        }
    }

    //====================================================
    // UPDATE COMPLETION TEXTS
    //====================================================

    void UpdateCompletionTexts()
    {
        if (quizData == null || quizData.questions == null)
            return;

        bool filipino = IsFilipino();
        bool passed = score >= passingScore;

        if (completionScoreText != null)
        {
            completionScoreText.text = filipino
                ? "Tama ang " + score
                    + " sa " + quizData.questions.Length
                    + " na sagot."
                : "You got " + score
                    + " out of " + quizData.questions.Length
                    + " correct.";
        }

        if (completionTitleText != null)
        {
            if (passed)
            {
                completionTitleText.text = filipino
                    ? "Magaling!"
                    : "Congratulations!";
            }
            else
            {
                completionTitleText.text = filipino
                    ? "Subukan Muli!"
                    : "Nice Try!";
            }
        }
    }

    //====================================================
    // START QUIZ
    //====================================================

    public void StartQuiz()
    {
        currentQuestion = 0;
        score = 0;
        answerSelected = false;

        resultIsShowing = false;
        completionIsShowing = false;

        if (quizScene != null)
            quizScene.SetActive(true);

        if (quizCompletion != null)
            quizCompletion.SetActive(false);

        if (quizNurse != null)
            quizNurse.SetActive(true);

        ShowQuestion();
    }

    //====================================================
    // LOAD QUIZ
    //====================================================

    void LoadQuiz()
    {
        Debug.Log(
            "[QuizManager] ACTUALLY LOADING: Resources/Quizzes/"
            + chapterFileName + ".json"
        );

        TextAsset jsonFile = Resources.Load<TextAsset>(
            "Quizzes/" + chapterFileName
        );

        if (jsonFile == null)
        {
            Debug.LogError(
                "[QuizManager] Could not find quiz: " + chapterFileName
            );
            return;
        }

        quizData = JsonUtility.FromJson<QuizData>(jsonFile.text);

        if (quizData == null)
        {
            Debug.LogError("[QuizManager] Failed to read quiz JSON.");
            return;
        }

        if (quizData.questions == null || quizData.questions.Length == 0)
        {
            Debug.LogError("[QuizManager] No questions found in JSON.");
            return;
        }

        // Shuffle questions
        List<Question> shuffledQuestions =
            new List<Question>(quizData.questions);

        ShuffleList(shuffledQuestions);

        // Limit questions
        int questionCount = maxQuestions;

        if (questionCount <= 0)
            questionCount = shuffledQuestions.Count;

        questionCount = Mathf.Min(
            questionCount,
            shuffledQuestions.Count
        );

        List<Question> selectedQuestions =
            shuffledQuestions.GetRange(0, questionCount);

        quizData.questions = selectedQuestions.ToArray();

        // Shuffle answers
        foreach (Question question in quizData.questions)
        {
            if (question.answers != null && question.answers.Length > 1)
            {
                List<Answer> shuffledAnswers =
                    new List<Answer>(question.answers);

                ShuffleList(shuffledAnswers);

                question.answers = shuffledAnswers.ToArray();
            }
        }

        passingScore = Mathf.Clamp(
            passingScore,
            0,
            quizData.questions.Length
        );

        Debug.Log(
            "[QuizManager] Loaded "
            + quizData.questions.Length + " questions."
        );

        Debug.Log("[QuizManager] Passing score: " + passingScore);
    }

    //====================================================
    // SHUFFLE LIST
    //====================================================

    void ShuffleList<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            T temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    //====================================================
    // SHOW QUESTION
    //====================================================

    void ShowQuestion()
    {
        if (quizData == null)
            return;

        if (currentQuestion >= quizData.questions.Length)
            return;

        answerSelected = false;
        resultIsShowing = false;
        completionIsShowing = false;

        if (quizScene != null)
            quizScene.SetActive(true);

        if (resultScene != null)
            resultScene.SetActive(false);

        if (quizNurse != null)
            quizNurse.SetActive(true);

        if (correctNurse != null)
            correctNurse.SetActive(false);

        if (wrongNurse != null)
            wrongNurse.SetActive(false);

        Question current = quizData.questions[currentQuestion];

        for (int i = 0; i < answerButtons.Length; i++)
        {
            if (i < current.answers.Length)
            {
                answerButtons[i].gameObject.SetActive(true);

                answerButtons[i].onClick.RemoveAllListeners();

                int answerIndex = i;

                answerButtons[i].onClick.AddListener(
                    () => SelectAnswer(answerIndex)
                );

                answerButtons[i].interactable = true;
            }
            else
            {
                answerButtons[i].gameObject.SetActive(false);
            }
        }

        if (resultPanel != null)
            resultPanel.SetActive(false);

        // Update current language without restarting the question
        UpdateQuestionTexts();
    }

    //====================================================
    // SELECT ANSWER
    //====================================================

    public void SelectAnswer(int answerIndex)
    {
        Debug.Log("ANSWER BUTTON PRESSED: " + answerIndex);

        if (answerSelected)
            return;

        answerSelected = true;

        Question current = quizData.questions[currentQuestion];

        if (answerIndex < 0 || answerIndex >= current.answers.Length)
        {
            Debug.LogError("Invalid answer index: " + answerIndex);
            return;
        }

        Answer selectedAnswer = current.answers[answerIndex];

        foreach (Button button in answerButtons)
        {
            if (button != null)
                button.interactable = false;
        }

        if (selectedAnswer.isCorrect)
        {
            score++;

            // Play the correct-answer sound through the existing AudioManager.
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySFX(correctAnswerSFX);

            Debug.Log("CORRECT ANSWER!");

            ShowCorrectResult(current.explanation);
        }
        else
        {
            // Play the wrong-answer sound through the existing AudioManager.
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySFX(wrongAnswerSFX);

            Debug.Log("WRONG ANSWER!");

            ShowWrongResult(current.explanation);
        }
    }

    //====================================================
    // SHOW CORRECT RESULT
    //====================================================

    void ShowCorrectResult(string explanation)
    {
        resultIsShowing = true;
        lastAnswerWasCorrect = true;

        if (quizScene != null)
            quizScene.SetActive(false);

        if (resultScene != null)
            resultScene.SetActive(true);

        if (resultPanel != null)
            resultPanel.SetActive(true);

        if (resultIcon != null && correctIcon != null)
            resultIcon.sprite = correctIcon;

        if (wrongNurse != null)
            wrongNurse.SetActive(false);

        if (quizNurse != null)
            quizNurse.SetActive(false);

        if (correctNurse != null)
            correctNurse.SetActive(true);

        UpdateResultTexts();
    }

    //====================================================
    // SHOW WRONG RESULT
    //====================================================

    void ShowWrongResult(string explanation)
    {
        resultIsShowing = true;
        lastAnswerWasCorrect = false;

        if (quizScene != null)
            quizScene.SetActive(false);

        if (resultScene != null)
            resultScene.SetActive(true);

        if (resultPanel != null)
            resultPanel.SetActive(true);

        if (resultIcon != null && wrongIcon != null)
            resultIcon.sprite = wrongIcon;

        if (correctNurse != null)
            correctNurse.SetActive(false);

        if (quizNurse != null)
            quizNurse.SetActive(false);

        if (wrongNurse != null)
            wrongNurse.SetActive(true);

        UpdateResultTexts();
    }

    //====================================================
    // NEXT QUESTION
    //====================================================

    public void NextQuestion()
    {
        resultIsShowing = false;

        currentQuestion++;

        if (currentQuestion >= quizData.questions.Length)
        {
            Debug.Log(
                "Quiz Finished! Score: " + score
                + "/" + quizData.questions.Length
            );

            if (resultPanel != null)
                resultPanel.SetActive(false);

            ShowQuizCompletion();

            return;
        }

        ShowQuestion();
    }

    //====================================================
    // QUIZ COMPLETION
    //====================================================

    void ShowQuizCompletion()
    {
        completionIsShowing = true;
        resultIsShowing = false;

        if (quizCompletion != null)
            quizCompletion.SetActive(true);

        bool passed = score >= passingScore;

        if (passed)
        {
            if (passedNurse != null)
                passedNurse.SetActive(true);

            if (failedNurse != null)
                failedNurse.SetActive(false);
        }
        else
        {
            if (passedNurse != null)
                passedNurse.SetActive(false);

            if (failedNurse != null)
                failedNurse.SetActive(true);
        }

        UpdateCompletionTexts();
    }

    //====================================================
    // REPLAY QUIZ
    //====================================================

    public void ReplayQuiz()
    {
        currentQuestion = 0;
        score = 0;
        answerSelected = false;

        resultIsShowing = false;
        completionIsShowing = false;

        if (quizCompletion != null)
            quizCompletion.SetActive(false);

        if (resultPanel != null)
            resultPanel.SetActive(false);

        LoadQuiz();

        ShowQuestion();
    }

    //====================================================
    // GET SCORE
    //====================================================

    public int GetScore()
    {
        return score;
    }

    //====================================================
    // NEXT CHAPTER
    //====================================================

    public void NextChapter()
    {
        // Get current chapter and destination
        string currentChapter = QuizSceneData.chapterFileName;
        string nextScene = QuizSceneData.nextChapterScene;

        if (string.IsNullOrEmpty(currentChapter))
        {
            Debug.LogError("[Quiz] Current chapter is not set.");
            return;
        }

        if (string.IsNullOrEmpty(nextScene))
        {
            Debug.LogError("[Quiz] Next Chapter Scene is not assigned.");
            return;
        }

        if (SaveManager.Instance == null)
        {
            Debug.LogError("[Quiz] SaveManager instance not found.");
            return;
        }

        // Save quiz data
        SaveManager.Instance.SetQuizScore(currentChapter, score);

        // Clear completed chapter checkpoints
        SaveManager.Instance.ClearChapterScene(currentChapter);
        SaveManager.Instance.ClearReplayChapterScene(currentChapter);

        // Prepare ending ONLY after Chapter 5
        if (currentChapter == "Chapter5")
        {
            PlayerPrefs.SetInt("ImmuniPlay_EndingPending", 1);
            PlayerPrefs.Save();

            Debug.Log("[Quiz] Chapter 5 completed. Ending is pending.");
        }

        // Update active chapter when moving to another chapter
        if (currentChapter != "Chapter5")
        {
            string nextChapter = "";

            switch (currentChapter)
            {
                case "Chapter1":
                    nextChapter = "Chapter2";
                    break;

                case "Chapter2":
                    nextChapter = "Chapter3";
                    break;

                case "Chapter3":
                    nextChapter = "Chapter4";
                    break;

                case "Chapter4":
                    nextChapter = "Chapter5";
                    break;
            }

            if (!string.IsNullOrEmpty(nextChapter))
            {
                SaveManager.Instance.SetReplayMode(false);
                SaveManager.Instance.SetActiveChapter(nextChapter);
            }
        }

        // Save destination
        SaveManager.Instance.SaveCurrentScene(nextScene);

        Debug.Log("[Quiz] Loading next scene: " + nextScene);

        SceneManager.LoadScene(nextScene);
    }
}

//========================================================
// QUIZ DATA
//========================================================

[System.Serializable]
public class QuizData
{
    public int chapterID;

    public string title;
    public string titleTagalog;

    public string subtitle;
    public string subtitleTagalog;

    public string introCharacterPrefab;

    public Question[] questions;
}

//========================================================
// QUESTION
//========================================================

[System.Serializable]
public class Question
{
    public string question;
    public string questionTagalog;

    public Answer[] answers;

    public string explanation;
    public string explanationTagalog;
}

//========================================================
// ANSWER
//========================================================

[System.Serializable]
public class Answer
{
    public string text;
    public string textTagalog;

    public bool isCorrect;
}
