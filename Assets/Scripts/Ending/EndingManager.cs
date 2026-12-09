
using UnityEngine;
using UnityEngine.Video;

public class EndingManager : MonoBehaviour
{
    [Header("ENDING VIDEOS")]
    [SerializeField] private GameObject ending1;
    [SerializeField] private GameObject ending2;

    // Remembers whether the ending has already been shown.
    private const string ENDING_SHOWN_KEY = "ImmuniPlay_EndingShown";

    // Indicates that Chapter 5 has just finished.
    private const string ENDING_PENDING_KEY = "ImmuniPlay_EndingPending";

    private void Start()
    {
        CheckEnding();
    }

    public void CheckEnding()
    {
        // Check if Chapter 5 just finished.
        if (PlayerPrefs.GetInt(ENDING_PENDING_KEY, 0) != 1)
        {
            Debug.Log("[EndingManager] No pending ending. Skipping.");
            return;
        }

        // Check if ending was already shown.
        if (PlayerPrefs.GetInt(ENDING_SHOWN_KEY, 0) == 1)
        {
            Debug.Log("[EndingManager] Ending already shown. Skipping.");

            PlayerPrefs.SetInt(ENDING_PENDING_KEY, 0);
            PlayerPrefs.Save();

            return;
        }

        if (SaveManager.Instance == null)
        {
            Debug.LogError("[EndingManager] SaveManager not found!");
            return;
        }

        SaveData data = SaveManager.Instance.CurrentSave;

        if (data == null)
        {
            Debug.LogError("[EndingManager] Save data is null!");
            return;
        }

        // Make sure immunization data exists.
        data.EnsureImmunizationRecord();

        // Hide both endings before checking.
        if (ending1 != null)
            ending1.SetActive(false);

        if (ending2 != null)
            ending2.SetActive(false);

        // Check chapter completion.
        bool allChaptersCompleted =
            data.chapter1Completed &&
            data.chapter2Completed &&
            data.chapter3Completed &&
            data.chapter4Completed &&
            data.chapter5Completed;

        if (!allChaptersCompleted)
        {
            Debug.LogWarning(
                "[EndingManager] Not all chapters are completed."
            );

            return;
        }

        // Check all vaccine doses.
        bool allVaccinesCompleted =
            data.IsBcgComplete() &&
            data.IsHepatitisBComplete() &&
            data.IsPentavalentComplete() &&
            data.IsOpvComplete() &&
            data.IsIpvComplete() &&
            data.IsPcvComplete() &&
            data.IsMmrComplete();

        // Select ending.
        GameObject selectedEnding;

        if (allVaccinesCompleted)
        {
            Debug.Log("[EndingManager] Playing Ending 1!");
            selectedEnding = ending1;
        }
        else
        {
            Debug.Log("[EndingManager] Playing Ending 2!");
            selectedEnding = ending2;
        }

        if (selectedEnding == null)
        {
            Debug.LogError(
                "[EndingManager] Selected ending is not assigned!"
            );
            return;
        }

        // Mark ending as shown.
        PlayerPrefs.SetInt(ENDING_SHOWN_KEY, 1);
        PlayerPrefs.SetInt(ENDING_PENDING_KEY, 0);
        PlayerPrefs.Save();

        // Play ending video.
        PlayEnding(selectedEnding);
    }

    private void PlayEnding(GameObject ending)
    {
        ending.SetActive(true);

        VideoPlayer videoPlayer =
            ending.GetComponentInChildren<VideoPlayer>(true);

        if (videoPlayer != null)
        {
            videoPlayer.Play();
        }
        else
        {
            Debug.LogWarning(
                "[EndingManager] No VideoPlayer found in " + ending.name
            );
        }
    }

    // Reset ending flags when replaying a chapter.
    public static void ResetEndingFlagsForReplay()
    {
        PlayerPrefs.SetInt(ENDING_SHOWN_KEY, 0);
        PlayerPrefs.SetInt(ENDING_PENDING_KEY, 0);
        PlayerPrefs.Save();

        Debug.Log(
            "[EndingManager] Ending flags reset for chapter replay."
        );
    }

    // Reset ending flags for a completely new game.
    public void ResetEndingShown()
    {
        PlayerPrefs.DeleteKey(ENDING_SHOWN_KEY);
        PlayerPrefs.DeleteKey(ENDING_PENDING_KEY);
        PlayerPrefs.Save();

        Debug.Log("[EndingManager] Ending flags reset.");
    }

    // Reset ending flags for testing in Inspector.
    [ContextMenu("Reset Ending Flags (Testing)")]
    private void ResetEndingFlagsForTesting()
    {
        ResetEndingShown();
    }
}
