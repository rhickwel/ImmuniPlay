
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

public class DragInjectionParent : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    //====================================================
    // REFERENCES
    //====================================================

    [Tooltip("GameObject to activate once this task completes.")]
    [SerializeField] private GameObject nextParent;

    private RectTransform syringeRect;
    private CanvasGroup syringeCanvasGroup;

    [SerializeField] private RectTransform injectionTarget;
    [SerializeField] private Button injectButton;
    [SerializeField] private RectTransform plunger;
    [SerializeField] private Image liquidImage;
    [SerializeField] private float targetProximity = 100f;
    [SerializeField] private float injectionDuration = 3f;
    [SerializeField] private float plungerMaxDistance = 100f;

    [Tooltip("If true, liquid shrinks from the top edge.")]
    [SerializeField] private bool liquidShrinksFromTop = true;


    //====================================================
    // INJECTION SFX
    //====================================================

    [Header("Injection SFX")]

    [SerializeField] private AudioClip snapPopSound;

    [Range(0f, 1f)]
    [SerializeField] private float snapPopVolume = 1f;


    //====================================================
    // SYRINGE IDLE ANIMATION
    //====================================================

    [Header("Syringe Idle Animation")]

    [SerializeField] private float pulseAmount = 0.06f;
    [SerializeField] private float pulseSpeed = 4f;


    //====================================================
    // STATE
    //====================================================

    private Vector3 syringeOriginalPosition;
    private Vector3 syringeOriginalScale;

    private Vector3 plungerOriginalPosition;
    private Vector3 liquidOriginalScale;

    private float liquidOriginalHeight;

    private bool isDraggingSyringe;
    private bool syringeStuck;
    private bool isInjecting;
    private bool completed;


    //====================================================
    // START
    //====================================================

    void Start()
    {
        syringeRect = GetComponent<RectTransform>();
        syringeCanvasGroup = GetComponent<CanvasGroup>();

        if (syringeCanvasGroup == null)
        {
            syringeCanvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        syringeOriginalPosition = syringeRect.anchoredPosition;
        syringeOriginalScale = syringeRect.localScale;

        if (plunger != null)
        {
            plungerOriginalPosition = plunger.anchoredPosition;
        }

        if (liquidImage != null)
        {
            Vector2 newPivot = liquidShrinksFromTop
                ? new Vector2(0.5f, 1f)
                : new Vector2(0.5f, 0f);

            SetPivotPreservingPosition(
                liquidImage.rectTransform,
                newPivot
            );

            liquidOriginalScale = liquidImage.rectTransform.localScale;
            liquidOriginalHeight = liquidImage.rectTransform.rect.height;
        }

        //================================================
        // INJECT BUTTON
        // Tap once to automatically administer injection.
        //================================================

        if (injectButton != null)
        {
            injectButton.gameObject.SetActive(false);

            // Prevent duplicate listeners if initialized again.
            injectButton.onClick.RemoveListener(BeginInjection);
            injectButton.onClick.AddListener(BeginInjection);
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
    // IDLE ANIMATION
    //====================================================

    private void Update()
    {
        AnimateSyringeIdle();
    }

    private void AnimateSyringeIdle()
    {
        if (isDraggingSyringe || syringeStuck || isInjecting || completed)
            return;

        if (pulseAmount <= 0f || syringeRect == null)
            return;

        float pulse =
            1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;

        syringeRect.localScale = syringeOriginalScale * pulse;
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

        syringeRect.localScale = syringeOriginalScale;
        syringeCanvasGroup.alpha = 0.85f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (completed || !isDraggingSyringe)
            return;

        syringeRect.anchoredPosition += eventData.delta;

        if (injectionTarget != null)
        {
            float distanceToTarget =
                Vector3.Distance(
                    syringeRect.position,
                    injectionTarget.position
                );

            if (distanceToTarget < targetProximity)
            {
                StickSyringe();
            }
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDraggingSyringe = false;

        if (!syringeStuck)
        {
            syringeCanvasGroup.alpha = 1f;
            syringeRect.localScale = syringeOriginalScale;
            ResetSyringe();
        }
    }


    //====================================================
    // STICK SYRINGE
    //====================================================

    void StickSyringe()
    {
        syringeStuck = true;
        isDraggingSyringe = false;

        syringeCanvasGroup.alpha = 1f;
        syringeCanvasGroup.blocksRaycasts = false;

        syringeRect.localScale = syringeOriginalScale;

        // Snap syringe to injection target.
        syringeRect.position = injectionTarget.position;

        // Play snap sound.
        if (snapPopSound != null &&
            AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(
                snapPopSound,
                snapPopVolume
            );
        }

        // Show inject button.
        if (injectButton != null)
        {
            injectButton.gameObject.SetActive(true);
            injectButton.interactable = true;
        }

        Debug.Log("Syringe stuck! Tap INJECT to administer.");
    }


    //====================================================
    // BEGIN INJECTION
    //====================================================

    void BeginInjection()
    {
        if (completed || isInjecting || !syringeStuck)
            return;

        isInjecting = true;

        // Prevent additional taps during injection.
        if (injectButton != null)
        {
            injectButton.interactable = false;
        }

        Debug.Log("Injection started!");

        StartCoroutine(AnimateInjection());
    }


    //====================================================
    // ANIMATE INJECTION
    // Automatically completes after one tap.
    //====================================================

    IEnumerator AnimateInjection()
    {
        float elapsed = 0f;

        while (elapsed < injectionDuration)
        {
            elapsed += Time.deltaTime;

            float progress =
                Mathf.Clamp01(elapsed / injectionDuration);

            //============================================
            // MOVE PLUNGER LEFT
            //============================================

            if (plunger != null)
            {
                Vector3 newPlungerPos =
                    plungerOriginalPosition;

                newPlungerPos.x -=
                    plungerMaxDistance * progress;

                plunger.anchoredPosition = newPlungerPos;
            }

            //============================================
            // SHRINK LIQUID
            //============================================

            if (liquidImage != null)
            {
                float displayedHeight =
                    liquidOriginalHeight * liquidOriginalScale.y;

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

        //============================================
        // COMPLETE INJECTION
        //============================================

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

        // Show next parent.
        if (nextParent != null)
        {
            nextParent.SetActive(true);
        }
        else
        {
            Debug.LogWarning(
                "DragInjectionParent: no nextParent assigned."
            );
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

        // Hide inject button.
        if (injectButton != null)
        {
            injectButton.gameObject.SetActive(false);
            injectButton.interactable = true;
        }

        // Show syringe.
        Image syringeImage = GetComponent<Image>();

        if (syringeImage != null)
        {
            syringeImage.enabled = true;
        }
    }
}
