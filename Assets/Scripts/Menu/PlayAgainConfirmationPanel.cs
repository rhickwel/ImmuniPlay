
using System.Text;
using TMPro;
using UnityEngine;

public class PlayAgainConfirmationPanel : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject confirmationPanel;

    [Header("Text References")]
    [SerializeField] private TMP_Text headerText;
    [SerializeField] private TMP_Text descriptionText;

    [Header("Selected Chapter")]
    private ChapterResumeButton selectedChapter;
    private int lastLanguage = -1;

    // private void Start()
    // {
    //     if (confirmationPanel != null)
    //         confirmationPanel.SetActive(false);
    // }

    private void Update()
    {
        int currentLanguage = GetCurrentLanguageIndex();

        if (lastLanguage != -1 && currentLanguage != lastLanguage)
        {
            lastLanguage = currentLanguage;

            // Refresh the text immediately if the panel is currently visible.
            if (confirmationPanel != null && confirmationPanel.activeInHierarchy &&
                selectedChapter != null)
            {
                RefreshLocalizedText();
            }
        }
        else if (lastLanguage == -1)
        {
            lastLanguage = currentLanguage;
        }
    }

    public void Show(ChapterResumeButton chapterButton)
    {
        selectedChapter = chapterButton;
        lastLanguage = GetCurrentLanguageIndex();

        int chapterNumber = GetChapterNumber(
            selectedChapter.chapterName
        );

        if (chapterNumber < 1 || chapterNumber > 5)
        {
            Debug.LogError("Invalid chapter selected.");
            return;
        }

        RefreshLocalizedText();
        confirmationPanel.SetActive(true);
    }


    private void RefreshLocalizedText()
    {
        if (selectedChapter == null || SaveManager.Instance == null)
            return;

        int chapterNumber = GetChapterNumber(selectedChapter.chapterName);
        if (chapterNumber < 1 || chapterNumber > 5)
            return;

        bool isFilipino = IsFilipinoSelected();

        if (headerText != null)
            headerText.text = isFilipino ? "ULITIN ANG KABANATA?" : "REPLAY CHAPTER?";

        if (descriptionText != null)
        {
            StringBuilder message = new StringBuilder();

            if (isFilipino)
                message.Append("Kapag inulit mo ang kabanatang ito, mare-reset ang progress mo rito at sa lahat ng susunod na kabanata.\\n\\n");
            else
                message.Append("Starting this chapter again will reset your progress in this chapter and all chapters after it.\\n\\n");

            message.Append(isFilipino ? "Mga kabanatang mare-reset: " : "The following chapters will be reset: ");

            // Determine the highest chapter the player has actually reached.
            // A chapter counts as played if it is completed, has a saved scene,
            // has a replay checkpoint, or has recorded milestone data.
            int highestPlayedChapter = chapterNumber;

            for (int i = chapterNumber; i <= 5; i++)
            {
                string name = "Chapter" + i;
                bool completed = SaveManager.Instance.IsChapterCompleted(name);
                bool hasScene = !string.IsNullOrEmpty(SaveManager.Instance.GetChapterScene(name));
                bool hasReplayScene = !string.IsNullOrEmpty(SaveManager.Instance.GetReplayChapterScene(name));
                bool hasMilestones = SaveManager.Instance.GetCompletedMilestones(name).Count > 0;

                if (completed || hasScene || hasReplayScene || hasMilestones)
                    highestPlayedChapter = i;
            }

            // Show only chapters from the selected chapter through the latest
            // chapter that has actual saved/completed progress.
            for (int i = chapterNumber; i <= highestPlayedChapter; i++)
            {
                if (i > chapterNumber)
                    message.Append(", ");

                message.Append(isFilipino ? "Kabanata " : "Chapter ");
                message.Append(i);
            }

            descriptionText.text = message.ToString();
        }
    }

    private bool IsFilipinoSelected()
    {
        return LanguageManager.Instance != null &&
               LanguageManager.Instance.CurrentLanguage == LanguageManager.Language.Filipino;
    }

    private int GetCurrentLanguageIndex()
    {
        return IsFilipinoSelected() ? 1 : 0;
    }

    public void ConfirmReplay()
    {
        if (selectedChapter == null)
        {
            Debug.LogWarning(
                "[PlayAgainConfirmationPanel] No chapter selected for replay."
            );
            return;
        }

        if (SaveManager.Instance == null)
        {
            Debug.LogError(
                "[PlayAgainConfirmationPanel] SaveManager not found!"
            );
            return;
        }

        int chapterNumber = GetChapterNumber(
            selectedChapter.chapterName
        );

        if (chapterNumber < 1 || chapterNumber > 5)
        {
            Debug.LogError(
                "[PlayAgainConfirmationPanel] Invalid chapter number."
            );
            return;
        }

        // Reset ending flags so the ending can play again
        // after the player completes the game.
        EndingManager.ResetEndingFlagsForReplay();

        // Reset selected chapter and all subsequent chapters.
        SaveManager.Instance.ResetChapterProgressFrom(chapterNumber);

        // Hide confirmation panel.
        if (confirmationPanel != null)
            confirmationPanel.SetActive(false);

        // Start the selected chapter from its first scene.
        selectedChapter.StartChapterAfterReset();

        // Clear selected chapter reference.
        selectedChapter = null;
    }


    public void CancelReplay()
    {
        confirmationPanel.SetActive(false);
        selectedChapter = null;
    }

    private int GetChapterNumber(string chapterName)
    {
        if (string.IsNullOrEmpty(chapterName))
            return -1;

        if (chapterName.StartsWith("Chapter") &&
            int.TryParse(
                chapterName.Replace("Chapter", ""),
                out int number))
        {
            return number;
        }

        return -1;
    }
}
