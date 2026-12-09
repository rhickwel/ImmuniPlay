
using UnityEngine;

public class AnimatorPauseManager : MonoBehaviour
{
    [Header("Excluded Animators")]
    [Tooltip("These Animators will continue playing while gameplay is paused.")]
    [SerializeField] private Animator[] excludedAnimators;

    private bool isPaused = false;
    private float previousTimeScale = 1f;

    private AnimatorUpdateMode[] originalUpdateModes;

    private void Awake()
    {
        StoreOriginalUpdateModes();
    }

    private void StoreOriginalUpdateModes()
    {
        if (excludedAnimators == null)
            return;

        originalUpdateModes = new AnimatorUpdateMode[excludedAnimators.Length];

        for (int i = 0; i < excludedAnimators.Length; i++)
        {
            if (excludedAnimators[i] != null)
            {
                originalUpdateModes[i] = excludedAnimators[i].updateMode;
            }
        }
    }

    // =============================================================
    // PAUSE ALL GAMEPLAY
    // =============================================================

    public void PauseAll()
    {
        if (isPaused)
            return;

        isPaused = true;

        previousTimeScale = Time.timeScale;

        // Allow excluded Animators to continue playing.
        if (excludedAnimators != null)
        {
            foreach (Animator animator in excludedAnimators)
            {
                if (animator != null)
                {
                    animator.updateMode = AnimatorUpdateMode.UnscaledTime;
                }
            }
        }

        // Pause normal gameplay.
        Time.timeScale = 0f;

        Debug.Log("[AnimatorPauseManager] Game paused.");
    }

    // =============================================================
    // RESUME ALL GAMEPLAY
    // =============================================================

    public void ResumeAll()
    {
        if (!isPaused)
            return;

        // Restore the original time scale.
        Time.timeScale = previousTimeScale;

        // Restore excluded Animators to their original settings.
        RestoreExcludedAnimators();

        isPaused = false;

        Debug.Log("[AnimatorPauseManager] Game resumed.");
    }

    // =============================================================
    // RESTORE EXCLUDED ANIMATORS
    // =============================================================

    private void RestoreExcludedAnimators()
    {
        if (excludedAnimators == null || originalUpdateModes == null)
            return;

        for (int i = 0; i < excludedAnimators.Length; i++)
        {
            if (excludedAnimators[i] != null)
            {
                excludedAnimators[i].updateMode = originalUpdateModes[i];
            }
        }
    }

    // =============================================================
    // SAFETY
    // =============================================================

    private void OnDisable()
    {
        RestoreTimeScale();
    }

    private void OnDestroy()
    {
        RestoreTimeScale();
    }

    private void RestoreTimeScale()
    {
        if (!isPaused)
            return;

        Time.timeScale = previousTimeScale;

        RestoreExcludedAnimators();

        isPaused = false;
    }
}
