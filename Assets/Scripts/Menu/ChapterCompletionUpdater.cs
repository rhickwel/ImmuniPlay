
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChapterCompletionUpdater : MonoBehaviour
{
    public enum CompletionTrigger
    {
        ButtonClick,
        OnEnable
    }

    [Header("Chapter Settings")]
    [SerializeField] private string chapterName = "Chapter1";

    [Header("Completion Trigger")]
    [SerializeField] private CompletionTrigger triggerMode =
        CompletionTrigger.ButtonClick;

    [Header("After Chapter Completion")]
    [Tooltip("Enable this to automatically open the Chapter Quiz after updating progress.")]
    [SerializeField] private bool goToChapterQuiz = false;

    [Header("Chapter Quiz Settings")]
    [SerializeField] private string quizChapterFileName = "Chapter1Quiz";
    [SerializeField] private string quizSceneName = "ChapterQuiz";
    [SerializeField] private string nextChapterScene;

    private bool alreadyCompleted = false;

    private void OnEnable()
    {
        if (triggerMode == CompletionTrigger.OnEnable)
        {
            CompleteChapter();
        }
    }

    public void CompleteChapter()
    {
        if (alreadyCompleted)
            return;

        if (SaveManager.Instance == null)
        {
            Debug.LogError("[ChapterCompletionUpdater] SaveManager not found!");
            return;
        }

        // Update chapter completion.
        SaveManager.Instance.SetChapterCompleted(chapterName);

        // Mark this chapter's quiz attempt as true.
        SaveManager.Instance.SetQuizAttempted(chapterName);

        // Clear saved scene checkpoints for this completed chapter.
        SaveManager.Instance.ClearChapterScene(chapterName);
        SaveManager.Instance.ClearReplayChapterScene(chapterName);

        alreadyCompleted = true;

        Debug.Log("[ChapterCompletionUpdater] " + chapterName +
                  " completed! Quiz attempt updated to true.");

        // Only open the quiz if the toggle is enabled.
        if (goToChapterQuiz)
        {
            OpenChapterQuiz();
        }
    }

    private void OpenChapterQuiz()
    {
        if (string.IsNullOrWhiteSpace(quizSceneName))
        {
            Debug.LogWarning("[ChapterCompletionUpdater] Quiz Scene Name is empty!", this);
            return;
        }

        // Pass quiz information to the existing quiz system.
        QuizSceneData.chapterFileName = quizChapterFileName;
        QuizSceneData.nextChapterScene = nextChapterScene;

        SceneManager.LoadScene(quizSceneName);
    }
}
