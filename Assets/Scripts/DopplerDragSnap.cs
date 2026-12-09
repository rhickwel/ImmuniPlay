
using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class DopplerDragSnap : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    [Header("Setup")]
    public RectTransform targetArea;
    public TargetSpawner targetSpawner;

    [Tooltip("Small child Image used as the contact indicator.")]
    public RectTransform indicatorImage;

    public GameObject sceneParentToEnable;
    public GameObject dragParentToDisable;

    // =====================================================
    // WHILE DRAGGING
    // =====================================================

    [Header("WHILE DRAGGING - SHOW")]
    [Tooltip("GameObjects to activate while dragging.")]
    public GameObject[] gameObjectsToShowWhileDragging;

    [Header("WHILE DRAGGING - HIDE")]
    [Tooltip("GameObjects to deactivate while dragging.")]
    public GameObject[] gameObjectsToHideWhileDragging;

    // =====================================================
    // BEHAVIOR
    // =====================================================

    [Header("Behavior")]
    public bool lockAfterSnap = true;
    public bool returnToStartOnMiss = true;
    public float returnSpeed = 15f;

    [Header("Snap Delay")]
    [Min(0f)]
    public float proceedDelay = 1f;

    public UnityEngine.Events.UnityEvent onSnapped;

    private RectTransform rect;
    private Canvas canvas;
    private Vector2 startPos;
    private Vector2 animTarget;

    private bool snapped;
    private bool animating;

    void Start()
    {
        rect = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();

        startPos = rect.anchoredPosition;

        if (indicatorImage == null)
        {
            Transform found = transform.Find("Image");

            if (found != null)
                indicatorImage = found as RectTransform;
        }

        if (indicatorImage == null)
            Debug.LogError("DopplerDragSnap: Assign Indicator Image.", this);

        if (targetArea == null)
            Debug.LogError("DopplerDragSnap: Assign Target Area.", this);
    }

    void Update()
    {
        if (!animating)
            return;

        rect.anchoredPosition = Vector2.Lerp(
            rect.anchoredPosition,
            animTarget,
            Time.deltaTime * returnSpeed
        );

        if (Vector2.Distance(rect.anchoredPosition, animTarget) < 2f)
        {
            rect.anchoredPosition = animTarget;
            animating = false;

            // Restore objects after returning to the original position.
            if (!snapped)
                SetDraggingObjects(false);
        }
    }

    // =====================================================
    // BEGIN DRAG
    // =====================================================

    public void OnBeginDrag(PointerEventData data)
    {
        if (snapped && lockAfterSnap)
            return;

        animating = false;

        // Show and hide assigned objects while dragging.
        SetDraggingObjects(true);
    }

    // =====================================================
    // DRAG
    // =====================================================

    public void OnDrag(PointerEventData data)
    {
        if (snapped || canvas == null)
            return;

        rect.anchoredPosition += data.delta / canvas.scaleFactor;

        // Check for target contact continuously.
        if (indicatorImage != null &&
            targetArea != null &&
            IndicatorTouchesTarget())
        {
            Snap();
        }
    }

    // =====================================================
    // END DRAG
    // =====================================================

    public void OnEndDrag(PointerEventData data)
    {
        if (snapped)
            return;

        if (returnToStartOnMiss)
        {
            animTarget = startPos;
            animating = true;
        }
        else
        {
            // Restore objects if the player releases without snapping.
            SetDraggingObjects(false);
        }
    }

    // =====================================================
    // DRAGGING OBJECT TRANSITION
    // =====================================================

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

    // =====================================================
    // TARGET DETECTION
    // =====================================================

    private bool IndicatorTouchesTarget()
    {
        Rect indicatorRect = GetScreenRect(indicatorImage);
        Rect targetRect = GetScreenRect(targetArea);

        return indicatorRect.Overlaps(targetRect, true);
    }

    private Rect GetScreenRect(RectTransform rt)
    {
        Vector3[] corners = new Vector3[4];
        rt.GetWorldCorners(corners);

        Camera cam = GetCanvasCamera(rt);

        Vector2 a = RectTransformUtility.WorldToScreenPoint(
            cam, corners[0]);

        Vector2 b = RectTransformUtility.WorldToScreenPoint(
            cam, corners[2]);

        return Rect.MinMaxRect(
            Mathf.Min(a.x, b.x),
            Mathf.Min(a.y, b.y),
            Mathf.Max(a.x, b.x),
            Mathf.Max(a.y, b.y)
        );
    }

    private Camera GetCanvasCamera(RectTransform rt)
    {
        Canvas parentCanvas = rt.GetComponentInParent<Canvas>();

        if (parentCanvas == null ||
            parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
            return null;

        return parentCanvas.worldCamera;
    }

    // =====================================================
    // SNAP
    // =====================================================

    private void Snap()
    {
        if (snapped)
            return;

        snapped = true;
        animating = false;

        // Align the indicator with the target.
        rect.position += targetArea.position - indicatorImage.position;

        // Keep the while-dragging visibility state.
        // Do not restore the objects after a successful snap.

        Debug.Log("Doppler snapped! Waiting before proceeding.");

        StartCoroutine(ProceedAfterSnap());
    }

    // =====================================================
    // PROCEED AFTER DELAY
    // =====================================================

    private IEnumerator ProceedAfterSnap()
    {
        yield return new WaitForSeconds(proceedDelay);

        if (dragParentToDisable != null)
            dragParentToDisable.SetActive(false);

        if (sceneParentToEnable != null)
            sceneParentToEnable.SetActive(true);

        if (targetSpawner != null)
            targetSpawner.RevealTarget();

        onSnapped?.Invoke();

        Debug.Log("Doppler sequence completed!");
    }

    // =====================================================
    // RESET
    // =====================================================

    public void ResetDrag()
    {
        StopAllCoroutines();

        snapped = false;
        animating = false;

        rect.anchoredPosition = startPos;

        SetDraggingObjects(false);
    }
}
