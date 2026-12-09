
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChapterResumeButton : MonoBehaviour
{
    [Header("Chapter Settings")]
    [Tooltip("Must match exactly: Chapter1, Chapter2, Chapter3, Chapter4, or Chapter5")]
    public string chapterName = "Chapter1";

    [Tooltip("The very first scene of this chapter.")]
    public string defaultStartScene = "Scene1";

    [Tooltip("Every scene name that belongs to this chapter.")]
    public string[] chapterScenes;

    [Header("Replay Confirmation")]
    [SerializeField] private PlayAgainConfirmationPanel confirmationPanel;

    [Header("Transition")]
    [SerializeField] public SceneFade sceneFade;

    // Connect this to the chapter button's OnClick().
    public void OnChapterButtonClicked()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError("[ChapterResumeButton] SaveManager not found!");
            return;
        }

        bool isCompleted =
            SaveManager.Instance.IsChapterCompleted(chapterName);

        // Completed chapters require confirmation before resetting.
        if (isCompleted)
        {
            if (confirmationPanel == null)
            {
                Debug.LogError(
                    "[ChapterResumeButton] Confirmation panel is not assigned!"
                );
                return;
            }

            confirmationPanel.Show(this);
            return;
        }

        // Unfinished chapters resume normally.
        StartChapter();
    }

    // Called by PlayAgainConfirmationPanel after confirming replay.
    public void StartChapterAfterReset()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError("[ChapterResumeButton] SaveManager not found!");
            return;
        }

        // The chapter was reset, so start from its first scene.
        SaveManager.Instance.SetReplayMode(false);
        SaveManager.Instance.SetActiveChapter(chapterName);

        LoadScene(defaultStartScene);
    }

    // Normal chapter start/resume behavior.
    private void StartChapter()
    {
        string targetScene = defaultStartScene;

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SetReplayMode(false);

            string chapterLastScene =
                SaveManager.Instance.GetChapterScene(chapterName);

            if (!string.IsNullOrEmpty(chapterLastScene))
            {
                targetScene = chapterLastScene;

                Debug.Log(
                    "[ChapterResumeButton] Resuming " +
                    chapterName + " from: " + targetScene
                );
            }
            else
            {
                Debug.Log(
                    "[ChapterResumeButton] Starting " +
                    chapterName + " from: " + targetScene
                );
            }

            SaveManager.Instance.SetActiveChapter(chapterName);
        }

        LoadScene(targetScene);
    }

    private bool IsInThisChapter(string sceneName)
    {
        if (chapterScenes == null)
            return false;

        foreach (string scene in chapterScenes)
        {
            if (scene == sceneName)
                return true;
        }

        return false;
    }

    private void LoadScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError(
                "[ChapterResumeButton] Target scene is empty!"
            );
            return;
        }

        if (sceneFade != null)
            sceneFade.FadeToScene(sceneName);
        else
            SceneManager.LoadScene(sceneName);
    }
}
