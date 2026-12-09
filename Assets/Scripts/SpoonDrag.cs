
using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class SpoonDrag : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    [Header("Target")]
    [Tooltip("Spoon1 -> PlateTarget, Spoon2 -> MouthTarget")]
    public RectTransform target;

    public event Action Dropped;

    // =====================================================
    // DURING DRAG
    // =====================================================

    [Header("DURING DRAG - SHOW")]
    [Tooltip("Show these objects while the spoon is being dragged.")]
    [SerializeField] private GameObject[] gameObjectsToShowWhileDragging;

    [Header("DURING DRAG - HIDE")]
    [Tooltip("Hide these objects while the spoon is being dragged.")]
    [SerializeField] private GameObject[] gameObjectsToHideWhileDragging;

    // =====================================================
    // AFTER DRAG
    // =====================================================

    [Header("AFTER DRAG - SHOW")]
    [Tooltip("Show these objects after the spoon successfully reaches its target.")]
    [SerializeField] private GameObject[] gameObjectsToShowAfterDrag;

    [Header("AFTER DRAG - HIDE")]
    [Tooltip("Hide these objects after the spoon successfully reaches its target.")]
    [SerializeField] private GameObject[] gameObjectsToHideAfterDrag;

    // =====================================================
    // VARIABLES
    // =====================================================

    private RectTransform rect;
    private Canvas canvas;
    private Vector2 startPos;

    private readonly Vector3[] spoonCorners = new Vector3[4];
    private readonly Vector3[] targetCorners = new Vector3[4];

    // =====================================================
    // AWAKE
    // =====================================================

    private void Awake()
    {
        rect = (RectTransform)transform;
        canvas = GetComponentInParent<Canvas>();

        startPos = rect.anchoredPosition;
    }

    // =====================================================
    // RESET POSITION
    // =====================================================

    public void ResetPosition()
    {
        rect.anchoredPosition = startPos;
    }

    // =====================================================
    // BEGIN DRAG
    // =====================================================

    public void OnBeginDrag(PointerEventData e)
    {
        // Show and hide assigned objects during dragging.
        SetDraggingObjects(true);
    }

    // =====================================================
    // DRAG
    // =====================================================

    public void OnDrag(PointerEventData e)
    {
        if (canvas == null)
            return;

        rect.anchoredPosition += e.delta / canvas.scaleFactor;
    }

    // =====================================================
    // END DRAG
    // =====================================================

    public void OnEndDrag(PointerEventData e)
    {
        // Check if the spoon itself touches the target.
        if (target != null && SpoonTouchesTarget(e.pressEventCamera))
        {
            // Execute after-drag visibility changes first.
            SetAfterDragObjects();

            // Notify FeedingController.
            Dropped?.Invoke();
        }
        else
        {
            // Restore during-drag objects after an unsuccessful drag.
            SetDraggingObjects(false);

            // Return spoon to original position.
            ResetPosition();
        }
    }

    // =====================================================
    // DURING DRAG TRANSITION
    // =====================================================

    private void SetDraggingObjects(bool dragging)
    {
        // Show objects while dragging.
        if (gameObjectsToShowWhileDragging != null)
        {
            foreach (GameObject obj in gameObjectsToShowWhileDragging)
            {
                if (obj != null)
                    obj.SetActive(dragging);
            }
        }

        // Hide objects while dragging.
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
    // AFTER DRAG TRANSITION
    // =====================================================

    private void SetAfterDragObjects()
    {
        // Hide objects first.
        if (gameObjectsToHideAfterDrag != null)
        {
            foreach (GameObject obj in gameObjectsToHideAfterDrag)
            {
                if (obj != null)
                    obj.SetActive(false);
            }
        }

        // Show objects.
        if (gameObjectsToShowAfterDrag != null)
        {
            foreach (GameObject obj in gameObjectsToShowAfterDrag)
            {
                if (obj != null)
                    obj.SetActive(true);
            }
        }
    }

    // =====================================================
    // SPOON AND TARGET COLLISION
    // =====================================================

    private bool SpoonTouchesTarget(Camera eventCamera)
    {
        rect.GetWorldCorners(spoonCorners);
        target.GetWorldCorners(targetCorners);

        Rect spoonScreenRect = GetScreenRect(
            spoonCorners,
            eventCamera
        );

        Rect targetScreenRect = GetScreenRect(
            targetCorners,
            eventCamera
        );

        return spoonScreenRect.Overlaps(targetScreenRect);
    }

    private Rect GetScreenRect(Vector3[] corners, Camera eventCamera)
    {
        Vector2 min = RectTransformUtility.WorldToScreenPoint(
            eventCamera,
            corners[0]
        );

        Vector2 max = min;

        for (int i = 1; i < corners.Length; i++)
        {
            Vector2 point = RectTransformUtility.WorldToScreenPoint(
                eventCamera,
                corners[i]
            );

            min = Vector2.Min(min, point);
            max = Vector2.Max(max, point);
        }

        return Rect.MinMaxRect(
            min.x,
            min.y,
            max.x,
            max.y
        );
    }
}
