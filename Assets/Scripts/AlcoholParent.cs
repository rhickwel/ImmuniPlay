
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class AlcoholParent : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    //====================================================
    // REFERENCES
    //====================================================

    [Header("Game Manager")]
    [SerializeField] private Scene3GameManager gameManager;

    private RectTransform alcoholWipeRect;
    private CanvasGroup alcoholWipeCanvasGroup;
    private CanvasGroup residueCanvasGroup;

    [Header("Target and Residue")]
    [SerializeField] private RectTransform targetArea;
    [SerializeField] private GameObject residueImage;
    [SerializeField] private Image targetImage;

    [Header("Rubbing Settings")]
    [SerializeField] private float rubbingDuration = 3f;
    [SerializeField] private float fadeDuration = 2f;
    [SerializeField] private float targetProximity = 80f;


    //====================================================
    // IDLE ANIMATION
    // Following Alcohol.cs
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
            alcoholWipeCanvasGroup =
                gameObject.AddComponent<CanvasGroup>();
        }

        // Cache original position and scale.
        originalPosition = alcoholWipeRect.anchoredPosition;
        originalScale = transform.localScale;

        // Get CanvasGroup for residue fade.
        if (residueImage != null)
        {
            residueCanvasGroup =
                residueImage.GetComponent<CanvasGroup>();

            if (residueCanvasGroup == null)
            {
                residueCanvasGroup =
                    residueImage.AddComponent<CanvasGroup>();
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
        // Do not animate while dragging or after completion.
        if (isDragging || completed)
            return;

        if (pulseAmount <= 0f)
            return;

        float pulse =
            1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;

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

        // Stop idle animation and restore original size.
        transform.localScale = originalScale;

        alcoholWipeCanvasGroup.alpha = 0.85f;

        // Keep the wipe under the exact point where the player touched it.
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

            // Preserve the offset between finger and wipe center.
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

        // Check if wipe is over target.
        if (targetArea != null)
        {
            float distanceToTarget = Vector3.Distance(
                alcoholWipeRect.position,
                targetArea.position
            );

            isOverTarget =
                distanceToTarget < targetProximity;

            // Target visual feedback.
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

        // Restore original size so idle pulse resumes.
        transform.localScale = originalScale;

        alcoholWipeCanvasGroup.alpha = 1f;

        // Stop wiping sound.
        AudioSource audioSource = GetComponent<AudioSource>();

        if (audioSource != null)
        {
            audioSource.Stop();
        }

        // Reset target color.
        if (targetImage != null)
        {
            targetImage.color =
                new Color(1f, 1f, 1f, 0.5f);
        }

        isOverTarget = false;
    }


    //====================================================
    // UPDATE
    //====================================================

    void Update()
    {
        // Play idle animation when not being dragged.
        AnimateIdle();

        if (completed || !isDragging || !isOverTarget)
            return;

        // Increment rubbing time.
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

        // Disable alcohol wipe.
        Image alcoholImage = GetComponent<Image>();

        if (alcoholImage != null)
        {
            alcoholImage.enabled = false;
        }

        // Disable target.
        if (targetImage != null)
        {
            targetImage.enabled = false;
        }

        // Enable residue.
        if (residueImage != null)
        {
            residueImage.SetActive(true);

            if (residueCanvasGroup != null)
            {
                residueCanvasGroup.alpha = 1f;
            }
        }

        // Start fade out.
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
                residueCanvasGroup.alpha =
                    Mathf.Lerp(1f, 0f, t);
            }

            yield return null;
        }

        // Ensure residue is completely invisible.
        if (residueCanvasGroup != null)
        {
            residueCanvasGroup.alpha = 0f;
        }

        if (residueImage != null)
        {
            residueImage.SetActive(false);
        }

        // Notify Scene3GameManager.
        RedirectToScene3();
    }


    //====================================================
    // REDIRECT TO SCENE 3
    //====================================================

    void RedirectToScene3()
    {
        if (gameManager != null)
        {
            gameManager.AlcoholCompleted();
        }
        else
        {
            Debug.LogError("Scene3GameManager not found!");
        }
    }


    //====================================================
    // PUBLIC RESET
    //====================================================

    public void Reset()
    {
        StopAllCoroutines();

        completed = false;
        isDragging = false;
        isOverTarget = false;

        rubbingTimeElapsed = 0f;

        if (alcoholWipeCanvasGroup != null)
        {
            alcoholWipeCanvasGroup.blocksRaycasts = true;
            alcoholWipeCanvasGroup.alpha = 1f;
        }

        if (alcoholWipeRect != null)
        {
            alcoholWipeRect.anchoredPosition = originalPosition;
            alcoholWipeRect.localScale = originalScale;
        }

        // Restore alcohol image.
        Image alcoholImage = GetComponent<Image>();

        if (alcoholImage != null)
        {
            alcoholImage.enabled = true;
        }

        // Restore target.
        if (targetImage != null)
        {
            targetImage.enabled = true;
            targetImage.color =
                new Color(1f, 1f, 1f, 0.5f);
        }

        // Hide residue.
        if (residueImage != null)
        {
            residueImage.SetActive(false);

            if (residueCanvasGroup != null)
            {
                residueCanvasGroup.alpha = 0f;
            }
        }

        // Stop audio.
        AudioSource audioSource = GetComponent<AudioSource>();

        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }
}
