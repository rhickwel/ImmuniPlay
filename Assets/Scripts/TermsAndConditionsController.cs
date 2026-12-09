using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class TermsAndConditionsController : MonoBehaviour
{
    // =========================================================
    // REFERENCES
    // =========================================================

    [Header("Terms and Conditions References")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private ScrollRect scrollView;
    [SerializeField] private Toggle agreeToggle;
    [SerializeField] private Button agreeButton;
    [SerializeField] private Button disagreeButton;

    [Header("Agree Button Visuals")]
    [SerializeField] private GameObject panel1;
    [SerializeField] private GameObject text1;
    [SerializeField] private GameObject panel2;
    [SerializeField] private GameObject text2;

    // =========================================================
    // FIRST LAUNCH LANGUAGE SELECTION
    // =========================================================

    [Header("First Launch Language Selection")]
    [SerializeField] private GameObject languageSelectionPanel;
    [SerializeField] private Button englishButton;
    [SerializeField] private Button filipinoButton;

    // =========================================================
    // OPTIONS
    // =========================================================

    [Header("Options")]
    [Tooltip("Checkbox stays locked until the player scrolls to the bottom.")]
    [SerializeField] private bool requireScrollToBottom = true;

    [Tooltip("File name of the save JSON inside Application.persistentDataPath.")]
    [SerializeField] private string saveFileName = "save.json";

    [Tooltip("ON: Disagree quits the game. OFF: it only closes the popup.")]
    [SerializeField] private bool quitOnDisagree = false;

    // =========================================================
    // EVENTS
    // =========================================================

    [Header("Events")]
    public UnityEvent onAgreed;
    public UnityEvent onDisagreed;

    // =========================================================
    // PRIVATE VARIABLES
    // =========================================================

    private bool reachedBottom;

    // =========================================================
    // AWAKE
    // =========================================================

    private void Awake()
    {
        // Make sure the Terms panel is assigned.
        // Do NOT default this to the TermsManager GameObject.
        if (panelRoot == null)
        {
            Debug.LogError(
                "TermsAndConditionsController: Panel Root is not assigned!",
                this
            );
        }
    }

    // =========================================================
    // ON ENABLE
    // =========================================================

    private void OnEnable()
    {
        // -----------------------------------------------------
        // EXISTING SAVE JSON
        // -----------------------------------------------------

        if (IsJsonLoaded())
        {
            if (languageSelectionPanel != null)
                languageSelectionPanel.SetActive(false);

            if (panelRoot != null)
                panelRoot.SetActive(false);

            return;
        }

        // -----------------------------------------------------
        // FIRST LAUNCH
        // -----------------------------------------------------

        if (panelRoot != null)
            panelRoot.SetActive(false);

        if (languageSelectionPanel != null)
            languageSelectionPanel.SetActive(true);

        // Language selection button listeners
        if (englishButton != null)
            englishButton.onClick.AddListener(SelectEnglish);

        if (filipinoButton != null)
            filipinoButton.onClick.AddListener(SelectFilipino);
    }

    // =========================================================
    // ON DISABLE
    // =========================================================

    private void OnDisable()
    {
        // Remove language button listeners
        if (englishButton != null)
            englishButton.onClick.RemoveListener(SelectEnglish);

        if (filipinoButton != null)
            filipinoButton.onClick.RemoveListener(SelectFilipino);

        // Remove Terms and Conditions listeners
        if (scrollView != null)
            scrollView.onValueChanged.RemoveListener(OnScrolled);

        if (agreeToggle != null)
            agreeToggle.onValueChanged.RemoveListener(OnToggleChanged);

        if (agreeButton != null)
            agreeButton.onClick.RemoveListener(OnAgreeClicked);

        if (disagreeButton != null)
            disagreeButton.onClick.RemoveListener(OnDisagreeClicked);
    }

    // =========================================================
    // LANGUAGE SELECTION
    // =========================================================

    private void SelectEnglish()
    {
        if (LanguageManager.Instance != null)
        {
            LanguageManager.Instance.SetLanguage(
                LanguageManager.Language.English
            );
        }
        else
        {
            Debug.LogError(
                "TermsAndConditionsController: LanguageManager.Instance is null!"
            );
        }

        ShowTermsPanel();
    }

    private void SelectFilipino()
    {
        if (LanguageManager.Instance != null)
        {
            LanguageManager.Instance.SetLanguage(
                LanguageManager.Language.Filipino
            );
        }
        else
        {
            Debug.LogError(
                "TermsAndConditionsController: LanguageManager.Instance is null!"
            );
        }

        ShowTermsPanel();
    }

    // =========================================================
    // SHOW TERMS AND CONDITIONS
    // =========================================================

    private void ShowTermsPanel()
    {
        // Hide language selection
        if (languageSelectionPanel != null)
            languageSelectionPanel.SetActive(false);

        // Show Terms and Conditions
        if (panelRoot != null)
            panelRoot.SetActive(true);

        // -----------------------------------------------------
        // RESET STATE
        // -----------------------------------------------------

        if (agreeToggle != null)
            agreeToggle.isOn = false;

        reachedBottom = !requireScrollToBottom;

        if (agreeToggle != null)
            agreeToggle.interactable = reachedBottom;

        if (agreeButton != null)
            agreeButton.interactable = false;

        UpdateAgreeVisuals(false);

        // -----------------------------------------------------
        // SCROLL VIEW
        // -----------------------------------------------------

        if (scrollView != null)
        {
            scrollView.verticalNormalizedPosition = 1f;
            scrollView.onValueChanged.RemoveListener(OnScrolled);
            scrollView.onValueChanged.AddListener(OnScrolled);
        }

        // -----------------------------------------------------
        // BUTTON LISTENERS
        // -----------------------------------------------------

        if (agreeToggle != null)
        {
            agreeToggle.onValueChanged.RemoveListener(OnToggleChanged);
            agreeToggle.onValueChanged.AddListener(OnToggleChanged);
        }

        if (agreeButton != null)
        {
            agreeButton.onClick.RemoveListener(OnAgreeClicked);
            agreeButton.onClick.AddListener(OnAgreeClicked);
        }

        if (disagreeButton != null)
        {
            disagreeButton.onClick.RemoveListener(OnDisagreeClicked);
            disagreeButton.onClick.AddListener(OnDisagreeClicked);
        }
    }

    // =========================================================
    // SCROLL DETECTION
    // =========================================================

    private void OnScrolled(Vector2 pos)
    {
        // 0 = bottom of ScrollView
        if (!reachedBottom && pos.y <= 0.02f)
        {
            reachedBottom = true;

            if (agreeToggle != null)
                agreeToggle.interactable = true;
        }
    }

    // =========================================================
    // CHECKBOX
    // =========================================================

    private void OnToggleChanged(bool isOn)
    {
        if (agreeButton != null)
            agreeButton.interactable = isOn && reachedBottom;

        UpdateAgreeVisuals(isOn);
    }

    // =========================================================
    // AGREE BUTTON VISUALS
    // =========================================================

    private void UpdateAgreeVisuals(bool isChecked)
    {
        // Unchecked = Panel1 + Text1
        // Checked = Panel2 + Text2

        if (panel1 != null)
            panel1.SetActive(!isChecked);

        if (text1 != null)
            text1.SetActive(!isChecked);

        if (panel2 != null)
            panel2.SetActive(isChecked);

        if (text2 != null)
            text2.SetActive(isChecked);
    }

    // =========================================================
    // AGREE
    // =========================================================

    private void OnAgreeClicked()
    {
        if (agreeToggle == null || !agreeToggle.isOn)
            return;

        // Save Terms and Conditions acceptance
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SetTermsAccepted();
        }

        // Close Terms panel
        if (panelRoot != null)
            panelRoot.SetActive(false);

        // Invoke event
        onAgreed?.Invoke();
    }

    // =========================================================
    // CHECK SAVE JSON
    // =========================================================

    private bool IsJsonLoaded()
    {
        bool loaded;

        if (SaveManager.Instance != null)
        {
            loaded = SaveManager.Instance.HasSave();
        }
        else
        {
            string path = Path.Combine(
                Application.persistentDataPath,
                saveFileName
            );

            loaded = File.Exists(path) &&
                    new FileInfo(path).Length > 0;
        }

        Debug.Log(
            $"[T&C] JSON save exists = {loaded} " +
            $"(SaveManager ready: {SaveManager.Instance != null})"
        );

        return loaded;
    }

    // =========================================================
    // DISAGREE
    // =========================================================

    private void OnDisagreeClicked()
    {
        onDisagreed?.Invoke();

        if (quitOnDisagree)
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
        else
        {
            if (panelRoot != null)
                panelRoot.SetActive(false);
        }
    }
}