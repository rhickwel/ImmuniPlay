
using UnityEngine;

public class BabyMeterController : MonoBehaviour
{
    [Header("Baby Slots")]
    public GameObject baby1;
    public GameObject baby2;
    public GameObject baby3;

    [Header("Status")]
    public GameObject statusLocked;
    public GameObject statusUnlocked;

    private void Start()
    {
        UpdateBabyMeter();
    }

    public void UpdateBabyMeter()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError("SaveManager not found!");
            return;
        }

        bool chapter2Completed =
            SaveManager.Instance.IsChapterCompleted("Chapter2");

        bool chapter4Completed =
            SaveManager.Instance.IsChapterCompleted("Chapter4");

        bool chapter5Completed =
            SaveManager.Instance.IsChapterCompleted("Chapter5");

        // Hide all babies first
        baby1.SetActive(false);
        baby2.SetActive(false);
        baby3.SetActive(false);

        // Show only the latest unlocked baby
        if (chapter5Completed)
        {
            baby3.SetActive(true);
        }
        else if (chapter4Completed)
        {
            baby2.SetActive(true);
        }
        else if (chapter2Completed)
        {
            baby1.SetActive(true);
        }

        // Update lock status
        bool anyBabyUnlocked =
            chapter2Completed ||
            chapter4Completed ||
            chapter5Completed;

        statusUnlocked.SetActive(anyBabyUnlocked);
        statusLocked.SetActive(!anyBabyUnlocked);
    }
}
