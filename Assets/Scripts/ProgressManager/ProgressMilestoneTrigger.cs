
using UnityEngine;

public class ProgressMilestoneTrigger : MonoBehaviour
{
    [Header("Milestone ID")]
    [SerializeField] private string milestoneID;

    private void OnEnable()
    {
        if (ChapterProgressManager.Instance == null)
        {
            Debug.LogWarning("ChapterProgressManager not found!");
            return;
        }

        ChapterProgressManager.Instance.CompleteMilestone(milestoneID);
    }
}
