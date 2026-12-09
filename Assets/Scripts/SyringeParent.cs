
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

public class SyringeParent : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    //====================================================
    // REFERENCES
    //====================================================

    [Header("Game Manager")]
    [SerializeField] private Scene3GameManager gameManager;

    private RectTransform syringeRect;
    private CanvasGroup syringeCanvasGroup;
    private Canvas parentCanvas;

    [Header("Injection Target")]
    [SerializeField] private RectTransform injectionTarget;

    [Header("Injection Button")]
    [SerializeField] private Button injectButton;

    [Header("Syringe Parts")]
    [SerializeField] private RectTransform plunger;
    [SerializeField] private Image liquidImage;

    [Header("Injection Settings")]
    [SerializeField] private float injectionDuration = 3f;
    [SerializeField] private float plungerMaxDistance = 100f;

    [Tooltip("If true, liquid shrinks away from the top edge.")]
    [SerializeField] private bool liquidShrinksFromTop = true;


    //====================================================
    // IDLE ANIMATION
    //====================================================

    [Header("Syringe Idle Animation")]
    [SerializeField] private float pulseAmount = 0.06f;
    [SerializeField] private float pulseSpeed = 4f;

    private Vector3 syringeOriginalScale;


    //====================================================
    // POP SOUND
    //====================================================

    [Header("POP SOUND")]
    [SerializeField] private AudioClip popSound;

    [Range(0f, 1f)]
    [SerializeField] private float popSoundVolume = 0.6f;


    //====================================================
    // STATE
    //====================================================

    private Vector3 syringeOriginalPosition;
    private Vector3 plungerOriginalPosition;
    private Vector3 liquidOriginalScale;

    private float liquidOriginalHeight;

    private bool isDraggingSyringe = false;
    private bool syringeStuck = false;
    private bool isInjecting = false;
    private bool completed = false;


    //====================================================
    // START
    //====================================================

    void Start()
    {
        syringeRect = GetComponent<RectTransform>();
        syringeCanvasGroup = GetComponent<CanvasGroup>();
        parentCanvas = GetComponentInParent<Canvas>();

        if (syringeCanvasGroup == null)
        {
            syringeCanvasGroup =
                gameObject.AddComponent<CanvasGroup>();
        }

        // Cache original syringe position and scale.
        syringeOriginalPosition = syringeRect.anchoredPosition;
        syringeOriginalScale = syringeRect.localScale;

        // Cache plunger position.
        if (plunger != null)
        {
            plungerOriginalPosition = plunger.anchoredPosition;
        }

        // Cache liquid settings.
        if (liquidImage != null)
        {
            Vector2 newPivot = liquidShrinksFromTop
                ? new Vector2(0.5f, 1f)
                : new Vector2(0.5f, 0f);

            SetPivotPreservingPosition(
                liquidImage.rectTransform,
                newPivot
            );

            liquidOriginalScale =
                liquidImage.rectTransform.localScale;

            liquidOriginalHeight =
                liquidImage.rectTransform.rect.height;
        }

        // Hide inject button initially.
        if (injectButton != null)
        {
            injectButton.gameObject.SetActive(false);

            // Use a normal button tap instead of holding.
            injectButton.onClick.RemoveListener(BeginInjection);
            injectButton.onClick.AddListener(BeginInjection);

            injectButton.interactable = true;
        }

        completed = false;
        syringeStuck = false;
        isDraggingSyringe = false;
        isInjecting = false;
    }


    private void OnDestroy()
    {
        if (injectButton != null)
        {
            injectButton.onClick.RemoveListener(BeginInjection);
        }
    }


    //====================================================
    // IDLE PULSE ANIMATION
    //====================================================

    private void Update()
    {
        AnimateSyringeIdle();
    }

    private void AnimateSyringeIdle()
    {
        // Stop animation while dragging, snapped, injecting, or completed.
        if (isDraggingSyringe ||
            syringeStuck ||
            isInjecting ||
            completed)
        {
            return;
        }

        if (syringeRect == null || pulseAmount <= 0f)
            return;

        float pulse =
            1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;

        syringeRect.localScale =
            syringeOriginalScale * pulse;
    }


    //====================================================
    // PIVOT HELPER
    //====================================================

    private void SetPivotPreservingPosition(
        RectTransform rt,
        Vector2 newPivot
    )
    {
        Vector2 size = rt.rect.size;

        Vector3 worldPosOfNewPivotPoint =
            rt.TransformPoint(
                new Vector3(
                    (newPivot.x - rt.pivot.x) * size.x,
                    (newPivot.y - rt.pivot.y) * size.y,
                    0f
                )
            );

        rt.pivot = newPivot;
        rt.position = worldPosOfNewPivotPoint;
    }


    //====================================================
    // DRAG SYRINGE
    //====================================================

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (completed || syringeStuck)
            return;

        isDraggingSyringe = true;

        // Stop idle animation while dragging.
        syringeRect.localScale = syringeOriginalScale;

        syringeCanvasGroup.alpha = 0.85f;
    }


    public void OnDrag(PointerEventData eventData)
    {
        if (completed || !isDraggingSyringe)
            return;

        // Convert screen movement into Canvas units.
        float scaleFactor =
            parentCanvas != null ? parentCanvas.scaleFactor : 1f;

        if (scaleFactor <= 0f)
            scaleFactor = 1f;

        syringeRect.anchoredPosition +=
            eventData.delta / scaleFactor;

        // Automatically snap when the syringe touches the target.
        if (injectionTarget != null &&
            IsOverlappingTarget(eventData))
        {
            StickSyringe();
        }
    }


    public void OnEndDrag(PointerEventData eventData)
    {
        isDraggingSyringe = false;

        if (!syringeStuck)
        {
            syringeCanvasGroup.alpha = 1f;
            ResetSyringe();
        }
    }


    //====================================================
    // ACTUAL UI OBJECT OVERLAP CHECK
    //====================================================

    private bool IsOverlappingTarget(PointerEventData eventData)
    {
        if (syringeRect == null || injectionTarget == null)
            return false;

        Camera eventCamera = eventData.pressEventCamera;

        if (eventCamera == null &&
            parentCanvas != null &&
            parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            eventCamera = parentCanvas.worldCamera;
        }

        Vector3[] syringeCorners = new Vector3[4];
        Vector3[] targetCorners = new Vector3[4];

        syringeRect.GetWorldCorners(syringeCorners);
        injectionTarget.GetWorldCorners(targetCorners);

        Vector2 syringeMin =
            new Vector2(float.MaxValue, float.MaxValue);

        Vector2 syringeMax =
            new Vector2(float.MinValue, float.MinValue);

        Vector2 targetMin =
            new Vector2(float.MaxValue, float.MaxValue);

        Vector2 targetMax =
            new Vector2(float.MinValue, float.MinValue);

        for (int i = 0; i < 4; i++)
        {
            Vector2 syringePoint =
                RectTransformUtility.WorldToScreenPoint(
                    eventCamera,
                    syringeCorners[i]
                );

            Vector2 targetPoint =
                RectTransformUtility.WorldToScreenPoint(
                    eventCamera,
                    targetCorners[i]
                );

            syringeMin =
                Vector2.Min(syringeMin, syringePoint);

            syringeMax =
                Vector2.Max(syringeMax, syringePoint);

            targetMin =
                Vector2.Min(targetMin, targetPoint);

            targetMax =
                Vector2.Max(targetMax, targetPoint);
        }

        bool overlapsX =
            syringeMin.x <= targetMax.x &&
            syringeMax.x >= targetMin.x;

        bool overlapsY =
            syringeMin.y <= targetMax.y &&
            syringeMax.y >= targetMin.y;

        return overlapsX && overlapsY;
    }


    //====================================================
    // STICK SYRINGE
    //====================================================

    void StickSyringe()
    {
        if (syringeStuck)
            return;

        syringeStuck = true;
        isDraggingSyringe = false;

        syringeCanvasGroup.alpha = 1f;
        syringeCanvasGroup.blocksRaycasts = false;

        syringeRect.localScale = syringeOriginalScale;

        // Snap syringe to target.
        syringeRect.position = injectionTarget.position;

        // Play pop sound.
        if (popSound != null &&
            AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(
                popSound,
                popSoundVolume
            );
        }

        // Show inject button.
        if (injectButton != null)
        {
            injectButton.gameObject.SetActive(true);
            injectButton.interactable = true;
        }

        Debug.Log("Syringe snapped! Tap INJECT once to administer.");
    }


    //====================================================
    // BEGIN INJECTION - ONE TAP
    //====================================================

    void BeginInjection()
    {
        if (completed || isInjecting || !syringeStuck)
            return;

        isInjecting = true;

        // Disable button immediately after tapping.
        if (injectButton != null)
        {
            injectButton.interactable = false;
        }

        Debug.Log("Injection started!");

        StartCoroutine(AnimateInjection());
    }


    //====================================================
    // ANIMATE INJECTION
    // AUTOMATICALLY COMPLETES AFTER ONE TAP
    //====================================================

    IEnumerator AnimateInjection()
    {
        float elapsed = 0f;

        float duration = Mathf.Max(0.01f, injectionDuration);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress =
                Mathf.Clamp01(elapsed / duration);

            //============================================
            // MOVE PLUNGER LEFT
            //============================================

            if (plunger != null)
            {
                Vector3 newPlungerPos =
                    plungerOriginalPosition;

                newPlungerPos.x -=
                    plungerMaxDistance * progress;

                plunger.anchoredPosition =
                    newPlungerPos;
            }

            //============================================
            // SHRINK LIQUID
            //============================================

            if (liquidImage != null)
            {
                float displayedHeight =
                    liquidOriginalHeight *
                    liquidOriginalScale.y;

                float shrunkAmount =
                    Mathf.Min(
                        plungerMaxDistance * progress,
                        displayedHeight
                    );

                float newDisplayedHeight =
                    displayedHeight - shrunkAmount;

                Vector3 newLiquidScale =
                    liquidOriginalScale;

                newLiquidScale.y =
                    liquidOriginalHeight > 0f
                        ? newDisplayedHeight / liquidOriginalHeight
                        : 0f;

                liquidImage.rectTransform.localScale =
                    newLiquidScale;
            }

            yield return null;
        }

        // Complete automatically.
        CompleteInjection();
    }


    //====================================================
    // COMPLETE INJECTION
    //====================================================

    void CompleteInjection()
    {
        if (completed)
            return;

        completed = true;
        isInjecting = false;

        // Hide inject button.
        if (injectButton != null)
        {
            injectButton.gameObject.SetActive(false);
        }

        // Disable syringe image.
        Image syringeImage = GetComponent<Image>();

        if (syringeImage != null)
        {
            syringeImage.enabled = false;
        }

        // Notify game manager.
        if (gameManager != null)
        {
            gameManager.SyringeCompleted();
        }
        else
        {
            Debug.LogError("Scene3GameManager not found!");
        }

        Debug.Log("Injection complete!");
    }


    //====================================================
    // RESET SYRINGE
    //====================================================

    void ResetSyringe()
    {
        syringeRect.anchoredPosition =
            syringeOriginalPosition;

        syringeRect.localScale =
            syringeOriginalScale;

        syringeStuck = false;
    }


    //====================================================
    // PUBLIC RESET
    //====================================================

    public void Reset()
    {
        StopAllCoroutines();

        completed = false;
        isDraggingSyringe = false;
        syringeStuck = false;
        isInjecting = false;

        // Reset syringe.
        syringeCanvasGroup.blocksRaycasts = true;
        syringeCanvasGroup.alpha = 1f;

        syringeRect.anchoredPosition =
            syringeOriginalPosition;

        syringeRect.localScale =
            syringeOriginalScale;

        // Reset plunger.
        if (plunger != null)
        {
            plunger.anchoredPosition =
                plungerOriginalPosition;
        }

        // Reset liquid.
        if (liquidImage != null)
        {
            liquidImage.rectTransform.localScale =
                liquidOriginalScale;
        }

        // Hide inject button and make it usable again.
        if (injectButton != null)
        {
            injectButton.gameObject.SetActive(false);
            injectButton.interactable = true;
        }

        // Show syringe again.
        Image syringeImage = GetComponent<Image>();

        if (syringeImage != null)
        {
            syringeImage.enabled = true;
        }
    }
}
