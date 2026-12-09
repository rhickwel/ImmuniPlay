
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Attach to each draggable veggie under Steamer.
/// On a successful drop onto Blender/Target it:
/// - Disables this Steamer veggie
/// - Enables the matching Blender veggie
/// - Plays a transition SFX
/// - Notifies BlenderGameManager
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class BlenderVeggieDrop : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Drop Zone")]
    [Tooltip("Assign the Blender/Target RectTransform")]
    [SerializeField] private RectTransform targetZone;

    [Header("Matching Blender Veggie")]
    [Tooltip("The matching inactive veggie under Blender")]
    [SerializeField] private GameObject blenderCounterpart;

    [Header("Manager")]
    [Tooltip("The BlenderGameManager")]
    [SerializeField] private BlenderGameManager gameManager;

    [Header("Snap")]
    [SerializeField] private float targetProximity = 80f;
    [SerializeField] private bool snapBackOnMiss = true;

    [Header("Blender Transition SFX")]
    [SerializeField] private AudioClip blenderTransitionSFX;
    [SerializeField, Range(0f, 1f)]
    private float sfxVolume = 0.8f;

    // State
    private RectTransform _rt;
    private RectTransform _parent;
    private CanvasGroup _cg;
    private Vector2 _originPos;
    private int _originSibling;
    private bool _dragging;
    private bool _used;

    private void Awake()
    {
        _rt = GetComponent<RectTransform>();
        _parent = _rt.parent as RectTransform;

        if (!TryGetComponent(out _cg))
            _cg = gameObject.AddComponent<CanvasGroup>();
    }

    private void OnEnable()
    {
        _used = false;
        _dragging = false;
    }

    // DRAG HANDLERS

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (_used || _dragging)
            return;

        _dragging = true;
        _originPos = _rt.anchoredPosition;
        _originSibling = _rt.GetSiblingIndex();

        _rt.SetAsLastSibling();
        _cg.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!_dragging)
            return;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _parent,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 local))
        {
            _rt.anchoredPosition = local;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!_dragging)
            return;

        _dragging = false;

        if (IsOverTarget(eventData))
        {
            _used = true;

            // Disable Steamer veggie
            gameObject.SetActive(false);

            // Enable matching Blender veggie
            if (blenderCounterpart != null)
            {
                blenderCounterpart.SetActive(true);

                // Play transition SFX
                if (blenderTransitionSFX != null)
                {
                    if (AudioManager.Instance != null)
                    {
                        AudioManager.Instance.PlaySFX(
                            blenderTransitionSFX,
                            sfxVolume
                        );
                    }
                    else
                    {
                        Debug.LogWarning(
                            "[BlenderVeggieDrop] AudioManager not found!",
                            this
                        );
                    }
                }
            }
            else
            {
                Debug.LogWarning(
                    $"[BlenderVeggieDrop] {name}: blenderCounterpart not assigned!",
                    this
                );
            }

            // Notify manager
            if (gameManager != null)
                gameManager.OnVeggieDropped();
            else
                Debug.LogWarning(
                    $"[BlenderVeggieDrop] {name}: gameManager not assigned!",
                    this
                );
        }
        else
        {
            // Return to original position
            _cg.blocksRaycasts = true;

            if (snapBackOnMiss)
            {
                _rt.anchoredPosition = _originPos;
                _rt.SetSiblingIndex(_originSibling);
            }
        }
    }

    // HELPERS

    private bool IsOverTarget(PointerEventData eventData)
    {
        if (targetZone == null ||
            !targetZone.gameObject.activeInHierarchy)
            return false;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            targetZone,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 local))
            return false;

        Rect r = targetZone.rect;

        r.xMin -= targetProximity;
        r.xMax += targetProximity;
        r.yMin -= targetProximity;
        r.yMax += targetProximity;

        return r.Contains(local);
    }
}
