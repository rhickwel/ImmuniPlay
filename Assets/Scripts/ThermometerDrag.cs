
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

[RequireComponent(typeof(CanvasGroup))]
public class ThermometerDrag : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Target Settings")]
    [Tooltip("RectTransform of the target on the baby's forehead")]
    public RectTransform target;

    [Tooltip("Nested child positioned at the thermometer's sensor tip")]
    public RectTransform thermometerTip;

    [Header("Stick Settings")]
    [Tooltip("How long the thermometer stays on the forehead")]
    public float stickDuration = 1.5f;

    [Tooltip("Snap immediately when the tip enters the target rectangle")]
    public bool snapToTargetPosition = true;

    [Header("Success SFX")]
    public AudioClip successSFX;
    [Range(0f, 1f)]
    public float successSFXVolume = 1f;

    [Header("Popup")]
    public GameObject popupPanel;

    [Header("Events")]
    public UnityEvent onSequenceComplete;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Canvas rootCanvas;

    private Vector2 originalAnchoredPosition;
    private bool isLocked;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();

        Canvas canvas = GetComponentInParent<Canvas>();
        rootCanvas = canvas != null ? canvas.rootCanvas : null;

        if (target == null)
            Debug.LogError("Assign the forehead Target!", this);

        if (thermometerTip == null)
            Debug.LogError("Assign the nested ThermometerTip!", this);
    }

    private void Start()
    {
        originalAnchoredPosition = rectTransform.anchoredPosition;

        if (popupPanel != null)
            popupPanel.SetActive(false);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isLocked)
            return;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isLocked)
            return;

        float scale = rootCanvas != null
            ? rootCanvas.scaleFactor
            : 1f;

        rectTransform.anchoredPosition += eventData.delta / scale;

        if (TipTouchesTarget())
        {
            StickToForehead();
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (isLocked)
            return;

        if (TipTouchesTarget())
        {
            StickToForehead();
        }
        else
        {
            ReturnToStart();
        }
    }

    private Camera GetUICamera()
    {
        if (rootCanvas == null)
            return null;

        if (rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
            return null;

        return rootCanvas.worldCamera;
    }

    private bool TipTouchesTarget()
    {
        if (target == null || thermometerTip == null)
            return false;

        Camera uiCamera = GetUICamera();

        Vector2 tipScreenPosition =
            RectTransformUtility.WorldToScreenPoint(
                uiCamera,
                thermometerTip.position
            );

        return RectTransformUtility.RectangleContainsScreenPoint(
            target,
            tipScreenPosition,
            uiCamera
        );
    }

    private void ReturnToStart()
    {
        rectTransform.anchoredPosition = originalAnchoredPosition;
    }

    private void StickToForehead()
    {
        if (isLocked)
            return;

        isLocked = true;

        if (snapToTargetPosition &&
            target != null &&
            thermometerTip != null)
        {
            Vector3 offset = target.position - thermometerTip.position;
            rectTransform.position += offset;
        }

        // Play success sound through AudioManager.
        if (successSFX != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(successSFX, successSFXVolume);
        }

        canvasGroup.blocksRaycasts = false;

        StartCoroutine(StickRoutine());
    }

    private IEnumerator StickRoutine()
    {
        yield return new WaitForSeconds(stickDuration);

        ShowPopupAndDisable();
    }

    private void ShowPopupAndDisable()
    {
        if (popupPanel != null)
            popupPanel.SetActive(true);

        gameObject.SetActive(false);
    }

    public void ClosePopupAndContinue()
    {
        if (popupPanel != null)
            popupPanel.SetActive(false);

        onSequenceComplete?.Invoke();
    }
}
