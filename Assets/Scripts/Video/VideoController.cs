
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class VideoController : MonoBehaviour
{
    public enum TransitionType
    {
        DisableAndEnable,
        LoadScene
    }

    public enum PlayTrigger
    {
        OnSceneLoaded,
        OnButtonPressed,
        OnObjectEnabled
    }

    [Header("VIDEO")]
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private GameObject videoPanel;

    [Header("VIDEO LOCALIZATION")]
    [SerializeField] private VideoClip englishVideo;
    [SerializeField] private VideoClip filipinoVideo;

    [Header("PLAY SETTINGS")]
    [SerializeField] private PlayTrigger playTrigger = PlayTrigger.OnButtonPressed;

    [Header("VIDEO SAVE")]
    [Tooltip("Must match the Video Id in VideoViewTracker.")]
    [SerializeField] private string videoID;

    [Header("SKIP BUTTON")]
    [Tooltip("Skip button shown only if this video was already viewed.")]
    [SerializeField] private GameObject skipButton;

    [Header("AFTER VIDEO")]
    [SerializeField]
    private TransitionType transitionType =
        TransitionType.DisableAndEnable;

    [Header("UNITY SCENE")]
    [SerializeField] private string nextSceneName;

    [Header("GAMEOBJECTS TO SHOW")]
    [SerializeField]
    private List<GameObject> gameObjectsToShow =
        new List<GameObject>();

    [Header("GAMEOBJECTS TO HIDE")]
    [SerializeField]
    private List<GameObject> gameObjectsToHide =
        new List<GameObject>();

    private bool videoFinished = false;
    private bool isPlaying = false;
    private bool wasPlayingBeforeMenuPause = false;

    private int lastLanguage = -1;

    // Original clip used as fallback if a localized clip is missing.
    private VideoClip originalVideoClip;

    private void Awake()
    {
        if (videoPlayer == null)
        {
            videoPlayer = GetComponentInChildren<VideoPlayer>();
        }

        if (videoPlayer != null)
        {
            originalVideoClip = videoPlayer.clip;
            videoPlayer.loopPointReached += OnVideoFinished;
        }
        else
        {
            Debug.LogError(
                "VideoController: No VideoPlayer found.",
                this
            );
        }

        if (skipButton != null)
        {
            skipButton.SetActive(false);
        }
        else
        {
            Debug.LogError(
                "VideoController: Skip Button is NOT assigned!",
                this
            );
        }
    }

    private void SetupVideoAudio()
    {
        if (videoPlayer == null)
            return;

        if (AudioManager.Instance == null)
        {
            Debug.LogWarning(
                "VideoController: AudioManager.Instance is null.",
                this
            );
            return;
        }

        AudioSource source = AudioManager.Instance.VideoSource;

        if (source == null)
        {
            Debug.LogWarning(
                "VideoController: Video AudioSource is not assigned.",
                this
            );
            return;
        }

        videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
        videoPlayer.EnableAudioTrack(0, true);
        videoPlayer.SetTargetAudioSource(0, source);
    }

    private void OnEnable()
    {
        if (playTrigger == PlayTrigger.OnObjectEnabled)
        {
            Debug.Log(
                "VideoController: GameObject enabled. Playing video.",
                this
            );

            PlayVideo();
        }
    }

    private void Start()
    {
        SetupVideoAudio();

        UpdateLastLanguage();

        if (playTrigger == PlayTrigger.OnSceneLoaded)
        {
            Debug.Log(
                "VideoController: Starting video on scene load.",
                this
            );

            PlayVideo();
        }
        else if (playTrigger == PlayTrigger.OnButtonPressed)
        {
            Debug.Log(
                "VideoController: Waiting for button press.",
                this
            );
        }
    }

    private void Update()
    {
        if (LanguageManager.Instance == null)
            return;

        int currentLanguage =
            (int)LanguageManager.Instance.CurrentLanguage;

        if (currentLanguage == lastLanguage)
            return;

        lastLanguage = currentLanguage;

        // Only switch videos if the video is currently active.
        if (isPlaying && !videoFinished)
        {
            SwitchLocalizedVideo();
        }
    }

    private void UpdateLastLanguage()
    {
        if (LanguageManager.Instance != null)
        {
            lastLanguage =
                (int)LanguageManager.Instance.CurrentLanguage;
        }
    }

    private bool IsFilipino()
    {
        return LanguageManager.Instance != null &&
               LanguageManager.Instance.CurrentLanguage ==
               LanguageManager.Language.Filipino;
    }

    private VideoClip GetLocalizedVideo()
    {
        if (IsFilipino())
        {
            if (filipinoVideo != null)
                return filipinoVideo;
        }
        else
        {
            if (englishVideo != null)
                return englishVideo;
        }

        // Fallback if the selected localized video is not assigned.
        return originalVideoClip;
    }

    private void SwitchLocalizedVideo()
    {
        if (videoPlayer == null || videoFinished)
            return;

        // Remember if the video was paused before switching.
        bool shouldRemainPaused =
            wasPlayingBeforeMenuPause ||
            !videoPlayer.isPlaying;

        VideoClip newClip = GetLocalizedVideo();

        if (newClip == null)
        {
            Debug.LogWarning(
                "VideoController: No localized or original video clip found.",
                this
            );
            return;
        }

        Debug.Log(
            "VideoController: Switching language video. Restarting from 0:00.",
            this
        );

        // Stop the current video without triggering completion.
        videoPlayer.Stop();

        // Assign the new localized clip.
        videoPlayer.clip = newClip;

        ClearRenderTexture();

        // Keep video audio routed through AudioManager.
        SetupVideoAudio();

        // Restart the replacement video from the beginning.
        videoPlayer.Play();

        // If the side menu had paused the video, keep it paused.
        if (shouldRemainPaused)
        {
            videoPlayer.Pause();
        }
    }

    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoFinished;
        }
    }

    public void PlayVideo()
    {
        if (videoPlayer == null)
        {
            Debug.LogError(
                "VideoController: VideoPlayer is NOT assigned.",
                this
            );
            return;
        }

        if (isPlaying)
        {
            Debug.Log(
                "VideoController: Video is already playing.",
                this
            );
            return;
        }

        Debug.Log("VideoController: Starting video.", this);

        videoFinished = false;
        isPlaying = true;
        wasPlayingBeforeMenuPause = false;

        UpdateLastLanguage();

        // Select the correct language before playback begins.
        VideoClip selectedClip = GetLocalizedVideo();

        if (selectedClip != null)
        {
            videoPlayer.clip = selectedClip;
        }

        if (videoPanel != null)
        {
            videoPanel.SetActive(true);
        }

        bool alreadyViewed = false;

        if (SaveManager.Instance != null &&
            !string.IsNullOrEmpty(videoID))
        {
            alreadyViewed =
                SaveManager.Instance.IsVideoViewed(videoID);
        }

        if (skipButton != null)
        {
            skipButton.SetActive(alreadyViewed);
        }

        videoPlayer.Stop();
        ClearRenderTexture();

        // Pause background music and ambience.
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetVideoPlaybackActive(true);
        }

        SetupVideoAudio();

        videoPlayer.Play();

        Debug.Log(
            "VideoController: Video playback started.",
            this
        );
    }

    public void PauseVideoForSideMenu()
    {
        if (videoPlayer == null)
            return;

        if (videoFinished)
            return;

        if (isPlaying && videoPlayer.isPlaying)
        {
            wasPlayingBeforeMenuPause = true;

            videoPlayer.Pause();

            Debug.Log(
                "VideoController: Video paused for side menu.",
                this
            );
        }
    }

    public void ResumeVideoAfterSideMenu()
    {
        if (videoPlayer == null)
            return;

        if (wasPlayingBeforeMenuPause && !videoFinished)
        {
            videoPlayer.Play();

            Debug.Log(
                "VideoController: Video resumed after side menu.",
                this
            );
        }

        wasPlayingBeforeMenuPause = false;
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        if (videoFinished)
            return;

        videoFinished = true;
        isPlaying = false;
        wasPlayingBeforeMenuPause = false;

        Debug.Log("VideoController: Video finished.", this);

        if (skipButton != null)
        {
            skipButton.SetActive(false);
        }

        if (videoPanel != null)
        {
            videoPanel.SetActive(false);
        }

        ClearRenderTexture();

        // Resume background music and ambience.
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetVideoPlaybackActive(false);
        }

        PerformAfterVideoAction();
    }

    public void SkipVideo()
    {
        if (videoFinished)
            return;

        if (SaveManager.Instance == null)
        {
            Debug.LogWarning(
                "VideoController: SaveManager.Instance is null. " +
                "Skip is not available.",
                this
            );
            return;
        }

        if (string.IsNullOrEmpty(videoID))
        {
            Debug.LogWarning(
                "VideoController: Video ID is empty.",
                this
            );
            return;
        }

        if (!SaveManager.Instance.IsVideoViewed(videoID))
        {
            Debug.LogWarning(
                "VideoController: Cannot skip an unviewed video.",
                this
            );
            return;
        }

        videoFinished = true;
        isPlaying = false;
        wasPlayingBeforeMenuPause = false;

        Debug.Log(
            "VideoController: Video skipped: " + videoID,
            this
        );

        if (videoPlayer != null)
        {
            videoPlayer.Stop();
        }

        ClearRenderTexture();

        if (skipButton != null)
        {
            skipButton.SetActive(false);
        }

        if (videoPanel != null)
        {
            videoPanel.SetActive(false);
        }

        // Resume background music and ambience.
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetVideoPlaybackActive(false);
        }

        PerformAfterVideoAction();
    }

    private void ClearRenderTexture()
    {
        if (videoPlayer == null)
            return;

        if (videoPlayer.targetTexture == null)
            return;

        RenderTexture renderTexture = videoPlayer.targetTexture;
        RenderTexture previous = RenderTexture.active;

        RenderTexture.active = renderTexture;

        GL.Clear(
            true,
            true,
            Color.clear
        );

        RenderTexture.active = previous;
    }

    private void PerformAfterVideoAction()
    {
        switch (transitionType)
        {
            case TransitionType.DisableAndEnable:
                DisableAndEnableObjects();
                break;

            case TransitionType.LoadScene:
                LoadNextScene();
                break;
        }
    }

    private void DisableAndEnableObjects()
    {
        foreach (GameObject obj in gameObjectsToShow)
        {
            if (obj != null)
            {
                obj.SetActive(true);
            }
        }

        foreach (GameObject obj in gameObjectsToHide)
        {
            if (obj != null)
            {
                obj.SetActive(false);
            }
        }
    }

    private void LoadNextScene()
    {
        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogWarning(
                "VideoController: Next Scene Name is empty."
            );
            return;
        }

        SceneManager.LoadScene(nextSceneName);
    }
}
