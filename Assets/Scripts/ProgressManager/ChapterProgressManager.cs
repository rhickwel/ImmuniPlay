using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ChapterProgressManager : MonoBehaviour
{
    public static ChapterProgressManager Instance { get; private set; }

    [Header("Chapter Settings")]
    [Tooltip("Must match exactly: Chapter1, Chapter2, Chapter3, Chapter4, or Chapter5")]
    [SerializeField] private string chapterName;

    [Header("Chapter Milestone IDs")]
    [SerializeField] private List<string> milestoneIDs = new List<string>();

    private HashSet<string> validMilestones = new HashSet<string>();
    private List<string> completedMilestones = new List<string>();
    private HashSet<TMP_Text> registeredTexts = new HashSet<TMP_Text>();

    private string _currentChapterName = "";

    private int lastLanguage = -1;

    private int _savedTotal = 0;

    public int TotalMilestones => validMilestones.Count > 0 ? validMilestones.Count : _savedTotal;
    public int CompletedCount => completedMilestones.Count;

    public float ProgressPercentage
    {
        get
        {
            if (TotalMilestones <= 0) return 0f;
            return (float)CompletedCount / TotalMilestones * 100f;
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            // Tell the persistent instance to configure for the new chapter.
            Instance._pendingChapterName = chapterName;
            Instance._pendingMilestoneIDs = milestoneIDs;
            Instance._hasPendingChapter = true;
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private bool _hasPendingChapter = false;
    private string _pendingChapterName = "";
    private List<string> _pendingMilestoneIDs;

    private void Start()
    {
        lastLanguage = GetCurrentLanguageIndex();
        // Only self-configure if chapterName is set directly on this component.
        // Otherwise ChapterProgressConfigurator will call BeginChapter from the scene.
        if (_hasPendingChapter)
        {
            _hasPendingChapter = false;
            BeginChapter(_pendingChapterName, _pendingMilestoneIDs);
        }
        else if (!string.IsNullOrEmpty(chapterName))
        {
            BeginChapter(chapterName, milestoneIDs);
        }
        else
        {
            // No chapter set in Inspector and no configurator yet —
            // restore from JSON using the last saved chapter key.
            // This handles relaunch when resuming mid-chapter.
            RestoreFromJson();
        }
    }

    /// <summary>
    /// Restores progress using whatever chapter is already saved in JSON.
    /// Used on relaunch when no configurator has run yet.
    /// </summary>
    private void RestoreFromJson()
    {
        if (SaveManager.Instance == null) return;

        var keys = SaveManager.Instance.CurrentSave.progressChapterKeys;
        if (keys == null || keys.Count == 0) return;

        string savedChapter = keys[keys.Count - 1];
        if (string.IsNullOrEmpty(savedChapter)) return;

        _currentChapterName = savedChapter;

        // Load saved total so percentage works before configurator runs.
        _savedTotal = SaveManager.Instance.GetMilestoneTotal(savedChapter);

        // Restore completed milestones.
        completedMilestones.Clear();
        List<string> saved = SaveManager.Instance.GetCompletedMilestones(savedChapter);
        foreach (string id in saved)
        {
            if (!string.IsNullOrEmpty(id))
                completedMilestones.Add(id);
        }

        UpdateUI();
        Debug.Log($"[ChapterProgressManager] Restored from JSON: {savedChapter} — {CompletedCount}/{TotalMilestones} ({Mathf.RoundToInt(ProgressPercentage)}%)");
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    // -----------------------------------------------------------------------

    public void BeginChapter(string newChapterName, List<string> newMilestoneIDs)
    {
        _currentChapterName = newChapterName;

        // Disable all child milestone GameObjects so their OnEnable
        // doesn't fire stale completions from the previous run.
        foreach (Transform child in transform)
        {
            ProgressMilestoneTrigger trigger = child.GetComponent<ProgressMilestoneTrigger>();
            if (trigger != null)
                child.gameObject.SetActive(false);
        }

        // Rebuild valid milestones.
        validMilestones.Clear();
        if (newMilestoneIDs != null)
        {
            foreach (string id in newMilestoneIDs)
            {
                if (!string.IsNullOrWhiteSpace(id))
                    validMilestones.Add(id);
            }
        }

        // Save total milestone count to JSON for relaunch percentage calculation.
        if (SaveManager.Instance != null && !string.IsNullOrEmpty(newChapterName) && validMilestones.Count > 0)
            SaveManager.Instance.SaveMilestoneTotal(newChapterName, validMilestones.Count);

        // Always restore from JSON — after a reset, ClearChapterMilestones
        // will have wiped the saved milestones so this returns empty,
        // effectively resetting progress to 0%.
        completedMilestones.Clear();

        if (SaveManager.Instance != null && !string.IsNullOrEmpty(newChapterName))
        {
            List<string> saved = SaveManager.Instance.GetCompletedMilestones(newChapterName);
            foreach (string id in saved)
            {
                if (!string.IsNullOrEmpty(id))
                    completedMilestones.Add(id);
            }
        }

        UpdateUI();
        Debug.Log($"[ChapterProgressManager] {newChapterName} — {CompletedCount}/{TotalMilestones} ({Mathf.RoundToInt(ProgressPercentage)}%)");
    }

    // -----------------------------------------------------------------------

    public void RegisterDisplay(TMP_Text text)
    {
        if (text == null) return;
        registeredTexts.Add(text);
        UpdateUI();
    }

    public void UnregisterDisplay(TMP_Text text)
    {
        if (text == null) return;
        registeredTexts.Remove(text);
    }

    public void CompleteMilestone(string milestoneID)
    {
        if (string.IsNullOrWhiteSpace(milestoneID)) return;

        if (completedMilestones.Contains(milestoneID)) return;

        completedMilestones.Add(milestoneID);

        // Persist to JSON.
        if (SaveManager.Instance != null && !string.IsNullOrEmpty(_currentChapterName))
            SaveManager.Instance.SaveMilestone(_currentChapterName, milestoneID);

        UpdateUI();
        Debug.Log($"[ChapterProgressManager] {milestoneID} done — {Mathf.RoundToInt(ProgressPercentage)}% ({CompletedCount}/{TotalMilestones})");
    }

    // -----------------------------------------------------------------------

    private void Update()
    {
        int currentLanguage = GetCurrentLanguageIndex();

        if (currentLanguage != lastLanguage)
        {
            lastLanguage = currentLanguage;
            UpdateUI();
        }
    }

    private int GetCurrentLanguageIndex()
    {
        return LanguageManager.Instance != null &&
               LanguageManager.Instance.CurrentLanguage == LanguageManager.Language.Filipino
               ? 1 : 0;
    }

    private void UpdateUI()
    {
        string progressLabel = GetCurrentLanguageIndex() == 1
            ? "Progreso ng Kabanata: "
            : "Chapter Progress: ";

        string displayText = progressLabel + Mathf.RoundToInt(ProgressPercentage) + "%";

        registeredTexts.RemoveWhere(text => text == null);

        foreach (TMP_Text text in registeredTexts)
            text.text = displayText;
    }
}
