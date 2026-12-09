
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class DragToTargetManager : MonoBehaviour
{
    public enum TransitionType
    {
        DisableAndEnable,
        NextScene
    }

    [System.Serializable]
    public class DragItem
    {
        [Header("DRAGGABLE")]
        public GameObject draggableObject;

        [Header("TARGET")]
        public RectTransform targetArea;

        [Header("SNAP SOUND")]
        public AudioClip snapSound;

        [Range(0f, 1f)]
        public float snapSoundVolume = 1f;

        [Header("WHILE DRAGGING - SHOW")]
        public GameObject[] gameObjectsToShowWhileDragging;

        [Header("WHILE DRAGGING - HIDE")]
        public GameObject[] gameObjectsToHideWhileDragging;

        [Header("AFTER TARGET REACHED - SHOW")]
        public GameObject[] gameObjectsToShowAfterTargetReached;

        [Header("AFTER TARGET REACHED - HIDE")]
        public GameObject[] gameObjectsToHideAfterTargetReached;

        [Header("COMPLETION DURATION")]
        [Min(0f)]
        public float completionDuration = 0f;

        [Header("AFTER DURATION - SHOW")]
        public GameObject[] gameObjectsToShow;

        [Header("AFTER DURATION - HIDE")]
        public GameObject[] gameObjectsToHide;

        [Header("TRANSITION")]
        public TransitionType transitionType =
            TransitionType.DisableAndEnable;

        [Header("NEXT SCENE")]
        public string nextSceneName;

        [Header("SETTINGS")]
        public bool snapBackOnMiss = true;

        [HideInInspector] public RectTransform draggableRect;
        [HideInInspector] public RectTransform dragParent;
        [HideInInspector] public Vector2 originalPosition;
        [HideInInspector] public Vector2 dragOffset;
        [HideInInspector] public bool isDragging;
        [HideInInspector] public bool completed;
        [HideInInspector] public bool processing;
        [HideInInspector] public Canvas parentCanvas;
    }

    [Header("DRAG ITEMS")]
    [SerializeField] private List<DragItem> dragItems =
        new List<DragItem>();

    private readonly Vector3[] draggableCorners = new Vector3[4];
    private readonly Vector3[] targetCorners = new Vector3[4];

    private void Awake()
    {
        InitializeDragItems();
    }

    //====================================================
    // INITIALIZE
    //====================================================

    private void InitializeDragItems()
    {
        foreach (DragItem item in dragItems)
        {
            if (item == null || item.draggableObject == null)
                continue;

            item.draggableRect =
                item.draggableObject.GetComponent<RectTransform>();

            if (item.draggableRect == null)
            {
                Debug.LogWarning(
                    "[DragToTargetManager] Draggable needs a RectTransform: " +
                    item.draggableObject.name
                );

                continue;
            }

            item.dragParent =
                item.draggableRect.parent as RectTransform;

            item.originalPosition =
                item.draggableRect.anchoredPosition;

            item.parentCanvas =
                item.draggableObject.GetComponentInParent<Canvas>();

            if (item.parentCanvas != null)
                item.parentCanvas = item.parentCanvas.rootCanvas;

            AddDragEvents(item);
        }
    }

    //====================================================
    // REGISTER DRAG EVENTS
    //====================================================

    private void AddDragEvents(DragItem item)
    {
        EventTrigger trigger =
            item.draggableObject.GetComponent<EventTrigger>();

        if (trigger == null)
            trigger = item.draggableObject.AddComponent<EventTrigger>();

        if (trigger.triggers == null)
            trigger.triggers = new List<EventTrigger.Entry>();

        AddEvent(
            trigger,
            EventTriggerType.BeginDrag,
            eventData => BeginDrag(item, (PointerEventData)eventData)
        );

        AddEvent(
            trigger,
            EventTriggerType.Drag,
            eventData => Drag(item, (PointerEventData)eventData)
        );

        AddEvent(
            trigger,
            EventTriggerType.EndDrag,
            eventData => EndDrag(item, (PointerEventData)eventData)
        );
    }

    private void AddEvent(
        EventTrigger trigger,
        EventTriggerType eventType,
        System.Action<BaseEventData> callback)
    {
        EventTrigger.Entry entry = new EventTrigger.Entry();

        entry.eventID = eventType;
        entry.callback.AddListener(data => callback(data));

        trigger.triggers.Add(entry);
    }

    //====================================================
    // BEGIN DRAG
    //====================================================

    private void BeginDrag(
        DragItem item,
        PointerEventData eventData)
    {
        if (item.completed || item.processing)
            return;

        if (item.draggableRect == null || item.dragParent == null)
            return;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            item.dragParent,
            eventData.position,
            GetEventCamera(item),
            out Vector2 pointerLocalPosition))
        {
            return;
        }

        item.isDragging = true;

        item.dragOffset =
            item.draggableRect.anchoredPosition - pointerLocalPosition;

        SetDraggingObjects(item, true);
    }

    //====================================================
    // DRAG
    //====================================================

    private void Drag(
        DragItem item,
        PointerEventData eventData)
    {
        if (!item.isDragging || item.completed || item.processing)
            return;

        if (item.draggableRect == null)
            return;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            item.dragParent,
            eventData.position,
            GetEventCamera(item),
            out Vector2 pointerLocalPosition))
        {
            return;
        }

        item.draggableRect.anchoredPosition =
            pointerLocalPosition + item.dragOffset;

        if (item.targetArea != null && IsTouchingTarget(item))
        {
            item.draggableRect.position =
                item.targetArea.position;

            if (item.snapSound != null &&
                AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(
                    item.snapSound,
                    item.snapSoundVolume
                );
            }

            StartCoroutine(CompleteAfterDuration(item));
        }
    }

    //====================================================
    // END DRAG
    //====================================================

    private void EndDrag(
        DragItem item,
        PointerEventData eventData)
    {
        if (item.completed || item.processing)
            return;

        item.isDragging = false;

        SetDraggingObjects(item, false);

        if (item.snapBackOnMiss && item.draggableRect != null)
        {
            item.draggableRect.anchoredPosition =
                item.originalPosition;
        }
    }

    //====================================================
    // OBJECT OVERLAP DETECTION
    //====================================================

    private bool IsTouchingTarget(DragItem item)
    {
        if (item.draggableRect == null ||
            item.targetArea == null)
        {
            return false;
        }

        item.draggableRect.GetWorldCorners(draggableCorners);
        item.targetArea.GetWorldCorners(targetCorners);

        Camera eventCamera = GetEventCamera(item);

        Vector2 draggableMin =
            new Vector2(float.MaxValue, float.MaxValue);

        Vector2 draggableMax =
            new Vector2(float.MinValue, float.MinValue);

        Vector2 targetMin =
            new Vector2(float.MaxValue, float.MaxValue);

        Vector2 targetMax =
            new Vector2(float.MinValue, float.MinValue);

        for (int i = 0; i < 4; i++)
        {
            Vector2 draggablePoint =
                RectTransformUtility.WorldToScreenPoint(
                    eventCamera,
                    draggableCorners[i]
                );

            Vector2 targetPoint =
                RectTransformUtility.WorldToScreenPoint(
                    eventCamera,
                    targetCorners[i]
                );

            draggableMin =
                Vector2.Min(draggableMin, draggablePoint);

            draggableMax =
                Vector2.Max(draggableMax, draggablePoint);

            targetMin =
                Vector2.Min(targetMin, targetPoint);

            targetMax =
                Vector2.Max(targetMax, targetPoint);
        }

        return
            draggableMin.x <= targetMax.x &&
            draggableMax.x >= targetMin.x &&
            draggableMin.y <= targetMax.y &&
            draggableMax.y >= targetMin.y;
    }

    //====================================================
    // COMPLETE AFTER DURATION
    //====================================================

    private IEnumerator CompleteAfterDuration(DragItem item)
    {
        if (item.processing || item.completed)
            yield break;

        item.processing = true;
        item.isDragging = false;

        // Restore the while-dragging visuals.
        SetDraggingObjects(item, false);

        // Immediately apply objects after target is reached.
        ApplyAfterTargetReachedObjects(item);

        // Wait for configured duration.
        if (item.completionDuration > 0f)
        {
            yield return new WaitForSeconds(
                item.completionDuration
            );
        }

        item.completed = true;
        item.processing = false;

        Debug.Log(
            "[DragToTargetManager] Completed: " +
            item.draggableObject.name
        );

        if (item.transitionType ==
            TransitionType.DisableAndEnable)
        {
            ApplyObjectTransitions(item);
        }
        else if (item.transitionType ==
                 TransitionType.NextScene)
        {
            LoadNextScene(item);
        }
    }

    //====================================================
    // WHILE DRAGGING VISIBILITY
    //====================================================

    private void SetDraggingObjects(
        DragItem item,
        bool dragging)
    {
        if (item.gameObjectsToShowWhileDragging != null)
        {
            foreach (GameObject obj in
                     item.gameObjectsToShowWhileDragging)
            {
                if (obj != null)
                    obj.SetActive(dragging);
            }
        }

        if (item.gameObjectsToHideWhileDragging != null)
        {
            foreach (GameObject obj in
                     item.gameObjectsToHideWhileDragging)
            {
                if (obj != null)
                    obj.SetActive(!dragging);
            }
        }
    }

    //====================================================
    // AFTER TARGET REACHED VISIBILITY
    //====================================================

    private void ApplyAfterTargetReachedObjects(DragItem item)
    {
        // Hide first.
        if (item.gameObjectsToHideAfterTargetReached != null)
        {
            foreach (GameObject obj in
                     item.gameObjectsToHideAfterTargetReached)
            {
                if (obj != null)
                    obj.SetActive(false);
            }
        }

        // Then show.
        if (item.gameObjectsToShowAfterTargetReached != null)
        {
            foreach (GameObject obj in
                     item.gameObjectsToShowAfterTargetReached)
            {
                if (obj != null)
                    obj.SetActive(true);
            }
        }
    }

    //====================================================
    // AFTER DURATION VISIBILITY
    //====================================================

    private void ApplyObjectTransitions(DragItem item)
    {
        if (item.gameObjectsToHide != null)
        {
            foreach (GameObject obj in item.gameObjectsToHide)
            {
                if (obj != null)
                    obj.SetActive(false);
            }
        }

        if (item.gameObjectsToShow != null)
        {
            foreach (GameObject obj in item.gameObjectsToShow)
            {
                if (obj != null)
                    obj.SetActive(true);
            }
        }
    }

    //====================================================
    // NEXT SCENE
    //====================================================

    private void LoadNextScene(DragItem item)
    {
        if (string.IsNullOrEmpty(item.nextSceneName))
        {
            Debug.LogWarning(
                "[DragToTargetManager] Next Scene Name is empty!"
            );

            return;
        }

        SceneManager.LoadScene(item.nextSceneName);
    }

    //====================================================
    // RESET
    //====================================================

    public void ResetAllDrags()
    {
        foreach (DragItem item in dragItems)
        {
            if (item == null)
                continue;

            item.completed = false;
            item.processing = false;
            item.isDragging = false;

            if (item.draggableRect != null)
            {
                item.draggableRect.anchoredPosition =
                    item.originalPosition;
            }

            SetDraggingObjects(item, false);
        }
    }

    public void ResetDrag(int index)
    {
        if (index < 0 || index >= dragItems.Count)
            return;

        DragItem item = dragItems[index];

        item.completed = false;
        item.processing = false;
        item.isDragging = false;

        if (item.draggableRect != null)
        {
            item.draggableRect.anchoredPosition =
                item.originalPosition;
        }

        SetDraggingObjects(item, false);
    }

    //====================================================
    // EVENT CAMERA
    //====================================================

    private Camera GetEventCamera(DragItem item)
    {
        if (item.parentCanvas == null)
            return null;

        if (item.parentCanvas.renderMode ==
            RenderMode.ScreenSpaceOverlay)
        {
            return null;
        }

        return item.parentCanvas.worldCamera;
    }
}
