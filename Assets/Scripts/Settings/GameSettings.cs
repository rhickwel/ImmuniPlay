
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameSettings : MonoBehaviour
{
    [Header("Volume Sliders")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider videoSlider;
    [SerializeField] private Slider dialogueSlider;

    private const string MUSIC_VOLUME_KEY = "MusicVolume";
    private const string SFX_VOLUME_KEY = "SFXVolume";
    private const string VIDEO_VOLUME_KEY = "VideoVolume";
    private const string DIALOGUE_VOLUME_KEY = "DialogueVolume";

    [Header("Volume Labels")]
    [SerializeField] private TextMeshProUGUI musicLabel;
    [SerializeField] private TextMeshProUGUI sfxLabel;
    [SerializeField] private TextMeshProUGUI videoLabel;
    [SerializeField] private TextMeshProUGUI dialogueLabel;

    private void Start()
    {
        LoadSettings();
    }

    // ==========================================
    // MUSIC
    // ==========================================

    public void SetMusicVolume(float value)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicVolume(value);
        }

        PlayerPrefs.SetFloat(MUSIC_VOLUME_KEY, value);
        PlayerPrefs.Save();

        if (musicLabel != null)
            musicLabel.text = Mathf.RoundToInt(value * 100f) + "%";
    }

    // ==========================================
    // SFX
    // ==========================================

    public void SetSFXVolume(float value)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSFXVolume(value);
        }

        PlayerPrefs.SetFloat(SFX_VOLUME_KEY, value);
        PlayerPrefs.Save();

        if (sfxLabel != null)
            sfxLabel.text = Mathf.RoundToInt(value * 100f) + "%";
    }

    // ==========================================
    // VIDEO
    // ==========================================

   public void SetVideoVolume(float value)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetVideoVolume(value);
        }

        PlayerPrefs.SetFloat(VIDEO_VOLUME_KEY, value);
        PlayerPrefs.Save();

        if (videoLabel != null)
            videoLabel.text = Mathf.RoundToInt(value * 100f) + "%";
    }

    // ==========================================
    // DIALOGUE
    // ==========================================

    public void SetDialogueVolume(float value)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetDialogueVolume(value);
        }

        PlayerPrefs.SetFloat(DIALOGUE_VOLUME_KEY, value);
        PlayerPrefs.Save();

        if (dialogueLabel != null)
            dialogueLabel.text = Mathf.RoundToInt(value * 100f) + "%";
    }

    // ==========================================
    // LOAD SETTINGS
    // ==========================================

    private void LoadSettings()
    {
        float musicVolume = PlayerPrefs.GetFloat(MUSIC_VOLUME_KEY, 1f);
        float sfxVolume = PlayerPrefs.GetFloat(SFX_VOLUME_KEY, 1f);
        float videoVolume = PlayerPrefs.GetFloat(VIDEO_VOLUME_KEY, 1f);
        float dialogueVolume = PlayerPrefs.GetFloat(DIALOGUE_VOLUME_KEY, 1f);

        // Update sliders without triggering OnValueChanged.
        if (musicSlider != null)
            musicSlider.SetValueWithoutNotify(musicVolume);

        if (sfxSlider != null)
            sfxSlider.SetValueWithoutNotify(sfxVolume);

        if (videoSlider != null)
            videoSlider.SetValueWithoutNotify(videoVolume);

        if (dialogueSlider != null)
            dialogueSlider.SetValueWithoutNotify(dialogueVolume);

        if (musicLabel != null)
            musicLabel.text = Mathf.RoundToInt(musicVolume * 100f) + "%";

        if (sfxLabel != null)
            sfxLabel.text = Mathf.RoundToInt(sfxVolume * 100f) + "%";

        if (videoLabel != null)
            videoLabel.text = Mathf.RoundToInt(videoVolume * 100f) + "%";

        if (dialogueLabel != null)
            dialogueLabel.text = Mathf.RoundToInt(dialogueVolume * 100f) + "%";

        // Apply saved values to AudioManager.
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicVolume(musicVolume);
            AudioManager.Instance.SetSFXVolume(sfxVolume);
            AudioManager.Instance.SetVideoVolume(videoVolume);
            AudioManager.Instance.SetDialogueVolume(dialogueVolume);
        }
    }
}
