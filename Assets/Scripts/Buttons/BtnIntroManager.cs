
using UnityEngine;
using UnityEngine.Playables;

public class BtnIntroManager : MonoBehaviour
{
    [Header("Timeline")]
    [SerializeField] private PlayableDirector timeline;

    [Header("Continue Button")]
    [SerializeField] private GameObject continueBtn;

    private void Start()
    {
        // Hide button initially
        continueBtn.SetActive(false);

        // Listen for Timeline completion
        if (timeline != null)
        {
            timeline.stopped += OnTimelineFinished;
        }
    }

    private void OnDestroy()
    {
        if (timeline != null)
        {
            timeline.stopped -= OnTimelineFinished;
        }
    }

    private void OnTimelineFinished(PlayableDirector director)
    {
        if (director == timeline)
        {
            continueBtn.SetActive(true);
        }
    }
}
