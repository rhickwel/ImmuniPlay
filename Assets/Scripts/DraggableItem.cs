
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public string itemName;
    public string itemNameTagalog;

    [TextArea] public string description;
    [TextArea] public string descriptionTagalog;

    public bool isCorrectItem;

    public string GetLocalizedItemName()
    {
        if (IsTagalogSelected() && !string.IsNullOrEmpty(itemNameTagalog))
            return itemNameTagalog;

        return itemName;
    }

    public string GetLocalizedDescription()
    {
        if (IsTagalogSelected() && !string.IsNullOrEmpty(descriptionTagalog))
            return descriptionTagalog;

        return description;
    }

    private bool IsTagalogSelected()
    {
        return LanguageManager.Instance != null &&
               LanguageManager.Instance.CurrentLanguage == LanguageManager.Language.Filipino;
    }

    private RectTransform rectTransform;
    private RectTransform canvasRect;
    private CanvasGroup canvasGroup;
    private Canvas canvas;

    private Vector3 startPos;
    private Transform startParent;
    private int startSibling;
    private Vector3 grabOffset;

    void Awake()
    {
        rectTransform = (RectTransform)transform;
        canvasGroup = GetComponent<CanvasGroup>();
        canvas = GetComponentInParent<Canvas>().rootCanvas;
        canvasRect = (RectTransform)canvas.transform;

        startPos = rectTransform.position;
        startParent = transform.parent;
        startSibling = transform.GetSiblingIndex();
    }

    public void OnBeginDrag(PointerEventData e)
    {
        canvasGroup.blocksRaycasts = false;

        transform.SetParent(canvas.transform, true);
        transform.SetAsLastSibling();

        if (TryGetWorldPoint(e, out Vector3 pointerWorld))
            grabOffset = rectTransform.position - pointerWorld;
    }

    public void OnDrag(PointerEventData e)
    {
        if (TryGetWorldPoint(e, out Vector3 pointerWorld))
            rectTransform.position = pointerWorld + grabOffset;
    }

    public void OnEndDrag(PointerEventData e)
    {
        canvasGroup.blocksRaycasts = true;

        if (e.pointerEnter == null ||
            e.pointerEnter.GetComponentInParent<BabyBagDropZone>() == null)
        {
            ReturnToStart();
        }
    }

    private bool TryGetWorldPoint(PointerEventData e, out Vector3 worldPoint)
    {
        Camera cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : canvas.worldCamera;

        return RectTransformUtility.ScreenPointToWorldPointInRectangle(
            canvasRect, e.position, cam, out worldPoint);
    }

    public void ReturnToStart()
    {
        transform.SetParent(startParent, true);
        transform.SetSiblingIndex(startSibling);
        rectTransform.position = startPos;
    }

    public void MarkAsPacked()
    {
        gameObject.SetActive(false);
    }
}
