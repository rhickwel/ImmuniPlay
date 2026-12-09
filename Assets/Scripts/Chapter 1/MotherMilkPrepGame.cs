
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class MotherMilkPrepGame : MonoBehaviour
{
    [System.Serializable]
    public class SpoonData
    {
        public GameObject spoonObject;

        [HideInInspector] public RectTransform rectTransform;
        [HideInInspector] public CanvasGroup canvasGroup;

        [HideInInspector] public Transform originalParent;
        [HideInInspector] public Vector2 originalPosition;
        [HideInInspector] public int originalSiblingIndex;
        [HideInInspector] public Vector3 originalScale;
        [HideInInspector] public Quaternion originalRotation;
    }

    // =====================================================
    // SPOONS
    // =====================================================

    [Header("SPOONS")]
    [SerializeField] private SpoonData spoon1 = new SpoonData();
    [SerializeField] private SpoonData spoon2 = new SpoonData();

    // =====================================================
    // SPOON 1 - WHILE DRAGGING
    // =====================================================

    [Header("SPOON 1 - WHILE DRAGGING - SHOW")]
    [Tooltip("GameObjects to activate while Spoon 1 is being dragged.")]
    [SerializeField] private GameObject[] spoon1ObjectsToShowWhileDragging;

    [Header("SPOON 1 - WHILE DRAGGING - HIDE")]
    [Tooltip("GameObjects to deactivate while Spoon 1 is being dragged.")]
    [SerializeField] private GameObject[] spoon1ObjectsToHideWhileDragging;

    // =====================================================
    // SPOON 2 - WHILE DRAGGING
    // =====================================================

    [Header("SPOON 2 - WHILE DRAGGING - SHOW")]
    [Tooltip("GameObjects to activate while Spoon 2 is being dragged.")]
    [SerializeField] private GameObject[] spoon2ObjectsToShowWhileDragging;

    [Header("SPOON 2 - WHILE DRAGGING - HIDE")]
    [Tooltip("GameObjects to deactivate while Spoon 2 is being dragged.")]
    [SerializeField] private GameObject[] spoon2ObjectsToHideWhileDragging;

    // =====================================================
    // DROP TARGETS
    // =====================================================

    [Header("DROP TARGETS")]
    [SerializeField] private GameObject milkCartonTarget;
    [SerializeField] private GameObject cupTarget;

    // =====================================================
    // AUDIO
    // =====================================================

    [Header("AUDIO - DROP TARGETS")]
    [SerializeField] private AudioClip milkCartonSFX;
    [SerializeField] private AudioClip cupSFX;

    // =====================================================
    // GLASS CUPS
    // =====================================================

    [Header("GLASS CUPS")]
    [Tooltip("Assign Glass Cup 1, 2, 3, and 4 in order.")]
    [SerializeField] private GameObject[] glassCups;

    // =====================================================
    // COMPLETION
    // =====================================================

    [Header("COMPLETION")]
    [Tooltip("Time to wait after the final glass cup appears.")]
    [Min(0f)]
    [SerializeField] private float completionDuration = 2f;

    [Header("AFTER DONE - SHOW")]
    [SerializeField] private GameObject[] gameObjectsToShowAfterDone;

    [Header("AFTER DONE - HIDE")]
    [SerializeField] private GameObject[] gameObjectsToHideAfterDone;

    // =====================================================
    // VARIABLES
    // =====================================================

    private int current = 0;

    private bool feedingCompleted;
    private bool isDragging;

    private SpoonData activeSpoon;
    private bool activeSpoonIsFirst;

    private Vector2 pointerOffset;

    private Canvas parentCanvas;
    private RectTransform dragParent;

    // =====================================================
    // START
    // =====================================================

    private void Start()
    {
        if (glassCups == null || glassCups.Length == 0)
        {
            Debug.LogError(
                "[MotherMilkPrepGame] No glass cups assigned."
            );

            enabled = false;
            return;
        }

        if (milkCartonTarget == null || cupTarget == null)
        {
            Debug.LogError(
                "[MotherMilkPrepGame] Drop targets are not assigned."
            );

            enabled = false;
            return;
        }

        if (spoon1.spoonObject == null || spoon2.spoonObject == null)
        {
            Debug.LogError(
                "[MotherMilkPrepGame] Please assign both spoons."
            );

            enabled = false;
            return;
        }

        InitializeSpoon(spoon1);
        InitializeSpoon(spoon2);

        if (spoon1.rectTransform == null ||
            spoon2.rectTransform == null)
        {
            enabled = false;
            return;
        }

        // Automatically find the Canvas.
        parentCanvas =
            spoon1.spoonObject.GetComponentInParent<Canvas>();

        if (parentCanvas == null)
        {
            Debug.LogError(
                "[MotherMilkPrepGame] Could not find the Canvas."
            );

            enabled = false;
            return;
        }

        dragParent = parentCanvas.transform as RectTransform;

        if (dragParent == null)
        {
            Debug.LogError(
                "[MotherMilkPrepGame] Canvas RectTransform not found."
            );

            enabled = false;
            return;
        }

        // Initial spoon visibility.
        spoon1.spoonObject.SetActive(true);
        spoon2.spoonObject.SetActive(false);

        // Only show Glass Cup 1.
        for (int i = 0; i < glassCups.Length; i++)
        {
            if (glassCups[i] != null)
                glassCups[i].SetActive(i == 0);
        }

        // Initialize visual instruction states.
        SetDraggingObjects(spoon1, false);
        SetDraggingObjects(spoon2, false);

        Debug.Log(
            "[MotherMilkPrepGame] Milk preparation initialized."
        );
    }

    // =====================================================
    // INITIALIZE SPOONS
    // =====================================================

    private void InitializeSpoon(SpoonData spoon)
    {
        spoon.rectTransform =
            spoon.spoonObject.GetComponent<RectTransform>();

        if (spoon.rectTransform == null)
        {
            Debug.LogError(
                "[MotherMilkPrepGame] Spoon must have a RectTransform."
            );

            return;
        }

        spoon.canvasGroup =
            spoon.spoonObject.GetComponent<CanvasGroup>();

        if (spoon.canvasGroup == null)
        {
            spoon.canvasGroup =
                spoon.spoonObject.AddComponent<CanvasGroup>();
        }

        SaveSpoonPosition(spoon);

        SpoonDragHandler handler =
            spoon.spoonObject.GetComponent<SpoonDragHandler>();

        if (handler == null)
        {
            handler =
                spoon.spoonObject.AddComponent<SpoonDragHandler>();
        }

        handler.Initialize(this, spoon);
    }

    private void SaveSpoonPosition(SpoonData spoon)
    {
        spoon.originalParent = spoon.rectTransform.parent;

        spoon.originalPosition =
            spoon.rectTransform.anchoredPosition;

        spoon.originalSiblingIndex =
            spoon.rectTransform.GetSiblingIndex();

        spoon.originalScale =
            spoon.rectTransform.localScale;

        spoon.originalRotation =
            spoon.rectTransform.localRotation;
    }

    // =====================================================
    // CAMERA
    // =====================================================

    private Camera GetEventCamera()
    {
        if (parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
            return null;

        return parentCanvas.worldCamera;
    }

    // =====================================================
    // BEGIN DRAG
    // =====================================================

    public void BeginDrag(
        SpoonData spoon,
        PointerEventData eventData)
    {
        if (feedingCompleted || isDragging)
            return;

        if (spoon == null || spoon.rectTransform == null)
            return;

        // Only allow the currently active spoon.
        if (spoon == spoon1 && !spoon1.spoonObject.activeInHierarchy)
            return;

        if (spoon == spoon2 && !spoon2.spoonObject.activeInHierarchy)
            return;

        activeSpoon = spoon;
        activeSpoonIsFirst = spoon == spoon1;

        isDragging = true;

        // Show and hide assigned instruction objects.
        SetDraggingObjects(spoon, true);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            dragParent,
            eventData.position,
            GetEventCamera(),
            out Vector2 localPointerPosition
        );

        Vector2 spoonPosition =
            GetPositionInDragParent(spoon.rectTransform);

        pointerOffset =
            spoonPosition - localPointerPosition;

        // Temporarily move spoon to Canvas.
        spoon.rectTransform.SetParent(dragParent, true);
        spoon.rectTransform.SetAsLastSibling();

        // Allow interaction with targets underneath.
        spoon.canvasGroup.blocksRaycasts = false;
    }

    // =====================================================
    // DRAG
    // =====================================================

    public void Drag(PointerEventData eventData)
    {
        if (!isDragging || activeSpoon == null)
            return;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            dragParent,
            eventData.position,
            GetEventCamera(),
            out Vector2 localPointerPosition))
        {
            activeSpoon.rectTransform.anchoredPosition =
                localPointerPosition + pointerOffset;
        }
    }

    // =====================================================
    // END DRAG
    // =====================================================

    public void EndDrag(PointerEventData eventData)
    {
        if (!isDragging || activeSpoon == null)
            return;

        SpoonData releasedSpoon = activeSpoon;
        bool wasFirstSpoon = activeSpoonIsFirst;

        GameObject target = wasFirstSpoon
            ? milkCartonTarget
            : cupTarget;

        // ACTUAL OBJECT TOUCHING DETECTION.
        bool successfulDrop =
            IsOverlapping(releasedSpoon.rectTransform, target);

        isDragging = false;
        activeSpoon = null;

        releasedSpoon.canvasGroup.blocksRaycasts = true;

        // Restore visual instructions.
        SetDraggingObjects(releasedSpoon, false);

        // Return spoon to original position.
        ReturnSpoonToOriginalPosition(releasedSpoon);

        if (!successfulDrop)
        {
            Debug.Log(
                "[MotherMilkPrepGame] Incorrect drop. Spoon returned."
            );

            return;
        }

        if (wasFirstSpoon)
        {
            PlayTargetSFX(milkCartonSFX);
            OnSpoon1DroppedOnMilkCarton();
        }
        else
        {
            PlayTargetSFX(cupSFX);
            OnSpoon2DroppedOnCup();
        }
    }

    // =====================================================
    // WHILE DRAGGING OBJECT TRANSITION
    // =====================================================

    private void SetDraggingObjects(
        SpoonData spoon,
        bool dragging)
    {
        GameObject[] objectsToShow;
        GameObject[] objectsToHide;

        if (spoon == spoon1)
        {
            objectsToShow =
                spoon1ObjectsToShowWhileDragging;

            objectsToHide =
                spoon1ObjectsToHideWhileDragging;
        }
        else if (spoon == spoon2)
        {
            objectsToShow =
                spoon2ObjectsToShowWhileDragging;

            objectsToHide =
                spoon2ObjectsToHideWhileDragging;
        }
        else
        {
            return;
        }

        // Show objects while dragging.
        if (objectsToShow != null)
        {
            foreach (GameObject obj in objectsToShow)
            {
                if (obj != null)
                    obj.SetActive(dragging);
            }
        }

        // Hide objects while dragging.
        if (objectsToHide != null)
        {
            foreach (GameObject obj in objectsToHide)
            {
                if (obj != null)
                    obj.SetActive(!dragging);
            }
        }
    }

    // =====================================================
    // POSITION CONVERSION
    // =====================================================

    private Vector2 GetPositionInDragParent(RectTransform rect)
    {
        Vector2 screenPosition =
            RectTransformUtility.WorldToScreenPoint(
                GetEventCamera(),
                rect.position
            );

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            dragParent,
            screenPosition,
            GetEventCamera(),
            out Vector2 localPosition
        );

        return localPosition;
    }

    // =====================================================
    // OBJECT TOUCHING DETECTION
    // =====================================================

    private bool IsOverlapping(
        RectTransform draggedObject,
        GameObject targetObject)
    {
        if (draggedObject == null || targetObject == null)
            return false;

        RectTransform targetRect =
            targetObject.GetComponent<RectTransform>();

        if (targetRect == null)
        {
            Debug.LogWarning(
                "[MotherMilkPrepGame] Target needs a RectTransform."
            );

            return false;
        }

        Rect draggedBounds = GetScreenRect(draggedObject);
        Rect targetBounds = GetScreenRect(targetRect);

        return draggedBounds.Overlaps(targetBounds);
    }

    private Rect GetScreenRect(RectTransform rect)
    {
        Vector3[] corners = new Vector3[4];

        rect.GetWorldCorners(corners);

        Vector2 bottomLeft =
            RectTransformUtility.WorldToScreenPoint(
                GetEventCamera(),
                corners[0]
            );

        Vector2 topRight =
            RectTransformUtility.WorldToScreenPoint(
                GetEventCamera(),
                corners[2]
            );

        return Rect.MinMaxRect(
            bottomLeft.x,
            bottomLeft.y,
            topRight.x,
            topRight.y
        );
    }

    // =====================================================
    // RETURN SPOON
    // =====================================================

    private void ReturnSpoonToOriginalPosition(SpoonData spoon)
    {
        if (spoon == null || spoon.rectTransform == null)
            return;

        spoon.rectTransform.SetParent(
            spoon.originalParent,
            false
        );

        spoon.rectTransform.SetSiblingIndex(
            spoon.originalSiblingIndex
        );

        spoon.rectTransform.anchoredPosition =
            spoon.originalPosition;

        spoon.rectTransform.localScale =
            spoon.originalScale;

        spoon.rectTransform.localRotation =
            spoon.originalRotation;
    }

    // =====================================================
    // AUDIO HELPER
    // =====================================================

    private void PlayTargetSFX(AudioClip clip)
    {
        if (clip == null)
            return;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(clip);
        }
        else
        {
            Debug.LogWarning(
                "[MotherMilkPrepGame] AudioManager instance not found."
            );
        }
    }

    // =====================================================
    // SPOON 1 -> MILK CARTON
    // =====================================================

    private void OnSpoon1DroppedOnMilkCarton()
    {
        if (feedingCompleted)
            return;

        Debug.Log(
            "[MotherMilkPrepGame] Spoon 1 reached milk carton."
        );

        // Hide Spoon 1.
        spoon1.spoonObject.SetActive(false);

        // Show Spoon 2.
        spoon2.spoonObject.SetActive(true);
    }

    // =====================================================
    // SPOON 2 -> CUP TARGET
    // =====================================================

    private void OnSpoon2DroppedOnCup()
    {
        if (feedingCompleted)
            return;

        Debug.Log(
            "[MotherMilkPrepGame] Spoon 2 reached cup target."
        );

        // Hide Spoon 2.
        spoon2.spoonObject.SetActive(false);

        // Hide current glass cup.
        if (glassCups[current] != null)
            glassCups[current].SetActive(false);

        // Move to the next glass cup.
        current++;

        // Show the next glass cup.
        if (current < glassCups.Length)
        {
            if (glassCups[current] != null)
                glassCups[current].SetActive(true);
        }

        // Finish when the final glass cup appears.
        if (current >= glassCups.Length - 1)
        {
            StartCoroutine(CompleteAfterDuration());
            return;
        }

        // Continue with Spoon 1.
        spoon1.spoonObject.SetActive(true);
    }

    // =====================================================
    // COMPLETION DELAY
    // =====================================================

    private IEnumerator CompleteAfterDuration()
    {
        if (feedingCompleted)
            yield break;

        // Prevent further dragging.
        feedingCompleted = true;

        Debug.Log(
            "[MotherMilkPrepGame] Final glass cup appeared."
        );

        // Keep final glass cup visible during the delay.
        yield return new WaitForSeconds(completionDuration);

        ApplyCompletionObjects();
    }

    // =====================================================
    // APPLY COMPLETION OBJECTS
    // =====================================================

    private void ApplyCompletionObjects()
    {
        // Hide assigned objects.
        if (gameObjectsToHideAfterDone != null)
        {
            foreach (GameObject obj in gameObjectsToHideAfterDone)
            {
                if (obj != null)
                    obj.SetActive(false);
            }
        }

        // Show assigned objects.
        if (gameObjectsToShowAfterDone != null)
        {
            foreach (GameObject obj in gameObjectsToShowAfterDone)
            {
                if (obj != null)
                    obj.SetActive(true);
            }
        }

        Debug.Log(
            "[MotherMilkPrepGame] Activity completed!"
        );
    }
}

// =====================================================
// UI SPOON DRAG HANDLER
// =====================================================

public class SpoonDragHandler : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    private MotherMilkPrepGame gameManager;

    private MotherMilkPrepGame.SpoonData spoonData;

    public void Initialize(
        MotherMilkPrepGame manager,
        MotherMilkPrepGame.SpoonData data)
    {
        gameManager = manager;
        spoonData = data;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (gameManager != null)
            gameManager.BeginDrag(spoonData, eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (gameManager != null)
            gameManager.Drag(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (gameManager != null)
            gameManager.EndDrag(eventData);
    }
}
