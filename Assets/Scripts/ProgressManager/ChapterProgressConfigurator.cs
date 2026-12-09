using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Attach this to any scene that needs chapter progress tracking.
/// Set Chapter Name and Milestone IDs here per scene.
/// On Start it tells the persistent ChapterProgressManager to configure
/// itself for this chapter — works even when resuming mid-chapter on relaunch.
/// </summary>
public class ChapterProgressConfigurator : MonoBehaviour
{
    [Tooltip("Must match exactly: Chapter1, Chapter2, Chapter3, Chapter4, or Chapter5")]
    [SerializeField] private string chapterName;

    [Tooltip("All milestone IDs for this chapter in order.")]
    [SerializeField] private List<string> milestoneIDs = new List<string>();

    private void Start()
    {
        if (ChapterProgressManager.Instance == null)
        {
            // ChapterProgressManager not found — likely started from a mid-chapter
            // scene in the editor without going through TitleScene.
            // Create it on the fly so progress tracking still works.
            GameObject go = new GameObject("ChapterProgressManager");
            go.AddComponent<ChapterProgressManager>();
            Debug.LogWarning("[ChapterProgressConfigurator] ChapterProgressManager not found — created one on the fly.");
        }

        ChapterProgressManager.Instance.BeginChapter(chapterName, milestoneIDs);
        Debug.Log($"[ChapterProgressConfigurator] Configured: {chapterName} with {milestoneIDs.Count} milestones.");
    }
}
