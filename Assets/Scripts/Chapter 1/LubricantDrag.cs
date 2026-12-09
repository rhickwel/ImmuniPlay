
using UnityEngine;
using UnityEngine.EventSystems;

public class LubricantDrag : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    // =========================================================
    // TARGETS
    // =========================================================

    [Header("Targets")]
    public DopplerTarget[] targets;

    // =========================================================
    // SETTINGS
    // =========================================================

    [Header("Settings")]
    public float requiredOverlap = 0.1f;

    // =========================================================
    // WHILE DRAGGING
    // =========================================================

    [Header("WHILE DRAGGING - SHOW")]
    [Tooltip("GameObjects to activate while dragging.")]
    public GameObject[] gameObjectsToShowWhileDragging;

    [Header("WHILE DRAGGING - HIDE")]
    [Tooltip("GameObjects to deactivate while dragging.")]
    public GameObject[] gameObjectsToHideWhileDragging;

    // =========================================================
    // LUBRICANT SOUND
    // =========================================================

    [Header("Lubricant SFX")]
    [Tooltip("Sound played when lubricant is successfully applied.")]
    public AudioClip lubricantApplySound;

    [Range(0f, 1f)]
    public float lubricantApplyVolume = 1f;

    // =========================================================
    // INTERNAL
    // =========================================================

    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;

    private Vector2 originalPosition;

    private bool isDragging = false;
    private bool completed = false;

    // =========================================================
    // AWAKE
    // =========================================================

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        if (rectTransform != null)
            originalPosition = rectTransform.anchoredPosition;
    }

    // =========================================================
    // BEGIN DRAG
    // =========================================================

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (completed)
            return;

        isDragging = true;

        canvasGroup.blocksRaycasts = false;

        // Apply Show/Hide arrays.
        SetDraggingObjects(true);

        Debug.Log("Started dragging lubricant.");
    }

    // =========================================================
    // DRAG
    // =========================================================

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging || completed)
            return;

        MoveLubricant(eventData);

        CheckTargets();
    }

    // =========================================================
    // END DRAG
    // =========================================================

    public void OnEndDrag(PointerEventData eventData)
    {
        if (completed)
            return;

        isDragging = false;

        canvasGroup.blocksRaycasts = true;

        // Final target check.
        CheckTargets();

        // Return lubricant to its original position.
        rectTransform.anchoredPosition = originalPosition;

        // Restore original Show/Hide state.
        SetDraggingObjects(false);

        Debug.Log("Lubricant returned to original position.");
    }

    // =========================================================
    // MOVE LUBRICANT
    // =========================================================

    private void MoveLubricant(PointerEventData eventData)
    {
        if (canvas == null)
            return;

        RectTransform parentRect =
            rectTransform.parent as RectTransform;

        if (parentRect == null)
            return;

        Vector2 localPoint;

        Camera eventCamera =
            canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : canvas.worldCamera;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            eventData.position,
            eventCamera,
            out localPoint))
        {
            rectTransform.anchoredPosition = localPoint;
        }
    }

    // =========================================================
    // DRAGGING OBJECT TRANSITION
    // =========================================================

    private void SetDraggingObjects(bool dragging)
    {
        // Objects that should appear while dragging.
        if (gameObjectsToShowWhileDragging != null)
        {
            foreach (GameObject obj in gameObjectsToShowWhileDragging)
            {
                if (obj != null)
                    obj.SetActive(dragging);
            }
        }

        // Objects that should disappear while dragging.
        if (gameObjectsToHideWhileDragging != null)
        {
            foreach (GameObject obj in gameObjectsToHideWhileDragging)
            {
                if (obj != null)
                    obj.SetActive(!dragging);
            }
        }
    }

    // =========================================================
    // CHECK TARGETS
    // =========================================================

    private void CheckTargets()
    {
        if (targets == null)
            return;

        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] == null)
                continue;

            if (targets[i].TryApplyLubricant(rectTransform))
            {
                // Lubricant successfully applied.
                PlayLubricantApplySound();

                Debug.Log(
                    "Target " +
                    (i + 1) +
                    " completed."
                );
            }
        }

        CheckCompletion();
    }

    // =========================================================
    // PLAY LUBRICANT SFX
    // =========================================================

    private void PlayLubricantApplySound()
    {
        if (lubricantApplySound != null &&
            AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(
                lubricantApplySound,
                lubricantApplyVolume
            );
        }
    }

    // =========================================================
    // CHECK COMPLETION
    // =========================================================

    private void CheckCompletion()
    {
        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] == null)
                continue;

            if (!targets[i].IsCompleted())
                return;
        }

        completed = true;
        isDragging = false;

        canvasGroup.blocksRaycasts = true;

        Debug.Log("ALL DOPPLER TARGETS COMPLETED!");

        if (DopplerMiniGameManager.Instance != null)
        {
            DopplerMiniGameManager.Instance.CompleteMiniGame();
        }
    }

    // =========================================================
    // RESET
    // =========================================================

    public void ResetDrag()
    {
        completed = false;
        isDragging = false;

        rectTransform.anchoredPosition = originalPosition;

        canvasGroup.blocksRaycasts = true;

        SetDraggingObjects(false);
    }
}
