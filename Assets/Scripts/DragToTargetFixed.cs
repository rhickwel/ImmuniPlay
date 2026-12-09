using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

/// Put on the veggie (Image with Raycast Target ON).
/// Drop on Target Area: the veggie snaps to the target's center over "Snap Duration" (0.5s),
/// then hides, and the matching clean veggie shows.
[RequireComponent(typeof(RectTransform))]
public class DragToTargetFixed : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public enum TransitionTypeOption
    {
        DisableAndEnable,   // hide the dragged object, show the "Game Objects To Show"
        EnableOnly,         // only show the "Game Objects To Show"
        DisableOnly         // only hide the dragged object
    }

    [Header("Target")]
    [SerializeField] RectTransform targetArea;

    [Header("Draggable")]
    [SerializeField] GameObject draggableObject;

    [Header("Snap Sound")]
    [SerializeField] AudioClip snapSound;
    [SerializeField, Range(0f, 1f)] float snapSoundVolume = 1f;

    [Header("Snap")]
    [SerializeField] bool snapToTarget = true;
    [SerializeField] float snapDuration = 0.5f;      // seconds the veggie stays and slides to the target center

    [Header("WHILE DRAGGING - SHOW")]
    [SerializeField] GameObject[] gameObjectsToShowWhileDragging;

    [Header("WHILE DRAGGING - HIDE")]
    [SerializeField] GameObject[] gameObjectsToHideWhileDragging;

    [Header("After Target Reached")]
    [SerializeField] TransitionTypeOption transitionType = TransitionTypeOption.DisableAndEnable;

    [Header("GameObjects To Show")]
    [SerializeField] GameObject[] gameObjectsToShow;

    [Header("GameObjects To Hide")]
    [SerializeField] GameObject[] gameObjectsToHide;

    [Header("Next Scene")]
    [SerializeField] string nextSceneName;

    [Header("On Dropped")]
    public UnityEngine.Events.UnityEvent onDropped;  // fires after snap completes

    [Header("Settings")]
    [SerializeField] float targetProximity = 80f;    // extra margin around Target Area (UI units). 0 = exact.
    [SerializeField] bool snapBackOnMiss = true;

    [Header("Lock")]
    [SerializeField] GameObject requiredActiveObject;   // e.g. SinkOpen. Veggie can only be dragged while this is active. Empty = no rule.
    [SerializeField] GameObject blockedWhileActiveObject; // e.g. SinkClosed. Veggie can NOT be dragged while this is active. Empty = no rule.

    RectTransform dragRect;
    RectTransform dragParent;
    CanvasGroup group;
    Vector2 originPos;
    Vector2 grabOffset;
    int originSibling;
    bool dragging;
    bool snapping;

    void Awake()
    {
        GameObject drag = draggableObject != null ? draggableObject : gameObject;
        dragRect = drag.GetComponent<RectTransform>();
        dragParent = dragRect.parent as RectTransform;
        if (!dragRect.TryGetComponent(out group)) group = dragRect.gameObject.AddComponent<CanvasGroup>();

        if (requiredActiveObject == null && blockedWhileActiveObject == null)
            Debug.LogWarning(name + ": no lock set, so this veggie is always draggable.", this);
    }

    void OnEnable()
    {
        snapping = false;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (snapping) return;
        if (!CanDrag())
        {
            Debug.Log(name + ": locked, faucet is off.", this);
            return;
        }

        dragging = true;
        originPos = dragRect.anchoredPosition;
        originSibling = dragRect.GetSiblingIndex();

        grabOffset = PointerToParent(eventData, out Vector2 local)
            ? dragRect.anchoredPosition - local
            : Vector2.zero;

        dragRect.SetAsLastSibling();
        group.blocksRaycasts = false;

        SetAll(gameObjectsToShowWhileDragging, true);
        SetAll(gameObjectsToHideWhileDragging, false);
    }

    bool CanDrag()
    {
        if (requiredActiveObject != null && !requiredActiveObject.activeInHierarchy) return false;
        if (blockedWhileActiveObject != null && blockedWhileActiveObject.activeInHierarchy) return false;
        return true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!dragging) return;
        if (PointerToParent(eventData, out Vector2 local))
            dragRect.anchoredPosition = local + grabOffset;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!dragging) return;
        dragging = false;

        SetAll(gameObjectsToShowWhileDragging, false);
        SetAll(gameObjectsToHideWhileDragging, true);

        if (IsOverTarget(eventData))
        {
            Debug.Log("Drag target reached!");
            StartCoroutine(SnapRoutine());
        }
        else
        {
            Debug.Log("Drag missed: " + MissReason(eventData));
            group.blocksRaycasts = true;
            if (snapBackOnMiss)
            {
                dragRect.anchoredPosition = originPos;
                dragRect.SetSiblingIndex(originSibling);
            }
        }
    }

    IEnumerator SnapRoutine()
    {
        snapping = true;                 // ignore new drags while snapping
        group.blocksRaycasts = false;

        if (snapToTarget && snapDuration > 0f)
        {
            Vector3 from = dragRect.position;
            Vector3 to = targetArea.TransformPoint(targetArea.rect.center);
            to.z = from.z;

            float t = 0f;
            while (t < snapDuration)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / snapDuration);
                k = k * k * (3f - 2f * k);          // smooth ease in/out
                dragRect.position = Vector3.Lerp(from, to, k);
                yield return null;
            }
            dragRect.position = to;
        }
        else if (snapDuration > 0f)
        {
            yield return new WaitForSeconds(snapDuration);
        }

        // Arrived: sound, then the transition
        if (snapSound != null)
        {
            Vector3 pos = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
            AudioSource.PlayClipAtPoint(snapSound, pos, snapSoundVolume);
        }

        if (transitionType != TransitionTypeOption.DisableOnly) SetAll(gameObjectsToShow, true);
        SetAll(gameObjectsToHide, false);

        // Reset so it is correct if the stage is replayed
        dragRect.anchoredPosition = originPos;
        dragRect.SetSiblingIndex(originSibling);
        group.blocksRaycasts = true;
        snapping = false;

        if (!string.IsNullOrEmpty(nextSceneName))
            SceneManager.LoadScene(nextSceneName);

        onDropped?.Invoke();

        if (transitionType != TransitionTypeOption.EnableOnly)
            dragRect.gameObject.SetActive(false);       // last, because this can stop the coroutine
    }

    bool PointerToParent(PointerEventData eventData, out Vector2 local)
    {
        return RectTransformUtility.ScreenPointToLocalPointInRectangle(
            dragParent, eventData.position, eventData.pressEventCamera, out local);
    }

    bool IsOverTarget(PointerEventData eventData)
    {
        // Target hidden (sink still closed) = miss
        if (targetArea == null || !targetArea.gameObject.activeInHierarchy) return false;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                targetArea, eventData.position, eventData.pressEventCamera, out Vector2 local))
            return false;

        Rect r = targetArea.rect;
        r.xMin -= targetProximity; r.xMax += targetProximity;
        r.yMin -= targetProximity; r.yMax += targetProximity;
        return r.Contains(local);
    }

    string MissReason(PointerEventData eventData)
    {
        if (targetArea == null) return "Target Area is not assigned.";
        if (!targetArea.gameObject.activeInHierarchy) return "Target is hidden (is the sink open?).";
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                targetArea, eventData.position, eventData.pressEventCamera, out Vector2 local))
            return "Could not convert pointer position.";
        return "pointer " + local + " is outside Target rect " + targetArea.rect + " (+ proximity " + targetProximity + ").";
    }

    static void SetAll(GameObject[] list, bool state)
    {
        if (list == null) return;
        foreach (var obj in list)
            if (obj != null) obj.SetActive(state);
    }
}