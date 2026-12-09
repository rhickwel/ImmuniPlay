using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Singleton that owns all JSON save/load operations.
/// Lives across scene loads (DontDestroyOnLoad).
///
/// HOW TO USE
/// ----------
/// Chapter completed  : SaveManager.Instance.SetChapterCompleted("Chapter1");
/// Scene changed      : SaveManager.Instance.SaveCurrentScene();   (or pass name)
/// Quiz score         : SaveManager.Instance.SetQuizScore("Chapter1", 10);
/// Baby name          : SaveManager.Instance.SetBabyName("Sophia");
/// Load saved scene   : SaveManager.Instance.LoadSavedScene();
/// Video watched      : SaveManager.Instance.MarkVideoViewed("chapter1_intro");
/// </summary>
public class SaveManager : MonoBehaviour
{
    // -----------------------------------------------------------------------
    //  Singleton
    // -----------------------------------------------------------------------
    public static SaveManager Instance { get; private set; }

    // -----------------------------------------------------------------------
    //  State
    // -----------------------------------------------------------------------
    public SaveData CurrentSave { get; private set; } = new SaveData();

    private string _savePath;

    // -----------------------------------------------------------------------
    //  Unity lifecycle
    // -----------------------------------------------------------------------
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            // MUST be a root object for DontDestroyOnLoad to work.
            // This detaches from any parent so it always works.
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);

            _savePath = Path.Combine(Application.persistentDataPath, "save.json");
            Debug.Log("[SaveManager] Save path: " + _savePath);

            // Subscribe ONCE here — persists for the whole game session
            SceneManager.sceneLoaded += OnSceneLoaded;

            // Auto-load on game start
            LoadGame();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        // Only unsubscribe if this is the real singleton instance
        if (Instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // -----------------------------------------------------------------------
    //  Active chapter tracking
    // -----------------------------------------------------------------------

    // Set by ChapterResumeButton when a chapter is entered
    private string _activeChapter = "";

    // True while the player is replaying a completed chapter.
    // Per-chapter scene progress is frozen during replay so that
    // visiting Chapter 1 cannot overwrite Chapter 2's saved scene.
    private bool _isReplayMode = false;

    /// <summary>
    /// Called by ChapterResumeButton to tell SaveManager which chapter
    /// the player is about to enter. Used to save per-chapter progress.
    /// Also immediately syncs currentScene to that chapter's last saved
    /// scene (or empty if the chapter was never started), so the value
    /// is always chapter-scoped from the moment a chapter is selected.
    /// </summary>
    public void SetActiveChapter(string chapterName)
    {
        _activeChapter = chapterName;

        // Sync currentScene to the selected chapter's progress slot.
        // This ensures currentScene == "" for chapters with no saved scene,
        // and currentScene == lastSceneChapterX for chapters that were started.
        // Replay mode is excluded — during replay, currentScene is not updated.
        if (!_isReplayMode)
        {
            CurrentSave.currentScene = GetChapterScene(chapterName);
            SaveGame();
        }

        Debug.Log("[SaveManager] Active chapter set to: " + chapterName
            + " | currentScene: " + CurrentSave.currentScene);
    }

    /// <summary>
    /// Enable replay mode when re-entering a completed chapter.
    /// Per-chapter scene data is not written during replay.
    /// </summary>
    public void SetReplayMode(bool isReplaying)
    {
        _isReplayMode = isReplaying;
        Debug.Log("[SaveManager] Replay mode: " + isReplaying);
    }

    /// <summary>
    /// Save the last scene reached inside a specific chapter.
    /// </summary>
    public void SaveChapterScene(string chapterName, string sceneName)
    {
        switch (chapterName)
        {
            case "Chapter1": CurrentSave.lastSceneChapter1 = sceneName; break;
            case "Chapter2": CurrentSave.lastSceneChapter2 = sceneName; break;
            case "Chapter3": CurrentSave.lastSceneChapter3 = sceneName; break;
            case "Chapter4": CurrentSave.lastSceneChapter4 = sceneName; break;
            case "Chapter5": CurrentSave.lastSceneChapter5 = sceneName; break;
        }
    }

    /// <summary>
    /// Get the last scene reached inside a specific chapter.
    /// Returns empty string if the player has never entered that chapter.
    /// </summary>
    public string GetChapterScene(string chapterName)
    {
        return chapterName switch
        {
            "Chapter1" => CurrentSave.lastSceneChapter1,
            "Chapter2" => CurrentSave.lastSceneChapter2,
            "Chapter3" => CurrentSave.lastSceneChapter3,
            "Chapter4" => CurrentSave.lastSceneChapter4,
            "Chapter5" => CurrentSave.lastSceneChapter5,
            _ => ""
        };
    }

    /// <summary>
    /// Clears the saved scene for a chapter.
    /// Used when a chapter has been completely finished,
    /// so replaying the chapter starts from the beginning.
    /// </summary>
    public void ClearChapterScene(string chapterName)
    {
        switch (chapterName)
        {
            case "Chapter1": CurrentSave.lastSceneChapter1 = ""; break;
            case "Chapter2": CurrentSave.lastSceneChapter2 = ""; break;
            case "Chapter3": CurrentSave.lastSceneChapter3 = ""; break;
            case "Chapter4": CurrentSave.lastSceneChapter4 = ""; break;
            case "Chapter5": CurrentSave.lastSceneChapter5 = ""; break;
            default:
                Debug.LogWarning("[SaveManager] Cannot clear scene. Unknown chapter: " + chapterName);
                return;
        }

        SaveGame();
        Debug.Log("[SaveManager] Cleared saved scene for " + chapterName);
    }

    /// <summary>
    /// Clears the saved replay-scene checkpoint for a chapter.
    /// </summary>
    public void ClearReplayChapterScene(string chapterName)
    {
        switch (chapterName)
        {
            case "Chapter1": CurrentSave.lastSceneReplayChapter1 = ""; break;
            case "Chapter2": CurrentSave.lastSceneReplayChapter2 = ""; break;
            case "Chapter3": CurrentSave.lastSceneReplayChapter3 = ""; break;
            case "Chapter4": CurrentSave.lastSceneReplayChapter4 = ""; break;
            case "Chapter5": CurrentSave.lastSceneReplayChapter5 = ""; break;
            default:
                Debug.LogWarning("[SaveManager] Cannot clear replay scene. Unknown chapter: " + chapterName);
                return;
        }

        SaveGame();
        Debug.Log("[SaveManager] Cleared replay scene for " + chapterName);
    }

    /// <summary>
    /// Save the last scene reached while replaying a completed chapter.
    /// </summary>
    public void SaveReplayChapterScene(string chapterName, string sceneName)
    {
        switch (chapterName)
        {
            case "Chapter1": CurrentSave.lastSceneReplayChapter1 = sceneName; break;
            case "Chapter2": CurrentSave.lastSceneReplayChapter2 = sceneName; break;
            case "Chapter3": CurrentSave.lastSceneReplayChapter3 = sceneName; break;
            case "Chapter4": CurrentSave.lastSceneReplayChapter4 = sceneName; break;
            case "Chapter5": CurrentSave.lastSceneReplayChapter5 = sceneName; break;
        }
    }

    /// <summary>
    /// Get the last scene reached while replaying a completed chapter.
    /// </summary>
    public string GetReplayChapterScene(string chapterName)
    {
        return chapterName switch
        {
            "Chapter1" => CurrentSave.lastSceneReplayChapter1,
            "Chapter2" => CurrentSave.lastSceneReplayChapter2,
            "Chapter3" => CurrentSave.lastSceneReplayChapter3,
            "Chapter4" => CurrentSave.lastSceneReplayChapter4,
            "Chapter5" => CurrentSave.lastSceneReplayChapter5,
            _ => ""
        };
    }

    // -----------------------------------------------------------------------
    //  Scene lifecycle hooks
    // -----------------------------------------------------------------------

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (IsNonSaveScene(scene.name))
        {
            Debug.Log("[SaveManager] " + scene.name + " loaded — scene progress NOT saved.");
            return;
        }

        if (IsHubScene(scene.name))
        {
            _activeChapter = "";
            _isReplayMode = false;
            return;
        }

        if (string.IsNullOrEmpty(_activeChapter))
            _activeChapter = DetectChapterFromScene(scene.name);

        // If the loading scene belongs to a different chapter, update _activeChapter.
        string loadingSceneChapter = DetectChapterFromScene(scene.name);
        if (!string.IsNullOrEmpty(loadingSceneChapter) && loadingSceneChapter != _activeChapter)
            _activeChapter = loadingSceneChapter;

        if (!string.IsNullOrEmpty(_activeChapter))
        {
            if (_isReplayMode)
            {
                SaveReplayChapterScene(_activeChapter, scene.name);
            }
            else
            {
                SaveChapterScene(_activeChapter, scene.name);
                CurrentSave.currentScene = GetChapterScene(_activeChapter);
            }
        }

        SaveGame();

        Debug.Log("[SaveManager] Scene saved: " + scene.name
            + " | Chapter: " + (_activeChapter == "" ? "none" : _activeChapter)
            + " | Replay: " + _isReplayMode
            + " | currentScene: " + CurrentSave.currentScene);
    }

    private void OnApplicationQuit()
    {
        string active = SceneManager.GetActiveScene().name;

        if (active == "ChapterQuiz")
        {
            Debug.Log("[SaveManager] Game quitting from ChapterQuiz — keeping previous scene.");
            return;
        }

        if (!IsHubScene(active) && !IsNonSaveScene(active))
        {
            if (!string.IsNullOrEmpty(_activeChapter) && !_isReplayMode)
            {
                SaveChapterScene(_activeChapter, active);
                CurrentSave.currentScene = GetChapterScene(_activeChapter);
            }

            SaveGame();
        }
    }

    private void OnApplicationPause(bool isPaused)
    {
        if (!isPaused) return;

        string active = SceneManager.GetActiveScene().name;

        if (active == "ChapterQuiz")
        {
            Debug.Log("[SaveManager] App paused in ChapterQuiz — keeping previous scene.");
            return;
        }

        if (!IsHubScene(active) && !IsNonSaveScene(active))
        {
            if (!string.IsNullOrEmpty(_activeChapter) && !_isReplayMode)
            {
                SaveChapterScene(_activeChapter, active);
                CurrentSave.currentScene = GetChapterScene(_activeChapter);
            }

            SaveGame();
        }
    }

    private string DetectChapterFromScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return "";

        if (sceneName.StartsWith("Ch1_")) return "Chapter1";
        if (sceneName.StartsWith("Ch2_")) return "Chapter2";
        if (sceneName.StartsWith("Ch3_")) return "Chapter3";
        if (sceneName.StartsWith("Ch4_")) return "Chapter4";
        if (sceneName.StartsWith("Ch5_")) return "Chapter5";

        return "";
    }

    private bool IsHubScene(string sceneName)
    {
        return string.IsNullOrEmpty(sceneName)
            || sceneName == "TitleScene"
            || sceneName == "ChaptersScene"
            || sceneName == "Chapters";
    }

    private bool IsNonSaveScene(string sceneName)
    {
        return string.IsNullOrEmpty(sceneName)
            || sceneName == "TitleScene"
            || sceneName == "ChaptersScene"
            || sceneName == "Chapters"
            || sceneName == "ChapterQuiz"
            || sceneName == "RetakeQuiz"
            || sceneName == "RetakeQuiz1"
            || sceneName == "Chapter1"
            || sceneName == "What_is_epi"
            || sceneName == "Scene15"
            || sceneName == "New Scene";
    }

    // -----------------------------------------------------------------------
    //  Chapter progress
    // -----------------------------------------------------------------------

    public void SetChapterCompleted(string chapterName)
    {
        switch (chapterName)
        {
            case "Chapter1": CurrentSave.chapter1Completed = true; break;
            case "Chapter2": CurrentSave.chapter2Completed = true; break;
            case "Chapter3": CurrentSave.chapter3Completed = true; break;
            case "Chapter4": CurrentSave.chapter4Completed = true; break;
            case "Chapter5": CurrentSave.chapter5Completed = true; break;
            default:
                Debug.LogWarning("[SaveManager] Unknown chapter: " + chapterName);
                return;
        }
        SaveGame();
    }

    public bool IsChapterCompleted(string chapterName)
    {
        return chapterName switch
        {
            "Chapter1" => CurrentSave.chapter1Completed,
            "Chapter2" => CurrentSave.chapter2Completed,
            "Chapter3" => CurrentSave.chapter3Completed,
            "Chapter4" => CurrentSave.chapter4Completed,
            "Chapter5" => CurrentSave.chapter5Completed,
            _ => false
        };
    }

    // -----------------------------------------------------------------------
    //  Scene tracking
    // -----------------------------------------------------------------------

    public void SaveCurrentScene()
    {
        CurrentSave.currentScene = SceneManager.GetActiveScene().name;
        SaveGame();
    }

    public void SaveCurrentScene(string sceneName)
    {
        CurrentSave.currentScene = sceneName;
        SaveGame();
    }

    public void LoadSavedScene()
    {
        if (!string.IsNullOrEmpty(CurrentSave.currentScene))
        {
            Debug.Log("[SaveManager] Loading saved scene: " + CurrentSave.currentScene);
            SceneManager.LoadScene(CurrentSave.currentScene);
        }
        else
        {
            Debug.Log("[SaveManager] No saved scene found.");
        }
    }

    // -----------------------------------------------------------------------
    //  Quiz scores
    // -----------------------------------------------------------------------

    public void SetQuizScore(string chapterName, int score)
    {
        switch (chapterName)
        {
            case "Chapter1": CurrentSave.quizScoreChapter1 = score; break;
            case "Chapter2": CurrentSave.quizScoreChapter2 = score; break;
            case "Chapter3": CurrentSave.quizScoreChapter3 = score; break;
            case "Chapter4": CurrentSave.quizScoreChapter4 = score; break;
            case "Chapter5": CurrentSave.quizScoreChapter5 = score; break;
            default:
                Debug.LogWarning("[SaveManager] Unknown chapter for quiz score: " + chapterName);
                return;
        }
        SaveGame();
    }

    public int GetQuizScore(string chapterName)
    {
        return chapterName switch
        {
            "Chapter1" => CurrentSave.quizScoreChapter1,
            "Chapter2" => CurrentSave.quizScoreChapter2,
            "Chapter3" => CurrentSave.quizScoreChapter3,
            "Chapter4" => CurrentSave.quizScoreChapter4,
            "Chapter5" => CurrentSave.quizScoreChapter5,
            _ => 0
        };
    }

    // -----------------------------------------------------------------------
    //  Quiz attempted
    // -----------------------------------------------------------------------

    public void SetQuizAttempted(string chapterName)
    {
        switch (chapterName)
        {
            case "Chapter1": CurrentSave.quizAttemptedChapter1 = true; break;
            case "Chapter2": CurrentSave.quizAttemptedChapter2 = true; break;
            case "Chapter3": CurrentSave.quizAttemptedChapter3 = true; break;
            case "Chapter4": CurrentSave.quizAttemptedChapter4 = true; break;
            case "Chapter5": CurrentSave.quizAttemptedChapter5 = true; break;
            default:
                Debug.LogWarning("[SaveManager] Unknown chapter for quiz attempted: " + chapterName);
                return;
        }
        SaveGame();
        Debug.Log("[SaveManager] Quiz attempted: " + chapterName);
    }

    public bool IsQuizAttempted(string chapterName)
    {
        return chapterName switch
        {
            "Chapter1" => CurrentSave.quizAttemptedChapter1,
            "Chapter2" => CurrentSave.quizAttemptedChapter2,
            "Chapter3" => CurrentSave.quizAttemptedChapter3,
            "Chapter4" => CurrentSave.quizAttemptedChapter4,
            "Chapter5" => CurrentSave.quizAttemptedChapter5,
            _ => false
        };
    }

    // -----------------------------------------------------------------------
    //  Baby name
    // -----------------------------------------------------------------------

    public void SetBabyName(string name)
    {
        CurrentSave.babyName = name;
        SaveGame();
    }

    public void SetTermsAccepted()
    {
        CurrentSave.termsAccepted = true;
        SaveGame();
    }

    // -----------------------------------------------------------------------
    //  Vaccine choice
    // -----------------------------------------------------------------------

    public void SetGiveVaccine(bool giveVaccine)
    {
        CurrentSave.IsGiveVaccine = giveVaccine ? "true" : "false";

        if (!giveVaccine)
        {
            CurrentSave.chapter2Completed = true;
            Debug.Log("[SaveManager] Delay Vaccines chosen — chapter2Completed set to true.");
        }

        SaveGame();
        Debug.Log("[SaveManager] IsGiveVaccine = " + giveVaccine);
    }

    public string GetGiveVaccine()
    {
        return CurrentSave.IsGiveVaccine;
    }

    public string GetBabyName() => CurrentSave.babyName;

    // -----------------------------------------------------------------------
    //  Gallery videos
    // -----------------------------------------------------------------------

    public void MarkVideoViewed(string videoId)
    {
        if (string.IsNullOrEmpty(videoId))
        {
            Debug.LogWarning("[SaveManager] MarkVideoViewed called with empty videoId.");
            return;
        }

        if (!CurrentSave.viewedVideos.Contains(videoId))
        {
            CurrentSave.viewedVideos.Add(videoId);
            SaveGame();
            Debug.Log("[SaveManager] Video marked as viewed: " + videoId);
        }
    }

    public bool IsVideoViewed(string videoId)
    {
        return CurrentSave.viewedVideos.Contains(videoId);
    }

    // -----------------------------------------------------------------------
    //  Chapter progress milestones
    // -----------------------------------------------------------------------

    /// <summary>
    /// Saves a completed milestone ID for a chapter and writes to disk.
    /// Safe to call multiple times — won't add duplicates.
    /// </summary>
    public void SaveMilestone(string chapterName, string milestoneID)
    {
        if (string.IsNullOrEmpty(chapterName) || string.IsNullOrEmpty(milestoneID)) return;

        int i = CurrentSave.progressChapterKeys.IndexOf(chapterName);
        if (i >= 0)
        {
            // Split existing, filter empty entries, add new one if not duplicate
            var ids = new List<string>();
            foreach (string s in CurrentSave.progressMilestoneValues[i].Split(','))
            {
                if (!string.IsNullOrEmpty(s)) ids.Add(s);
            }
            if (!ids.Contains(milestoneID))
                ids.Add(milestoneID);

            CurrentSave.progressMilestoneValues[i] = string.Join(",", ids);
        }
        else
        {
            CurrentSave.progressChapterKeys.Add(chapterName);
            CurrentSave.progressMilestoneValues.Add(milestoneID);

            // Pad totals list to stay in sync.
            while (CurrentSave.progressMilestoneTotals.Count < CurrentSave.progressChapterKeys.Count)
                CurrentSave.progressMilestoneTotals.Add(0);
        }

        SaveGame();
        Debug.Log("[SaveManager] Milestone saved: " + chapterName + " -> " + milestoneID);
    }

    /// <summary>
    /// Saves the total milestone count for a chapter so percentage can be
    /// calculated on relaunch without needing the configurator to run first.
    /// </summary>
    public void SaveMilestoneTotal(string chapterName, int total)
    {
        if (string.IsNullOrEmpty(chapterName)) return;

        int i = CurrentSave.progressChapterKeys.IndexOf(chapterName);
        if (i >= 0)
        {
            while (CurrentSave.progressMilestoneTotals.Count <= i)
                CurrentSave.progressMilestoneTotals.Add(0);

            CurrentSave.progressMilestoneTotals[i] = total;
        }
        else
        {
            CurrentSave.progressChapterKeys.Add(chapterName);
            CurrentSave.progressMilestoneValues.Add("");
            CurrentSave.progressMilestoneTotals.Add(total);
        }

        SaveGame();
    }

    /// <summary>
    /// Returns the saved total milestone count for a chapter.
    /// </summary>
    public int GetMilestoneTotal(string chapterName)
    {
        if (string.IsNullOrEmpty(chapterName)) return 0;
        int i = CurrentSave.progressChapterKeys.IndexOf(chapterName);
        if (i < 0 || i >= CurrentSave.progressMilestoneTotals.Count) return 0;
        return CurrentSave.progressMilestoneTotals[i];
    }

    /// <summary>
    /// Returns all completed milestone IDs for a chapter.
    /// Returns empty list if none saved.
    /// </summary>
    public List<string> GetCompletedMilestones(string chapterName)
    {
        if (string.IsNullOrEmpty(chapterName)) return new List<string>();

        int i = CurrentSave.progressChapterKeys.IndexOf(chapterName);
        if (i < 0 || string.IsNullOrEmpty(CurrentSave.progressMilestoneValues[i]))
            return new List<string>();

        return new List<string>(CurrentSave.progressMilestoneValues[i].Split(','));
    }

    /// <summary>
    /// Clears all saved milestones for a chapter.
    /// Call this when a chapter is reset.
    /// </summary>
    public void ClearChapterMilestones(string chapterName)
    {
        if (string.IsNullOrEmpty(chapterName)) return;

        int i = CurrentSave.progressChapterKeys.IndexOf(chapterName);
        if (i >= 0)
        {
            CurrentSave.progressMilestoneValues[i] = "";
            SaveGame();
            Debug.Log("[SaveManager] Milestones cleared: " + chapterName);
        }
    }

    // -----------------------------------------------------------------------
    //  Core IO
    // -----------------------------------------------------------------------

    private void SaveGame()
    {
        if (CurrentSave == null)
            CurrentSave = new SaveData();

        CurrentSave.EnsureImmunizationRecord();

        string json = JsonUtility.ToJson(CurrentSave, true);
        File.WriteAllText(_savePath, json);

        Debug.Log("[SaveManager] SAVED:\n" + json);
    }

    private void LoadGame()
    {
        if (!File.Exists(_savePath))
        {
            Debug.Log("[SaveManager] No save file found — starting fresh.");
            CurrentSave = new SaveData();
            CurrentSave.EnsureImmunizationRecord();
            return;
        }

        string json = File.ReadAllText(_savePath);
        CurrentSave = JsonUtility.FromJson<SaveData>(json);

        if (CurrentSave == null)
            CurrentSave = new SaveData();

        CurrentSave.EnsureImmunizationRecord();

        Debug.Log("[SaveManager] LOADED:\n" + json);
    }

    public void DeleteSave()
    {
        if (File.Exists(_savePath))
        {
            File.Delete(_savePath);
            Debug.Log("[SaveManager] Save file deleted.");
        }

        CurrentSave = new SaveData();
        CurrentSave.EnsureImmunizationRecord();
    }

    public bool HasSave() => File.Exists(_savePath);

    // -----------------------------------------------------------------------
    //  Immunization
    // -----------------------------------------------------------------------

    public void SetImmunizationDose(string vaccineName, int doseNumber, bool completed)
    {
        CurrentSave.EnsureImmunizationRecord();

        switch (vaccineName)
        {
            case "BCG":
                if (doseNumber != 1) return;
                CurrentSave.immunizationRecord.bcg.dose1 = completed;
                break;

            case "HepatitisB":
                if (doseNumber != 1) return;
                CurrentSave.immunizationRecord.hepatitisB.dose1 = completed;
                break;

            case "Pentavalent":
                if (doseNumber == 1) CurrentSave.immunizationRecord.pentavalent.dose1 = completed;
                else if (doseNumber == 2) CurrentSave.immunizationRecord.pentavalent.dose2 = completed;
                else if (doseNumber == 3) CurrentSave.immunizationRecord.pentavalent.dose3 = completed;
                else return;
                break;

            case "OPV":
                if (doseNumber == 1) CurrentSave.immunizationRecord.opv.dose1 = completed;
                else if (doseNumber == 2) CurrentSave.immunizationRecord.opv.dose2 = completed;
                else if (doseNumber == 3) CurrentSave.immunizationRecord.opv.dose3 = completed;
                else return;
                break;

            case "IPV":
                if (doseNumber != 1) return;
                CurrentSave.immunizationRecord.ipv.dose1 = completed;
                break;

            case "PCV":
                if (doseNumber == 1) CurrentSave.immunizationRecord.pcv.dose1 = completed;
                else if (doseNumber == 2) CurrentSave.immunizationRecord.pcv.dose2 = completed;
                else if (doseNumber == 3) CurrentSave.immunizationRecord.pcv.dose3 = completed;
                else return;
                break;

            case "MMR":
                if (doseNumber == 1) CurrentSave.immunizationRecord.mmr.dose1 = completed;
                else if (doseNumber == 2) CurrentSave.immunizationRecord.mmr.dose2 = completed;
                else return;
                break;

            default:
                Debug.LogWarning("Unknown vaccine: " + vaccineName);
                return;
        }

        SaveGame();
        Debug.Log("[SaveManager] " + vaccineName + " Dose " + doseNumber + " = " + completed);
    }

    // -----------------------------------------------------------------------
    //  Reset
    // -----------------------------------------------------------------------

    public void ResetGameProgress()
    {
        CurrentSave = new SaveData();
        CurrentSave.EnsureImmunizationRecord();
        CurrentSave.termsAccepted = true;
        CurrentSave.currentScene = "";
        CurrentSave.chapter2Completed = false;
        CurrentSave.chapter3Completed = false;
        CurrentSave.chapter4Completed = false;
        CurrentSave.chapter5Completed = false;

        CurrentSave.lastSceneChapter1 = "";
        CurrentSave.lastSceneChapter2 = "";
        CurrentSave.lastSceneChapter3 = "";
        CurrentSave.lastSceneChapter4 = "";
        CurrentSave.lastSceneChapter5 = "";

        CurrentSave.lastSceneReplayChapter1 = "";
        CurrentSave.lastSceneReplayChapter2 = "";
        CurrentSave.lastSceneReplayChapter3 = "";
        CurrentSave.lastSceneReplayChapter4 = "";
        CurrentSave.lastSceneReplayChapter5 = "";

        CurrentSave.quizScoreChapter1 = 0;
        CurrentSave.quizScoreChapter2 = 0;
        CurrentSave.quizScoreChapter3 = 0;
        CurrentSave.quizScoreChapter4 = 0;
        CurrentSave.quizScoreChapter5 = 0;

        CurrentSave.quizAttemptedChapter1 = false;
        CurrentSave.quizAttemptedChapter2 = false;
        CurrentSave.quizAttemptedChapter3 = false;
        CurrentSave.quizAttemptedChapter4 = false;
        CurrentSave.quizAttemptedChapter5 = false;

        CurrentSave.babyName = "";
        CurrentSave.IsGiveVaccine = "";
        CurrentSave.viewedVideos.Clear();
        CurrentSave.progressChapterKeys.Clear();
        CurrentSave.progressMilestoneValues.Clear();
        CurrentSave.progressMilestoneTotals.Clear();

        _activeChapter = "";
        _isReplayMode = false;

        SaveGame();

        Debug.Log("[SaveManager] Game progress reset successfully!");
        Debug.Log("[SaveManager] Terms Accepted: " + CurrentSave.termsAccepted);
        Debug.Log("[SaveManager] Starting Scene: " + CurrentSave.currentScene);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        Debug.Log("[RESET TEST] ResetGameProgress() was called!");
    }

    public void ResetChapterProgressFrom(int startingChapter)
    {
        if (startingChapter < 1 || startingChapter > 5)
        {
            Debug.LogWarning("[SaveManager] Invalid chapter number: " + startingChapter);
            return;
        }

        CurrentSave.EnsureImmunizationRecord();

        for (int chapter = startingChapter; chapter <= 5; chapter++)
        {
            switch (chapter)
            {
                case 1:
                    CurrentSave.chapter1Completed = false;
                    CurrentSave.lastSceneChapter1 = "";
                    CurrentSave.lastSceneReplayChapter1 = "";
                    ClearChapterMilestones("Chapter1");
                    break;

                case 2:
                    CurrentSave.chapter2Completed = false;
                    CurrentSave.lastSceneChapter2 = "";
                    CurrentSave.lastSceneReplayChapter2 = "";
                    CurrentSave.immunizationRecord.bcg.dose1 = false;
                    CurrentSave.immunizationRecord.hepatitisB.dose1 = false;
                    CurrentSave.babyName = "";
                    CurrentSave.IsGiveVaccine = "";
                    ClearChapterMilestones("Chapter2");
                    break;

                case 3:
                    CurrentSave.chapter3Completed = false;
                    CurrentSave.lastSceneChapter3 = "";
                    CurrentSave.lastSceneReplayChapter3 = "";
                    ClearChapterMilestones("Chapter3");
                    break;

                case 4:
                    CurrentSave.chapter4Completed = false;
                    CurrentSave.lastSceneChapter4 = "";
                    CurrentSave.lastSceneReplayChapter4 = "";
                    CurrentSave.immunizationRecord.pentavalent.dose1 = false;
                    CurrentSave.immunizationRecord.pentavalent.dose2 = false;
                    CurrentSave.immunizationRecord.pentavalent.dose3 = false;
                    CurrentSave.immunizationRecord.ipv.dose1 = false;
                    CurrentSave.immunizationRecord.pcv.dose1 = false;
                    CurrentSave.immunizationRecord.pcv.dose2 = false;
                    CurrentSave.immunizationRecord.pcv.dose3 = false;
                    CurrentSave.immunizationRecord.opv.dose1 = false;
                    CurrentSave.immunizationRecord.opv.dose2 = false;
                    CurrentSave.immunizationRecord.opv.dose3 = false;
                    ClearChapterMilestones("Chapter4");
                    break;

                case 5:
                    CurrentSave.chapter5Completed = false;
                    CurrentSave.lastSceneChapter5 = "";
                    CurrentSave.lastSceneReplayChapter5 = "";
                    CurrentSave.immunizationRecord.mmr.dose1 = false;
                    CurrentSave.immunizationRecord.mmr.dose2 = false;
                    ClearChapterMilestones("Chapter5");
                    break;
            }
        }

        CurrentSave.currentScene = "";
        _activeChapter = "";
        _isReplayMode = false;

        SaveGame();

        Debug.Log("[SaveManager] Chapter " + startingChapter + " onward has been reset. Other save data was preserved.");
    }

    public void RestartFromSavedScene()
    {
        string sceneToLoad = CurrentSave.currentScene;

        // If currently replaying a completed chapter,
        // use the replay checkpoint instead.
        if (_isReplayMode && !string.IsNullOrEmpty(_activeChapter))
        {
            string replayScene = GetReplayChapterScene(_activeChapter);

            if (!string.IsNullOrEmpty(replayScene))
                sceneToLoad = replayScene;
        }

        if (string.IsNullOrEmpty(sceneToLoad))
        {
            Debug.LogWarning("[SaveManager] No saved scene to restart.");
            return;
        }

        Debug.Log("[SaveManager] Restarting saved scene: " + sceneToLoad);

        SceneManager.LoadScene(sceneToLoad);
    }
}
