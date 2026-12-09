
using UnityEngine;

/// <summary>
/// Attach this component to the Settings panel GameObject.
/// Video stays paused for as long as this GameObject is active/enabled.
/// </summary>
public class VideoPauseWhileEnabled : MonoBehaviour
{
    private VideoController videoController;

    private void OnEnable()
    {
        PauseVideo();
    }

    private void Start()
    {
        // Also handle cases where the panel was already active before
        // VideoController finished initializing.
        if (isActiveAndEnabled)
            PauseVideo();
    }

    private void OnDisable()
    {
        ResumeVideo();
    }

    private void PauseVideo()
    {
        if (videoController == null)
        {
            videoController =
                Object.FindFirstObjectByType<VideoController>();
        }

        if (videoController != null)
            videoController.PauseVideoForSideMenu();
    }

    private void ResumeVideo()
    {
        if (videoController == null)
        {
            videoController =
                Object.FindFirstObjectByType<VideoController>();
        }

        if (videoController != null)
            videoController.ResumeVideoAfterSideMenu();
    }
}
