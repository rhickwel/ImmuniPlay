
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [Header("Start / Continue Button")]
    public Button startButton;
    public TMP_Text startButtonText;

    [Header("Scene Names")]
    [Tooltip("Scene to load when starting a brand-new game")]
    public string newGameScene = "Chapter1Scene1";

    private LanguageManager.Language lastLanguage;

    // -----------------------------------------------------------------------
    // Unity lifecycle
    // -----------------------------------------------------------------------

    void Start()
    {
        UpdateStartButtonText();

        if (LanguageManager.Instance != null)
        {
            lastLanguage = LanguageManager.Instance.CurrentLanguage;
        }
        else
        {
            lastLanguage = LanguageManager.Language.English;
        }
    }

    void Update()
    {
        // Detect language changes while the Main Menu is open
        if (LanguageManager.Instance == null)
            return;

        if (lastLanguage != LanguageManager.Instance.CurrentLanguage)
        {
            lastLanguage = LanguageManager.Instance.CurrentLanguage;
            UpdateStartButtonText();
        }
    }

    // -----------------------------------------------------------------------
    // Start / Continue button text
    // -----------------------------------------------------------------------

    private void UpdateStartButtonText()
    {
        if (startButtonText == null)
            return;

        bool hasValidScene = HasValidSavedScene();
        bool isTagalog = LanguageManager.Instance != null &&
                        LanguageManager.Instance.CurrentLanguage ==
                        LanguageManager.Language.Filipino;

        if (isTagalog)
        {
            startButtonText.text = hasValidScene ? "IPAGPATULOY" : "SIMULAN";
        }
        else
        {
            startButtonText.text = hasValidScene ? "CONTINUE" : "START";
        }
    }

    // -----------------------------------------------------------------------
    // Button callbacks
    // -----------------------------------------------------------------------

    public void OnStartOrContinue()
    {
        if (HasValidSavedScene())
        {
            // Returning player — jump straight to the last saved scene
            Debug.Log("[MainMenu] Continuing from: " +
                      SaveManager.Instance.CurrentSave.currentScene);

            SaveManager.Instance.LoadSavedScene();
        }
        else
        {
            // New player OR save exists but no scene was recorded yet
            Debug.Log("[MainMenu] Starting new game: " + newGameScene);

            if (SaveManager.Instance != null)
                SaveManager.Instance.SaveCurrentScene(newGameScene);

            SceneManager.LoadScene(newGameScene);
        }
    }

    // -----------------------------------------------------------------------
    // Helpers
    // -----------------------------------------------------------------------

    private bool HasValidSavedScene()
    {
        if (SaveManager.Instance == null) return false;
        if (!SaveManager.Instance.HasSave()) return false;

        string savedScene = SaveManager.Instance.CurrentSave.currentScene;
        return !string.IsNullOrEmpty(savedScene);
    }

    // -----------------------------------------------------------------------
    // Quit button
    // -----------------------------------------------------------------------

    public void OnQuit()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
