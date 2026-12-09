
using TMPro;
using UnityEngine;

public class ChapterProgressDisplay : MonoBehaviour
{
    private TMP_Text progressText;

    private void Awake()
    {
        progressText = GetComponent<TMP_Text>();
    }

    private void Start()
    {
        if (ChapterProgressManager.Instance != null)
        {
            ChapterProgressManager.Instance.RegisterDisplay(progressText);
        }
        else
        {
            Debug.LogWarning("ChapterProgressManager not found for progress display!");
        }
    }

    private void OnDisable()
    {
        if (ChapterProgressManager.Instance != null && progressText != null)
        {
            ChapterProgressManager.Instance.UnregisterDisplay(progressText);
        }
    }
}
