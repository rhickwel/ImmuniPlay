
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class DragToTarget : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    public enum TransitionType
    {
        DisableAndEnable,
        NextScene
    }

    [Header("Target")]
    [SerializeField] private RectTransform targetArea;

    [Header("Draggable")]
    [SerializeField] private GameObject draggableObject;

    [Header("Snap Sound")]
    [SerializeField] private AudioClip snapSound;

    [Range(0f, 1f)]
    [SerializeField] private float snapSoundVolume = 1f;

    [Header("WHILE DRAGGING - SHOW")]
    [SerializeField] private GameObject[] gameObjectsToShowWhileDragging;

    [Header("WHILE DRAGGING - HIDE")]
    [SerializeField] private GameObject[] gameObjectsToHideWhileDragging;

    [Header("After Target Reached")]
    [SerializeField] private TransitionType transitionType =
        TransitionType.DisableAndEnable;

    [Header("GameObjects To Show")]
    [SerializeField] private GameObject[] gameObjectsToShow;

    [Header("GameObjects To Hide")]
    [SerializeField] private GameObject[] gameObjectsToHide;

    [Header("Next Scene")]
    [SerializeField] private string nextSceneName;

    [Header("Settings")]
    [SerializeField] private bool snapBackOnMiss = true;

    private RectTransform draggableRect;
    private RectTransform dragParent;
    private Canvas parentCanvas;

    private Vector2 originalPosition;
    private Vector2 dragOffset;

    private bool isDragging;
    private bool completed;

    private readonly Vector3[] draggableCorners = new Vector3[4];
    private readonly Vector3[] targetCorners = new Vector3[4];

    private void Awake()
    {
        if (draggableObject == null)
            draggableObject = gameObject;

        draggableRect = draggableObject.GetComponent<RectTransform>();

        if (draggableRect != null)
        {
            originalPosition = draggableRect.anchoredPosition;
            dragParent = draggableRect.parent as RectTransform;

            parentCanvas = draggableObject.GetComponentInParent<Canvas>();

            if (parentCanvas != null)
                parentCanvas = parentCanvas.rootCanvas;
        }
    }

    private void Start()
    {
        completed = false;
        isDragging = false;
    }

    //====================================================
    // BEGIN DRAG
    //====================================================

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (completed || draggableRect == null || dragParent == null)
            return;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            dragParent,
            eventData.position,
            GetEventCamera(),
            out Vector2 pointerLocalPosition))
        {
            return;
        }

        isDragging = true;

        // Preserve the exact point where the player grabbed the object.
        dragOffset = draggableRect.anchoredPosition - pointerLocalPosition;

        SetDraggingObjects(true);
    }

    //====================================================
    // DRAG
    //====================================================

    public void OnDrag(PointerEventData eventData)
    {
        if (completed || !isDragging || draggableRect == null)
            return;

        // Convert screen position into the draggable parent's local space.
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            dragParent,
            eventData.position,
            GetEventCamera(),
            out Vector2 pointerLocalPosition))
        {
            draggableRect.anchoredPosition =
                pointerLocalPosition + dragOffset;
        }

        // Check actual overlap between the draggable and target.
        if (targetArea != null && IsTouchingTarget())
        {
            // Snap to target center.
            draggableRect.position = targetArea.position;

            // Play snap sound.
            if (snapSound != null && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(
                    snapSound,
                    snapSoundVolume
                );
            }

            CompleteDrag();
        }
    }

    //====================================================
    // OBJECT OVERLAP DETECTION
    //====================================================

    private bool IsTouchingTarget()
    {
        if (draggableRect == null || targetArea == null)
            return false;

        draggableRect.GetWorldCorners(draggableCorners);
        targetArea.GetWorldCorners(targetCorners);

        Camera eventCamera = GetEventCamera();

        Vector2 draggableMin = new Vector2(float.MaxValue, float.MaxValue);
        Vector2 draggableMax = new Vector2(float.MinValue, float.MinValue);

        Vector2 targetMin = new Vector2(float.MaxValue, float.MaxValue);
        Vector2 targetMax = new Vector2(float.MinValue, float.MinValue);

        for (int i = 0; i < 4; i++)
        {
            Vector2 draggableScreenPoint =
                RectTransformUtility.WorldToScreenPoint(
                    eventCamera,
                    draggableCorners[i]
                );

            Vector2 targetScreenPoint =
                RectTransformUtility.WorldToScreenPoint(
                    eventCamera,
                    targetCorners[i]
                );

            draggableMin = Vector2.Min(draggableMin, draggableScreenPoint);
            draggableMax = Vector2.Max(draggableMax, draggableScreenPoint);

            targetMin = Vector2.Min(targetMin, targetScreenPoint);
            targetMax = Vector2.Max(targetMax, targetScreenPoint);
        }

        // Check if the two screen-space rectangles overlap.
        bool overlaps =
            draggableMin.x <= targetMax.x &&
            draggableMax.x >= targetMin.x &&
            draggableMin.y <= targetMax.y &&
            draggableMax.y >= targetMin.y;

        return overlaps;
    }

    //====================================================
    // END DRAG
    //====================================================

    public void OnEndDrag(PointerEventData eventData)
    {
        if (completed)
            return;

        isDragging = false;

        SetDraggingObjects(false);

        if (snapBackOnMiss && draggableRect != null)
        {
            draggableRect.anchoredPosition = originalPosition;
        }
    }

    //====================================================
    // DRAGGING OBJECT TRANSITION
    //====================================================

    private void SetDraggingObjects(bool dragging)
    {
        if (gameObjectsToShowWhileDragging != null)
        {
            foreach (GameObject obj in gameObjectsToShowWhileDragging)
            {
                if (obj != null)
                    obj.SetActive(dragging);
            }
        }

        if (gameObjectsToHideWhileDragging != null)
        {
            foreach (GameObject obj in gameObjectsToHideWhileDragging)
            {
                if (obj != null)
                    obj.SetActive(!dragging);
            }
        }
    }

    //====================================================
    // COMPLETE
    //====================================================

    private void CompleteDrag()
    {
        if (completed)
            return;

        completed = true;
        isDragging = false;

        Debug.Log("Drag target reached!");

        if (transitionType == TransitionType.DisableAndEnable)
        {
            DisableAndEnableObjects();
        }
        else if (transitionType == TransitionType.NextScene)
        {
            LoadNextScene();
        }
    }

    //====================================================
    // DISABLE AND ENABLE
    //====================================================

    private void DisableAndEnableObjects()
    {
        if (gameObjectsToHide != null)
        {
            foreach (GameObject obj in gameObjectsToHide)
            {
                if (obj != null)
                    obj.SetActive(false);
            }
        }

        if (gameObjectsToShow != null)
        {
            foreach (GameObject obj in gameObjectsToShow)
            {
                if (obj != null)
                    obj.SetActive(true);
            }
        }
    }

    //====================================================
    // NEXT SCENE
    //====================================================

    private void LoadNextScene()
    {
        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogWarning(
                "[DragToTarget] Next Scene Name is empty!"
            );

            return;
        }

        SceneManager.LoadScene(nextSceneName);
    }

    //====================================================
    // RESET
    //====================================================

    public void ResetDrag()
    {
        completed = false;
        isDragging = false;

        if (draggableRect != null)
            draggableRect.anchoredPosition = originalPosition;

        SetDraggingObjects(false);
    }

    //====================================================
    // EVENT CAMERA
    //====================================================

    private Camera GetEventCamera()
    {
        if (parentCanvas == null)
            return null;

        if (parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
            return null;

        return parentCanvas.worldCamera;
    }
}
