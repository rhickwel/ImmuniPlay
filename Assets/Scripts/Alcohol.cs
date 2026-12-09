
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using TMPro;

public class Alcohol : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    //====================================================
    // REFERENCES
    //====================================================

    [SerializeField] private GameObject nextParent;

    private RectTransform alcoholWipeRect;
    private CanvasGroup alcoholWipeCanvasGroup;
    private CanvasGroup residueCanvasGroup;

    [SerializeField] private RectTransform targetArea;
    [SerializeField] private GameObject residueImage;
    [SerializeField] private Image targetImage;

    [SerializeField] private float rubbingDuration = 3f;
    [SerializeField] private float fadeDuration = 2f;
    [SerializeField] private float targetProximity = 80f;

    //====================================================
    // IDLE ANIMATION
    // Same pulse animation as MiniGame2Controller
    //====================================================

    [Header("Idle Animation")]
    [SerializeField] private float pulseAmount = 0.06f;
    [SerializeField] private float pulseSpeed = 4f;

    private Vector3 originalScale;

    //====================================================
    // STATE
    //====================================================

    private Vector3 originalPosition;
    private Vector2 dragOffset;

    private bool isDragging = false;
    private float rubbingTimeElapsed = 0f;
    private bool isOverTarget = false;
    private bool completed = false;

    //====================================================
    // START
    //====================================================

    void Start()
    {
        alcoholWipeRect = GetComponent<RectTransform>();
        alcoholWipeCanvasGroup = GetComponent<CanvasGroup>();

        if (alcoholWipeCanvasGroup == null)
        {
            alcoholWipeCanvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        // Cache original position and scale
        originalPosition = alcoholWipeRect.anchoredPosition;
        originalScale = transform.localScale;

        // Get CanvasGroup for residue fade
        if (residueImage != null)
        {
            residueCanvasGroup = residueImage.GetComponent<CanvasGroup>();

            if (residueCanvasGroup == null)
            {
                residueCanvasGroup = residueImage.AddComponent<CanvasGroup>();
            }

            residueCanvasGroup.alpha = 0f;
            residueImage.SetActive(false);
        }

        completed = false;
        rubbingTimeElapsed = 0f;
    }

    //====================================================
    // IDLE ANIMATION
    //====================================================

    void AnimateIdle()
    {
        // Do not animate while dragging or after completion
        if (isDragging || completed)
            return;

        if (pulseAmount <= 0f)
            return;

        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;

        transform.localScale = originalScale * pulse;
    }

    //====================================================
    // DRAG HANDLERS
    //====================================================

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (completed)
            return;

        isDragging = true;

        // Stop idle animation and restore original size
        transform.localScale = originalScale;

        alcoholWipeCanvasGroup.alpha = 0.85f;

        RectTransform parentRect =
            alcoholWipeRect.parent as RectTransform;

        if (parentRect != null)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parentRect,
                eventData.position,
                eventData.pressEventCamera,
                out Vector2 localPoint
            );

            dragOffset =
                alcoholWipeRect.anchoredPosition - localPoint;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (completed || !isDragging)
            return;

        RectTransform parentRect =
            alcoholWipeRect.parent as RectTransform;

        if (parentRect != null)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parentRect,
                eventData.position,
                eventData.pressEventCamera,
                out Vector2 localPoint
            );

            alcoholWipeRect.anchoredPosition =
                localPoint + dragOffset;
        }

        // Check if wipe is over target
        if (targetArea != null)
        {
            float distanceToTarget = Vector3.Distance(
                alcoholWipeRect.position,
                targetArea.position
            );

            isOverTarget =
                distanceToTarget < targetProximity;

            // Visual feedback
            if (targetImage != null)
            {
                if (isOverTarget)
                {
                    targetImage.color =
                        new Color(1f, 0.5f, 0.5f, 0.7f);
                }
                else
                {
                    targetImage.color =
                        new Color(1f, 1f, 1f, 0.5f);
                }
            }
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;

        // Restore original size so idle pulse restarts smoothly
        transform.localScale = originalScale;

        alcoholWipeCanvasGroup.alpha = 1f;

        // Stop wiping sound
        AudioSource audioSource = GetComponent<AudioSource>();

        if (audioSource != null)
        {
            audioSource.Stop();
        }

        // Reset target color
        if (targetImage != null)
        {
            targetImage.color = new Color(1f, 1f, 1f, 0.5f);
        }

        isOverTarget = false;
    }

    //====================================================
    // UPDATE
    //====================================================

    void Update()
    {
        // Play idle animation when not being dragged
        AnimateIdle();

        if (completed || !isDragging || !isOverTarget)
            return;

        // Increment rubbing time
        rubbingTimeElapsed += Time.deltaTime;

        if (rubbingTimeElapsed >= rubbingDuration)
        {
            CompleteRubbing();
        }
    }

    //====================================================
    // COMPLETE RUBBING
    //====================================================

    void CompleteRubbing()
    {
        completed = true;
        isDragging = false;

        alcoholWipeCanvasGroup.blocksRaycasts = false;

        // Disable alcohol wipe
        Image alcoholImage = GetComponent<Image>();

        if (alcoholImage != null)
        {
            alcoholImage.enabled = false;
        }

        // Disable target
        if (targetImage != null)
        {
            targetImage.enabled = false;
        }

        // Enable residue
        if (residueImage != null)
        {
            residueImage.SetActive(true);

            if (residueCanvasGroup != null)
            {
                residueCanvasGroup.alpha = 1f;
            }
        }

        // Start fade out
        StartCoroutine(FadeOutResidue());
    }

    //====================================================
    // FADE OUT RESIDUE
    //====================================================

    IEnumerator FadeOutResidue()
    {
        yield return new WaitForSeconds(0.5f);

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / fadeDuration;

            if (residueCanvasGroup != null)
            {
                residueCanvasGroup.alpha = Mathf.Lerp(1f, 0f, t);
            }

            yield return null;
        }

        if (residueCanvasGroup != null)
        {
            residueCanvasGroup.alpha = 0f;
        }

        if (residueImage != null)
        {
            residueImage.SetActive(false);
        }

        RedirectToNextParent();
    }

    //====================================================
    // REDIRECT TO NEXT PARENT
    //====================================================

    void RedirectToNextParent()
    {
        gameObject.SetActive(false);

        if (nextParent != null)
        {
            nextParent.SetActive(true);

            Debug.Log($"Alcohol complete! Activated: {nextParent.name}");
        }
        else
        {
            Debug.LogWarning("Next Parent not assigned!");
        }
    }

    //====================================================
    // PUBLIC RESET
    //====================================================

    public void Reset()
    {
        completed = false;
        isDragging = false;
        isOverTarget = false;

        rubbingTimeElapsed = 0f;

        alcoholWipeCanvasGroup.blocksRaycasts = true;
        alcoholWipeCanvasGroup.alpha = 1f;

        alcoholWipeRect.anchoredPosition = originalPosition;
        transform.localScale = originalScale;

        Image alcoholImage = GetComponent<Image>();

        if (alcoholImage != null)
        {
            alcoholImage.enabled = true;
        }

        if (targetImage != null)
        {
            targetImage.enabled = true;
            targetImage.color = new Color(1f, 1f, 1f, 0.5f);
        }

        if (residueImage != null)
        {
            residueImage.SetActive(false);

            if (residueCanvasGroup != null)
            {
                residueCanvasGroup.alpha = 0f;
            }
        }

        AudioSource audioSource = GetComponent<AudioSource>();

        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }
}
