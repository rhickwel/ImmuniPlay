
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource ambienceSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource dialogueSource;
    [SerializeField] private AudioSource videoSource;

    private const string MUSIC_VOLUME_KEY = "MusicVolume";
    private const string SFX_VOLUME_KEY = "SFXVolume";
    private const string VIDEO_VOLUME_KEY = "VideoVolume";
    private const string DIALOGUE_VOLUME_KEY = "DialogueVolume";

    // Independent pause reasons
    private bool sideMenuPauseRequested;
    private bool settingsPauseRequested;

    // Video playback control
    private bool videoPlaybackActive;
    private bool musicWasPlayingBeforeVideo;
    private bool ambienceWasPlayingBeforeVideo;

    public AudioSource VideoSource => videoSource;
    public bool IsVideoPlaybackActive => videoPlaybackActive;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SetupAudioSource(musicSource);
        SetupAudioSource(ambienceSource);
        SetupAudioSource(sfxSource);
        SetupAudioSource(dialogueSource);
        SetupAudioSource(videoSource);

        LoadSavedVolumes();

        Debug.Log("[AudioManager] Created. ID: " + GetInstanceID());
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Debug.Log("[AudioManager] Destroyed. ID: " + GetInstanceID());
            Instance = null;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Reset temporary pause states after scene loading.
        sideMenuPauseRequested = false;
        settingsPauseRequested = false;

        // Make sure global audio is unpaused.
        UpdateGlobalAudioPause();

        Debug.Log(
            "[AudioManager] Scene loaded: " + scene.name +
            " | AudioListener paused: " + AudioListener.pause +
            " | Music playing: " +
            (musicSource != null && musicSource.isPlaying) +
            " | Music time: " +
            (musicSource != null ? musicSource.time : 0f)
        );

        LoadSavedVolumes();
    }

    private void SetupAudioSource(AudioSource source)
    {
        if (source == null)
            return;

        source.playOnAwake = false;
        source.spatialBlend = 0f;
    }

    // =====================================================
    // LOAD SAVED VOLUMES
    // =====================================================

    private void LoadSavedVolumes()
    {
        float musicVolume =
            PlayerPrefs.GetFloat(MUSIC_VOLUME_KEY, 1f);

        float sfxVolume =
            PlayerPrefs.GetFloat(SFX_VOLUME_KEY, 1f);

        float videoVolume =
            PlayerPrefs.GetFloat(VIDEO_VOLUME_KEY, 1f);

        float dialogueVolume =
            PlayerPrefs.GetFloat(DIALOGUE_VOLUME_KEY, 1f);

        SetMusicVolume(musicVolume);
        SetSFXVolume(sfxVolume);
        SetVideoVolume(videoVolume);
        SetDialogueVolume(dialogueVolume);

        Debug.Log(
            "[AudioManager] Loaded saved volumes: " +
            $"Music/Ambience={musicVolume}, " +
            $"SFX={sfxVolume}, " +
            $"Video={videoVolume}, " +
            $"Dialogue={dialogueVolume}"
        );
    }

    // =====================================================
    // MUSIC
    // =====================================================

    public void PlayMusic(AudioClip clip, bool loop = true)
    {
        if (clip == null || musicSource == null)
            return;

        if (videoPlaybackActive)
        {
            musicSource.Stop();
            musicSource.clip = clip;
            musicSource.loop = loop;

            musicWasPlayingBeforeVideo = true;

            Debug.Log(
                "[AudioManager] Music queued until video ends: " +
                clip.name
            );

            return;
        }

        if (musicSource.clip == clip)
        {
            musicSource.loop = loop;

            if (musicSource.isPlaying)
            {
                Debug.Log(
                    "[AudioManager] Same music is already playing: " +
                    clip.name
                );

                return;
            }

            if (musicSource.time > 0f)
            {
                musicSource.UnPause();

                Debug.Log(
                    "[AudioManager] Resuming paused music: " +
                    clip.name +
                    " | Time: " + musicSource.time
                );

                return;
            }
        }

        Debug.Log("[AudioManager] Starting new music: " + clip.name);

        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.Play();
    }

    public void StopMusic()
    {
        if (musicSource == null)
            return;

        musicSource.Stop();
        musicWasPlayingBeforeVideo = false;

        Debug.Log("[AudioManager] Music stopped.");
    }

    public void PauseMusic()
    {
        if (musicSource == null)
            return;

        musicSource.Pause();
    }

    public void ResumeMusic()
    {
        if (musicSource == null || videoPlaybackActive)
            return;

        musicSource.UnPause();
    }

    // =====================================================
    // VIDEO PLAYBACK AUDIO CONTROL
    // =====================================================

    public void SetVideoPlaybackActive(bool isActive)
    {
        if (videoPlaybackActive == isActive)
            return;

        videoPlaybackActive = isActive;

        if (isActive)
        {
            musicWasPlayingBeforeVideo =
                musicSource != null && musicSource.isPlaying;

            ambienceWasPlayingBeforeVideo =
                ambienceSource != null && ambienceSource.isPlaying;

            if (musicWasPlayingBeforeVideo)
                musicSource.Pause();

            if (ambienceWasPlayingBeforeVideo)
                ambienceSource.Pause();

            Debug.Log(
                "[AudioManager] Video started. Background audio paused."
            );
        }
        else
        {
            if (musicWasPlayingBeforeVideo && musicSource != null)
            {
                if (musicSource.clip != null)
                {
                    if (musicSource.time > 0f)
                        musicSource.UnPause();
                    else
                        musicSource.Play();
                }
            }

            if (ambienceWasPlayingBeforeVideo && ambienceSource != null)
            {
                if (ambienceSource.clip != null)
                {
                    if (ambienceSource.time > 0f)
                        ambienceSource.UnPause();
                    else
                        ambienceSource.Play();
                }
            }

            musicWasPlayingBeforeVideo = false;
            ambienceWasPlayingBeforeVideo = false;

            Debug.Log(
                "[AudioManager] Video ended. Background audio resumed."
            );
        }
    }

    // =====================================================
    // AMBIENCE
    // =====================================================

    public void PlayAmbience(AudioClip clip, bool loop = true)
    {
        Debug.Log("[AudioManager] PlayAmbience called.");

        if (clip == null)
        {
            Debug.LogError("[AudioManager] Ambience AudioClip is NULL!");
            return;
        }

        if (ambienceSource == null)
        {
            Debug.LogError(
                "[AudioManager] Ambience Source is NOT assigned!"
            );
            return;
        }

        if (!ambienceSource.enabled ||
            !ambienceSource.gameObject.activeInHierarchy)
        {
            Debug.LogError(
                "[AudioManager] Ambience AudioSource is disabled!"
            );
            return;
        }

        if (videoPlaybackActive)
        {
            if (ambienceSource.clip != clip)
            {
                ambienceSource.Stop();
                ambienceSource.clip = clip;
                ambienceSource.loop = loop;
                ambienceSource.spatialBlend = 0f;
            }
            else
            {
                ambienceSource.loop = loop;
            }

            ambienceWasPlayingBeforeVideo = true;

            Debug.Log(
                "[AudioManager] Ambience request stored until video ends."
            );

            return;
        }

        if (ambienceSource.clip == clip)
        {
            ambienceSource.loop = loop;

            if (ambienceSource.isPlaying)
            {
                Debug.Log(
                    "[AudioManager] Same ambience is already playing: " +
                    clip.name
                );

                return;
            }

            if (ambienceSource.time > 0f)
            {
                ambienceSource.UnPause();

                Debug.Log(
                    "[AudioManager] Resuming paused ambience: " +
                    clip.name
                );

                return;
            }
        }

        ambienceSource.Stop();

        ambienceSource.clip = clip;
        ambienceSource.loop = loop;
        ambienceSource.spatialBlend = 0f;

        ambienceSource.Play();

        Debug.Log(
            "[AudioManager] Ambience started: " + clip.name
        );
    }

    public void StopAmbience()
    {
        if (ambienceSource == null)
            return;

        ambienceSource.Stop();
        ambienceWasPlayingBeforeVideo = false;

        Debug.Log("[AudioManager] Ambience stopped.");
    }

    public void PauseAmbience()
    {
        if (ambienceSource == null)
            return;

        ambienceSource.Pause();
    }

    public void ResumeAmbience()
    {
        if (ambienceSource == null || videoPlaybackActive)
            return;

        ambienceSource.UnPause();
    }

    // =====================================================
    // SFX
    // =====================================================

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSource == null)
            return;

        sfxSource.PlayOneShot(clip);
    }

    public void PlaySFX(AudioClip clip, float volume)
    {
        if (clip == null || sfxSource == null)
            return;

        sfxSource.PlayOneShot(clip, volume);
    }

    // =====================================================
    // DIALOGUE
    // =====================================================

    public void PlayDialogue(AudioClip clip)
    {
        if (clip == null || dialogueSource == null)
            return;

        dialogueSource.PlayOneShot(clip);
    }

    public void PlayDialogue(AudioClip clip, float volume)
    {
        if (clip == null || dialogueSource == null)
            return;

        dialogueSource.PlayOneShot(clip, volume);
    }

    public void StopDialogue()
    {
        if (dialogueSource == null)
            return;

        dialogueSource.Stop();
    }

    // =====================================================
    // VOLUME CONTROLS
    // =====================================================

    // Music slider controls BOTH music and ambience.
    public void SetMusicVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);

        if (musicSource != null)
            musicSource.volume = volume;

        if (ambienceSource != null)
            ambienceSource.volume = volume;
    }

    public void SetSFXVolume(float volume)
    {
        if (sfxSource != null)
            sfxSource.volume = Mathf.Clamp01(volume);
    }

    public void SetVideoVolume(float volume)
    {
        if (videoSource != null)
            videoSource.volume = Mathf.Clamp01(volume);
    }

    public void SetDialogueVolume(float volume)
    {
        if (dialogueSource != null)
            dialogueSource.volume = Mathf.Clamp01(volume);
    }

    // =====================================================
    // GLOBAL AUDIO PAUSE / STOP
    // =====================================================

    public void SetSideMenuAudioPaused(bool paused)
    {
        sideMenuPauseRequested = paused;
        UpdateGlobalAudioPause();
    }

    public void SetSettingsAudioPaused(bool paused)
    {
        settingsPauseRequested = paused;
        UpdateGlobalAudioPause();
    }

    private void UpdateGlobalAudioPause()
    {
        AudioListener.pause =
            sideMenuPauseRequested || settingsPauseRequested;
    }

    public void PauseAllSounds()
    {
        AudioListener.pause = true;
    }

    public void ResumeAllSounds()
    {
        UpdateGlobalAudioPause();
    }

    public void StopAllSounds()
    {
        sideMenuPauseRequested = false;
        settingsPauseRequested = false;

        AudioListener.pause = false;

        videoPlaybackActive = false;
        musicWasPlayingBeforeVideo = false;
        ambienceWasPlayingBeforeVideo = false;

        if (musicSource != null)
            musicSource.Stop();

        if (ambienceSource != null)
            ambienceSource.Stop();

        if (sfxSource != null)
            sfxSource.Stop();

        if (videoSource != null)
            videoSource.Stop();

        if (dialogueSource != null)
            dialogueSource.Stop();
    }
}
