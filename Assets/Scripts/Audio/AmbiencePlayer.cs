
using UnityEngine;

public class AmbiencePlayer : MonoBehaviour
{
    [Header("Ambience")]
    [SerializeField] private AudioClip ambience;

    [Header("Playback")]
    [SerializeField] private bool playOnStart = true;
    [SerializeField] private bool loop = true;

    [Tooltip("Delay before the ambience starts when the scene loads. Set to 0 for instant playback. The delay is only used for the initial play and does not affect looping.")]
    [SerializeField] private float startDelay = 0f;

    [Tooltip("Stops the currently playing ambience before this AmbiencePlayer starts its ambience.")]
    [SerializeField] private bool stopPreviousAmbience = false;

    private void Start()
    {
        if (playOnStart)
        {
            if (stopPreviousAmbience && AudioManager.Instance != null)
            {
                AudioManager.Instance.StopAmbience();
            }

            if (startDelay > 0f)
                Invoke(nameof(PlayAmbienceDelayed), startDelay);
            else
                PlayAmbience();
        }
    }

    private void PlayAmbienceDelayed()
    {
        PlayAmbience();
    }

    public void PlayAmbience()
    {
        if (ambience == null)
        {
            Debug.LogWarning("AmbiencePlayer: No ambience clip assigned.");
            return;
        }

        if (AudioManager.Instance == null)
        {
            Debug.LogWarning("AmbiencePlayer: AudioManager instance not found.");
            return;
        }

        AudioManager.Instance.PlayAmbience(ambience, loop);
    }

    public void StopAmbience()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopAmbience();
        }
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(PlayAmbienceDelayed));

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopAmbience();
        }
    }
}
