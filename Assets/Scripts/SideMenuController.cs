
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class SideMenuController : MonoBehaviour
{
    [Header("UI Elements")]
    public RectTransform menuPanel;
    public CanvasGroup scrimCanvasGroup;
    public GameObject hamburgerButton;

    [Header("Animation Settings")]
    public float animationDuration = 0.4f;
    public AnimationCurve easingCurve =
        AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    // Animator pause manager
    private AnimatorPauseManager animatorPauseManager;

    // Supports MULTIPLE VideoControllers
    private VideoController[] videoControllers; 

    [Header("Navigation Scene Names")]
    public string storySceneName = "Chapters";
    public string homeSceneName = "TitleScene";

    [Header("Quiz Settings")]
    [Tooltip("Must match the chapter JSON/save name, such as Chapter1, Chapter2, etc.")]
    public string chapterFileName = "Chapter1";

    [Tooltip("Scene to load after the quiz is completed.")]
    public string nextChapterScene = "Scene13";

    [Tooltip("Lock icon shown when the quiz has not been attempted.")]
    public GameObject quizLockIcon;

    // Shared quiz scene
    private const string QUIZ_SCENE_NAME = "ChapterQuiz";

    private bool isOpen = false;
    private Coroutine transitionCoroutine;

    private Vector2 closedPosition;
    private Vector2 openedPosition;

    private SceneFade fadeManager;

    // =============================================================
    // START
    // =============================================================

    private void Start()
    {
        fadeManager =
            Object.FindFirstObjectByType<SceneFade>();

        // Find Animator Pause Manager
        if (animatorPauseManager == null)
        {
            animatorPauseManager =
                Object.FindFirstObjectByType<AnimatorPauseManager>();
        }

        // Find Hamburger Button
        if (hamburgerButton == null && transform.parent != null)
        {
            var burgerTransform =
                transform.parent.Find("HamburgerButton");

            if (burgerTransform != null)
            {
                hamburgerButton = burgerTransform.gameObject;
            }
        }

        // Menu Positions
        if (menuPanel != null)
        {
            float panelWidth = menuPanel.rect.width;

            openedPosition = new Vector2(
                0f,
                menuPanel.anchoredPosition.y
            );

            closedPosition = new Vector2(
                -panelWidth,
                menuPanel.anchoredPosition.y
            );

            menuPanel.anchoredPosition = closedPosition;
        }

        // Scrim
        if (scrimCanvasGroup != null)
        {
            scrimCanvasGroup.alpha = 0f;
            scrimCanvasGroup.blocksRaycasts = false;
        }

        // Hamburger Button
        if (hamburgerButton != null)
        {
            var burgerBtn =
                hamburgerButton.GetComponent<Button>();

            if (burgerBtn != null)
            {
                burgerBtn.onClick.RemoveAllListeners();
                burgerBtn.onClick.AddListener(ToggleMenu);
            }
        }

        // Scrim Button
        if (scrimCanvasGroup != null)
        {
            var scrimBtn =
                scrimCanvasGroup.GetComponent<Button>();

            if (scrimBtn != null)
            {
                scrimBtn.onClick.RemoveAllListeners();
                scrimBtn.onClick.AddListener(CloseMenu);
            }
        }

        // Menu Buttons
        if (menuPanel != null)
        {
            // Story Button
            var storyBtn =
                menuPanel
                    .Find("ButtonContainer/StoryButton")
                    ?.GetComponent<Button>();

            if (storyBtn != null)
            {
                storyBtn.onClick.RemoveAllListeners();
                storyBtn.onClick.AddListener(OnStoryClicked);
            }

            // Quiz Button
            var quizBtn =
                menuPanel
                    .Find("ButtonContainer/QuizButton")
                    ?.GetComponent<Button>();

            if (quizBtn != null)
            {
                quizBtn.onClick.RemoveAllListeners();
                quizBtn.onClick.AddListener(OnQuizClicked);

                UpdateQuizButtonState(quizBtn);
            }

            // Settings Button
            var settingsBtn =
                menuPanel
                    .Find("ButtonContainer/SettingsButton")
                    ?.GetComponent<Button>();

            if (settingsBtn != null)
            {
                settingsBtn.onClick.RemoveAllListeners();
                settingsBtn.onClick.AddListener(OnSettingsClicked);
            }

            // Home Button
            var homeBtn =
                menuPanel
                    .Find("ButtonContainer/HomeButton")
                    ?.GetComponent<Button>();

            if (homeBtn != null)
            {
                homeBtn.onClick.RemoveAllListeners();
                homeBtn.onClick.AddListener(OnHomeClicked);
            }
        }

        // Hamburger Visible
        if (hamburgerButton != null)
        {
            hamburgerButton.SetActive(true);
        }
    }

    // =============================================================
    // QUIZ LOCK SYSTEM
    // =============================================================

    private void UpdateQuizButtonState(Button quizButton)
    {
        if (quizButton == null)
            return;

        if (SaveManager.Instance == null)
        {
            Debug.LogWarning(
                "[SideMenu] SaveManager not found. " +
                "Quiz button will remain disabled."
            );

            quizButton.interactable = false;

            if (quizLockIcon != null)
                quizLockIcon.SetActive(true);

            return;
        }

        if (string.IsNullOrEmpty(chapterFileName))
        {
            Debug.LogWarning(
                "[SideMenu] Chapter File Name is empty."
            );

            quizButton.interactable = false;

            if (quizLockIcon != null)
                quizLockIcon.SetActive(true);

            return;
        }

        bool quizAttempted =
            SaveManager.Instance.IsQuizAttempted(
                chapterFileName
            );

        quizButton.interactable = quizAttempted;

        if (quizLockIcon != null)
        {
            quizLockIcon.SetActive(!quizAttempted);
        }

        Debug.Log(
            $"[SideMenu] Quiz Button State\n" +
            $"Chapter: {chapterFileName}\n" +
            $"Quiz Attempted: {quizAttempted}\n" +
            $"Button Enabled: {quizButton.interactable}\n" +
            $"Lock Visible: {!quizAttempted}"
        );
    }

    // =============================================================
    // MENU
    // =============================================================

    public void ToggleMenu()
    {
        if (isOpen)
            CloseMenu();
        else
            OpenMenu();
    }

    // =============================================================
    // OPEN MENU
    // =============================================================

    public void OpenMenu()
    {
        if (isOpen)
            return;

        isOpen = true;

        // ---------------------------------------------------------
        // Pause Audio
        // ---------------------------------------------------------

        if (AudioManager.Instance != null)
            AudioManager.Instance.SetSideMenuAudioPaused(true);

        // ---------------------------------------------------------
        // FIND ALL VIDEO CONTROLLERS
        // Includes inactive GameObjects.
        // ---------------------------------------------------------

        videoControllers =
            Object.FindObjectsByType<VideoController>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

        Debug.Log(
            $"[SideMenu] Found {videoControllers.Length} VideoControllers."
        );

        // ---------------------------------------------------------
        // Pause All Currently Playing Videos
        // ---------------------------------------------------------

        foreach (VideoController controller in videoControllers)
        {
            if (controller != null)
            {
                controller.PauseVideoForSideMenu();
            }
        }

        // ---------------------------------------------------------
        // Pause Gameplay Animators
        // ---------------------------------------------------------

        if (animatorPauseManager != null)
            animatorPauseManager.PauseAll();

        // ---------------------------------------------------------
        // Animate Menu
        // ---------------------------------------------------------

        if (transitionCoroutine != null)
            StopCoroutine(transitionCoroutine);

        transitionCoroutine =
            StartCoroutine(AnimateTransition(true));
    }

    // =============================================================
    // CLOSE MENU
    // =============================================================

    public void CloseMenu()
    {
        if (!isOpen)
            return;

        isOpen = false;

        // Resume Audio
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetSideMenuAudioPaused(false);

        if (transitionCoroutine != null)
            StopCoroutine(transitionCoroutine);

        transitionCoroutine =
            StartCoroutine(AnimateTransition(false));
    }

    // =============================================================
    // MENU ANIMATION
    // =============================================================

    private IEnumerator AnimateTransition(bool open)
    {
        float elapsed = 0f;

        Vector2 startPos =
            menuPanel != null
                ? menuPanel.anchoredPosition
                : Vector2.zero;

        Vector2 targetPos =
            open
                ? openedPosition
                : closedPosition;

        float startAlpha =
            scrimCanvasGroup != null
                ? scrimCanvasGroup.alpha
                : 0f;

        float targetAlpha =
            open
                ? 1f
                : 0f;

        if (scrimCanvasGroup != null && open)
            scrimCanvasGroup.blocksRaycasts = true;

        if (hamburgerButton != null)
            hamburgerButton.SetActive(!open);

        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t =
                Mathf.Clamp01(
                    elapsed / animationDuration
                );

            float curveT =
                easingCurve.Evaluate(t);

            if (menuPanel != null)
            {
                menuPanel.anchoredPosition =
                    Vector2.Lerp(
                        startPos,
                        targetPos,
                        curveT
                    );
            }

            if (scrimCanvasGroup != null)
            {
                scrimCanvasGroup.alpha =
                    Mathf.Lerp(
                        startAlpha,
                        targetAlpha,
                        curveT
                    );
            }

            yield return null;
        }

        if (menuPanel != null)
            menuPanel.anchoredPosition = targetPos;

        if (scrimCanvasGroup != null)
        {
            scrimCanvasGroup.alpha = targetAlpha;
            scrimCanvasGroup.blocksRaycasts = open;
        }

        if (hamburgerButton != null)
            hamburgerButton.SetActive(!open);

        transitionCoroutine = null;

        // ---------------------------------------------------------
        // RESUME AFTER MENU FULLY CLOSES
        // ---------------------------------------------------------

        if (!open)
        {
            // Resume Gameplay
            if (animatorPauseManager != null)
                animatorPauseManager.ResumeAll();

            // Resume Only Videos That Were Playing Before Menu Opened
            if (videoControllers != null)
            {
                foreach (VideoController controller in videoControllers)
                {
                    if (controller != null)
                    {
                        controller.ResumeVideoAfterSideMenu();
                    }
                }
            }

            // Clear cached references
            videoControllers = null;
        }
    }

    // =============================================================
    // STORY
    // =============================================================

    public void OnStoryClicked()
    {
        CloseMenu();
        LoadSceneWithName(storySceneName);
    }

    // =============================================================
    // QUIZ
    // =============================================================

    public void OnQuizClicked()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError(
                "[SideMenu] SaveManager instance not found."
            );

            return;
        }

        if (string.IsNullOrEmpty(chapterFileName))
        {
            Debug.LogError(
                "[SideMenu] Chapter File Name is empty."
            );

            return;
        }

        bool quizAttempted =
            SaveManager.Instance.IsQuizAttempted(
                chapterFileName
            );

        if (!quizAttempted)
        {
            Debug.Log(
                "[SideMenu] Quiz is locked for "
                + chapterFileName
            );

            return;
        }

        if (AudioManager.Instance != null)
            AudioManager.Instance.StopAllSounds();

        CloseMenu();

        if (string.IsNullOrEmpty(nextChapterScene))
        {
            Debug.LogWarning(
                "[SideMenu] Next Chapter Scene is empty."
            );
        }

        QuizSceneData.chapterFileName =
            chapterFileName;

        QuizSceneData.nextChapterScene =
            nextChapterScene;

        Debug.Log(
            $"[SideMenu] Opening Quiz\n" +
            $"Chapter: {chapterFileName}\n" +
            $"Next Chapter: {nextChapterScene}"
        );

        LoadSceneWithName(QUIZ_SCENE_NAME);
    }

    // =============================================================
    // SETTINGS
    // =============================================================

    public void OnSettingsClicked()
    {
        SettingsController settingsController =
            Object.FindFirstObjectByType<SettingsController>();

        if (settingsController != null)
        {
            // Keep the side menu and scrim open.
            // Gameplay and video remain paused while Settings is displayed.
            settingsController.OpenSettings();
        }
        else
        {
            Debug.LogWarning(
                "[SideMenu] SettingsController not found in the scene."
            );
        }
    }

    // =============================================================
    // HOME
    // =============================================================

    public void OnHomeClicked()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.StopAllSounds();

        CloseMenu();
        LoadSceneWithName(homeSceneName);
    }

    // =============================================================

    // SCENE LOADING
    // =============================================================

    private void LoadSceneWithName(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            Debug.LogWarning(
                "[SideMenu] Scene name is empty."
            );

            return;
        }

        if (SceneManager.GetActiveScene().name == name)
        {
            Debug.Log(
                $"[SideMenu] Already in scene: {name}"
            );

            return;
        }

        if (fadeManager != null)
        {
            fadeManager.FadeToScene(name);
        }
        else
        {
            SceneManager.LoadScene(name);
        }
    }
}
