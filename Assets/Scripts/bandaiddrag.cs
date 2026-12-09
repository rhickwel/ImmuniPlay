using UnityEngine;
using UnityEngine.EventSystems;

public class BandAidDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    //====================================================
    // REFERENCES
    //====================================================

    private RectTransform bandAidRect;
    private CanvasGroup bandAidCanvasGroup;
    private Canvas parentCanvas;

    [Tooltip("The dot/target on the arm you drag the band-aid to.")]
    [SerializeField] private RectTransform target;

    [Tooltip("How close (in UI pixels) the band-aid needs to get to the target to count as a hit.")]
    [SerializeField] private float targetProximity = 100f;

    [Tooltip("Multiplier on drag movement. 1 = matches finger/mouse movement.")]
    [SerializeField] private float dragSensitivity = 1f;

    [Header("What happens when the band-aid lands on target")]

    [Tooltip("Hide the target dot once the band-aid is applied.")]
    [SerializeField] private bool hideTargetOnApply = true;

    [Tooltip("The static band-aid image that appears on the baby.")]
    [SerializeField] private GameObject appliedBandAidVisual;

    [Tooltip("Hide the draggable band-aid itself once applied.")]
    [SerializeField] private bool hideDraggableOnApply = true;

    [Header("Before Scene Transition")]

    [Tooltip("GameObjects to activate before loading the next scene.")]
    [SerializeField] private GameObject[] objectsToShow;

    [Tooltip("GameObjects to deactivate before loading the next scene.")]
    [SerializeField] private GameObject[] objectsToHide;

    [Header("Next Scene")]

    [Tooltip("The GameObject in your scene that handles fading/scene transitions.")]
    [SerializeField] private GameObject fadeManager;

    [Tooltip("The name of the scene to load once the band-aid is applied.")]
    [SerializeField] private string nextScene;


    //====================================================
    // IDLE ANIMATION
    // Same pulse animation as MiniGame2Controller
    //====================================================

    [Header("Band-Aid Idle Animation")]

    [SerializeField] private float pulseAmount = 0.06f;
    [SerializeField] private float pulseSpeed = 4f;

    private Vector3 originalScale;


    //====================================================
    // STATE
    //====================================================

    private Vector2 originalAnchoredPosition;

    private bool isDragging = false;
    private bool completed = false;


    //====================================================
    // START
    //====================================================

    void Start()
    {
        bandAidRect = GetComponent<RectTransform>();
        bandAidCanvasGroup = GetComponent<CanvasGroup>();
        parentCanvas = GetComponentInParent<Canvas>();

        if (bandAidCanvasGroup == null)
        {
            bandAidCanvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        originalAnchoredPosition = bandAidRect.anchoredPosition;
        originalScale = bandAidRect.localScale;

        if (appliedBandAidVisual != null)
        {
            appliedBandAidVisual.SetActive(false);
        }

        completed = false;
        isDragging = false;
    }


    //====================================================
    // UPDATE - IDLE ANIMATION
    //====================================================

    void Update()
    {
        AnimateIdle();
    }

    private void AnimateIdle()
    {
        // Stop animation while dragging or after applying.
        if (isDragging || completed)
            return;

        if (pulseAmount <= 0f)
            return;

        float pulse =
            1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;

        bandAidRect.localScale = originalScale * pulse;
    }


    //====================================================
    // DRAG
    //====================================================

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (completed)
            return;

        isDragging = true;

        // Stop idle animation and restore original size.
        bandAidRect.localScale = originalScale;

        bandAidCanvasGroup.alpha = 0.85f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (completed || !isDragging)
            return;

        // Convert raw screen pixels into canvas units.
        float scaleFactor =
            (parentCanvas != null) ? parentCanvas.scaleFactor : 1f;

        if (scaleFactor <= 0f)
            scaleFactor = 1f;

        bandAidRect.anchoredPosition +=
            (eventData.delta / scaleFactor) * dragSensitivity;

        if (target != null)
        {
            float distanceToTarget =
                Vector3.Distance(
                    bandAidRect.position,
                    target.position
                );

            if (distanceToTarget < targetProximity)
            {
                ApplyBandAid();
            }
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;

        if (!completed)
        {
            bandAidCanvasGroup.alpha = 1f;

            // Restore original scale so idle animation resumes.
            bandAidRect.localScale = originalScale;

            SnapBackToStart();
        }
    }


    //====================================================
    // APPLY BAND-AID
    //====================================================

    void ApplyBandAid()
    {
        if (completed)
            return;

        completed = true;
        isDragging = false;

        bandAidCanvasGroup.alpha = 1f;

        // Restore original scale before snapping.
        bandAidRect.localScale = originalScale;

        // Snap exactly onto the target.
        bandAidRect.position = target.position;

        if (hideDraggableOnApply)
        {
            gameObject.SetActive(false);
        }

        if (hideTargetOnApply && target != null)
        {
            target.gameObject.SetActive(false);
        }

        if (appliedBandAidVisual != null)
        {
            appliedBandAidVisual.SetActive(true);
        }

        Debug.Log("Band-aid applied!");

        // Apply GameObject visibility changes before scene transition.
        ApplyBeforeSceneTransition();

        // Trigger scene transition.
        if (fadeManager != null)
        {
            fadeManager.SendMessage(
                "FadeToScene",
                nextScene,
                SendMessageOptions.DontRequireReceiver
            );
        }
    }


    //====================================================
    // SHOW / HIDE BEFORE SCENE TRANSITION
    //====================================================

    private void ApplyBeforeSceneTransition()
    {
        // Activate assigned GameObjects.
        if (objectsToShow != null)
        {
            foreach (GameObject obj in objectsToShow)
            {
                if (obj != null)
                {
                    obj.SetActive(true);
                }
            }
        }

        // Deactivate assigned GameObjects.
        if (objectsToHide != null)
        {
            foreach (GameObject obj in objectsToHide)
            {
                if (obj != null)
                {
                    obj.SetActive(false);
                }
            }
        }
    }


    //====================================================
    // RESET (MISSED DRAG)
    //====================================================

    void SnapBackToStart()
    {
        bandAidRect.anchoredPosition = originalAnchoredPosition;
    }


    //====================================================
    // PUBLIC RESET
    //====================================================

    public void ResetBandAid()
    {
        completed = false;
        isDragging = false;

        gameObject.SetActive(true);

        bandAidCanvasGroup.alpha = 1f;
        bandAidCanvasGroup.blocksRaycasts = true;

        bandAidRect.anchoredPosition = originalAnchoredPosition;
        bandAidRect.localScale = originalScale;

        if (target != null)
        {
            target.gameObject.SetActive(true);
        }

        if (appliedBandAidVisual != null)
        {
            appliedBandAidVisual.SetActive(false);
        }
    }
}