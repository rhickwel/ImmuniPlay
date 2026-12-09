
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class GiveMotherFoodGame : MonoBehaviour
{
    [System.Serializable]
    public class BadFood
    {
        [Header("BAD FOOD")]
        public GameObject foodObject;

        [Header("WRONG INDICATOR")]
        public GameObject wrongGameObject;

        [Header("BAD FOOD - SHOW")]
        public GameObject[] badFoodObjectsToShow;

        [Header("BAD FOOD - HIDE")]
        public GameObject[] badFoodObjectsToHide;

        [Header("WRONG ANIMATION")]
        [Min(0.01f)]
        public float animationDuration = 0.6f;

        [Range(1f, 20f)]
        public float shakeAngle = 5f;

        [Range(1, 10)]
        public int shakeCycles = 3;

        [HideInInspector] public RectTransform foodRect;
        [HideInInspector] public RectTransform originalParent;
        [HideInInspector] public Vector2 originalPosition;
        [HideInInspector] public Vector2 dragOffset;
        [HideInInspector] public Canvas parentCanvas;
        [HideInInspector] public bool isDragging;
        [HideInInspector] public bool isAnimating;
    }

    [Header("DROP TARGET")]
    [SerializeField] private RectTransform targetArea;

    [Header("GOOD FOOD - ONLY ONE")]
    [SerializeField] private GameObject healthyMeal;

    [Header("BAD FOODS")]
    [SerializeField] private List<BadFood> badFoods =
        new List<BadFood>();

    [Header("AUDIO - GOOD FOOD")]
    [SerializeField] private AudioClip goodFoodSFX;

    [Header("AUDIO - BAD FOOD")]
    [SerializeField] private AudioClip badFoodSFX;

    [Header("GOOD FOOD - AFTER TARGET REACHED - SHOW")]
    [SerializeField] private GameObject[] goodFoodObjectsToShowAfterTarget;

    [Header("GOOD FOOD - AFTER TARGET REACHED - HIDE")]
    [SerializeField] private GameObject[] goodFoodObjectsToHideAfterTarget;

    [Header("GOOD FOOD - COMPLETION DURATION")]
    [Min(0f)]
    [SerializeField] private float completionDuration = 2f;

    [Header("GOOD FOOD - AFTER DURATION - SHOW")]
    [SerializeField] private GameObject[] goodFoodObjectsToShowAfterDuration;

    [Header("GOOD FOOD - AFTER DURATION - HIDE")]
    [SerializeField] private GameObject[] goodFoodObjectsToHideAfterDuration;

    [Header("SETTINGS")]
    [SerializeField] private bool snapGoodFoodToTarget = true;
    [SerializeField] private bool snapBadFoodBack = true;

    private RectTransform goodFoodRect;
    private RectTransform goodFoodParent;
    private Vector2 goodFoodOriginalPosition;
    private Vector2 goodFoodDragOffset;
    private Canvas goodFoodCanvas;

    private bool goodFoodDragging;
    private bool goodFoodCompleted;
    private bool goodFoodProcessing;

    private readonly Vector3[] draggableCorners = new Vector3[4];
    private readonly Vector3[] targetCorners = new Vector3[4];

    //====================================================
    // INITIALIZE
    //====================================================

    private void Awake()
    {
        InitializeGoodFood();
        InitializeBadFoods();
    }

    private void InitializeGoodFood()
    {
        if (healthyMeal == null)
        {
            Debug.LogWarning(
                "[GiveMotherFoodGame] HealthyMeal is not assigned."
            );
            return;
        }

        goodFoodRect = healthyMeal.GetComponent<RectTransform>();

        if (goodFoodRect == null)
            return;

        goodFoodParent = goodFoodRect.parent as RectTransform;
        goodFoodOriginalPosition = goodFoodRect.anchoredPosition;

        goodFoodCanvas = healthyMeal.GetComponentInParent<Canvas>();

        if (goodFoodCanvas != null)
            goodFoodCanvas = goodFoodCanvas.rootCanvas;

        AddDragEvents(healthyMeal, true, null);
    }

    private void InitializeBadFoods()
    {
        foreach (BadFood food in badFoods)
        {
            if (food == null || food.foodObject == null)
                continue;

            food.foodRect =
                food.foodObject.GetComponent<RectTransform>();

            if (food.foodRect == null)
                continue;

            food.originalParent =
                food.foodRect.parent as RectTransform;

            food.originalPosition =
                food.foodRect.anchoredPosition;

            food.parentCanvas =
                food.foodObject.GetComponentInParent<Canvas>();

            if (food.parentCanvas != null)
                food.parentCanvas = food.parentCanvas.rootCanvas;

            if (food.wrongGameObject != null)
                food.wrongGameObject.SetActive(false);

            AddDragEvents(food.foodObject, false, food);
        }
    }

    //====================================================
    // REGISTER DRAG EVENTS
    //====================================================

    private void AddDragEvents(
        GameObject foodObject,
        bool isGoodFood,
        BadFood badFood)
    {
        EventTrigger trigger =
            foodObject.GetComponent<EventTrigger>();

        if (trigger == null)
            trigger = foodObject.AddComponent<EventTrigger>();

        if (trigger.triggers == null)
            trigger.triggers = new List<EventTrigger.Entry>();

        AddEvent(
            trigger,
            EventTriggerType.BeginDrag,
            data => BeginDrag(isGoodFood, badFood, (PointerEventData)data)
        );

        AddEvent(
            trigger,
            EventTriggerType.Drag,
            data => Drag(isGoodFood, badFood, (PointerEventData)data)
        );

        AddEvent(
            trigger,
            EventTriggerType.EndDrag,
            data => EndDrag(isGoodFood, badFood, (PointerEventData)data)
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
        bool isGoodFood,
        BadFood badFood,
        PointerEventData eventData)
    {
        if (isGoodFood)
        {
            if (goodFoodCompleted || goodFoodProcessing ||
                goodFoodRect == null || goodFoodParent == null)
                return;

            if (!GetPointerLocalPosition(
                goodFoodParent,
                eventData,
                GetGoodFoodCamera(),
                out Vector2 pointerPosition))
                return;

            goodFoodDragging = true;

            goodFoodDragOffset =
                goodFoodRect.anchoredPosition - pointerPosition;
        }
        else
        {
            if (badFood == null ||
                badFood.isAnimating ||
                badFood.foodRect == null ||
                badFood.originalParent == null)
                return;

            if (!GetPointerLocalPosition(
                badFood.originalParent,
                eventData,
                GetBadFoodCamera(badFood),
                out Vector2 pointerPosition))
                return;

            badFood.isDragging = true;

            badFood.dragOffset =
                badFood.foodRect.anchoredPosition - pointerPosition;
        }
    }

    //====================================================
    // DRAG
    //====================================================

    private void Drag(
        bool isGoodFood,
        BadFood badFood,
        PointerEventData eventData)
    {
        if (isGoodFood)
        {
            if (!goodFoodDragging || goodFoodCompleted ||
                goodFoodProcessing)
                return;

            if (GetPointerLocalPosition(
                goodFoodParent,
                eventData,
                GetGoodFoodCamera(),
                out Vector2 pointerPosition))
            {
                goodFoodRect.anchoredPosition =
                    pointerPosition + goodFoodDragOffset;
            }
        }
        else
        {
            if (badFood == null ||
                !badFood.isDragging ||
                badFood.isAnimating)
                return;

            if (GetPointerLocalPosition(
                badFood.originalParent,
                eventData,
                GetBadFoodCamera(badFood),
                out Vector2 pointerPosition))
            {
                badFood.foodRect.anchoredPosition =
                    pointerPosition + badFood.dragOffset;
            }
        }
    }

    //====================================================
    // END DRAG
    //====================================================

    private void EndDrag(
        bool isGoodFood,
        BadFood badFood,
        PointerEventData eventData)
    {
        if (isGoodFood)
        {
            if (!goodFoodDragging)
                return;

            goodFoodDragging = false;

            if (IsTouchingTarget(goodFoodRect))
            {
                if (snapGoodFoodToTarget)
                    goodFoodRect.position = targetArea.position;

                // Play good food SFX.
                PlayFoodSFX(goodFoodSFX);

                StartCoroutine(CompleteGoodFood());
            }
            else
            {
                goodFoodRect.anchoredPosition =
                    goodFoodOriginalPosition;
            }
        }
        else
        {
            if (badFood == null || !badFood.isDragging)
                return;

            badFood.isDragging = false;

            bool touchedTarget = IsTouchingTarget(badFood.foodRect);

            // Return bad food to its original position.
            if (snapBadFoodBack)
            {
                badFood.foodRect.anchoredPosition =
                    badFood.originalPosition;
            }

            if (touchedTarget)
            {
                // Play shared bad food SFX.
                PlayFoodSFX(badFoodSFX);

                StartCoroutine(PlayBadFoodFeedback(badFood));
            }
        }
    }

    //====================================================
    // AUDIO MANAGER SFX
    //====================================================

    private void PlayFoodSFX(AudioClip clip)
    {
        if (clip == null)
            return;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(clip);
        }
        else
        {
            Debug.LogWarning(
                "[GiveMotherFoodGame] AudioManager instance not found."
            );
        }
    }

    //====================================================
    // GOOD FOOD COMPLETION
    //====================================================

    private IEnumerator CompleteGoodFood()
    {
        if (goodFoodProcessing || goodFoodCompleted)
            yield break;

        goodFoodProcessing = true;

        ApplyObjects(
            goodFoodObjectsToShowAfterTarget,
            goodFoodObjectsToHideAfterTarget
        );

        if (completionDuration > 0f)
        {
            yield return new WaitForSeconds(completionDuration);
        }

        ApplyObjects(
            goodFoodObjectsToShowAfterDuration,
            goodFoodObjectsToHideAfterDuration
        );

        goodFoodCompleted = true;
        goodFoodProcessing = false;

        Debug.Log(
            "[GiveMotherFoodGame] Healthy meal successfully given!"
        );
    }

    //====================================================
    // BAD FOOD FEEDBACK
    //====================================================

    private IEnumerator PlayBadFoodFeedback(BadFood food)
    {
        if (food.isAnimating)
            yield break;

        food.isAnimating = true;

        // Enable bad-food feedback objects.
        ApplyObjects(
            food.badFoodObjectsToShow,
            food.badFoodObjectsToHide
        );

        // Enable and animate the nested Wrong object.
        if (food.wrongGameObject != null)
        {
            RectTransform wrongRect =
                food.wrongGameObject.GetComponent<RectTransform>();

            if (wrongRect != null)
            {
                yield return StartCoroutine(
                    PlayWrongShakeAnimation(food, wrongRect)
                );
            }
            else
            {
                Debug.LogWarning(
                    "[GiveMotherFoodGame] Wrong GameObject needs a RectTransform: " +
                    food.wrongGameObject.name
                );
            }
        }
        else
        {
            yield return new WaitForSecondsRealtime(
                Mathf.Max(0.01f, food.animationDuration)
            );
        }

        // Reverse bad-food feedback objects.
        ApplyObjects(
            food.badFoodObjectsToHide,
            food.badFoodObjectsToShow
        );

        food.isAnimating = false;
    }

    //====================================================
    // WRONG FOOD SHAKE ANIMATION
    //====================================================

    private IEnumerator PlayWrongShakeAnimation(
        BadFood food,
        RectTransform wrongRect)
    {
        food.wrongGameObject.SetActive(true);

        Quaternion originalRotation = wrongRect.localRotation;

        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, food.animationDuration);

        float angle = food.shakeAngle;
        int cycles = Mathf.Max(1, food.shakeCycles);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsed / duration);
            float fade = 1f - progress;

            float shake = Mathf.Sin(
                progress * cycles * Mathf.PI * 2f
            ) * angle * fade;

            wrongRect.localRotation =
                originalRotation * Quaternion.Euler(0f, 0f, shake);

            yield return null;
        }

        wrongRect.localRotation = originalRotation;

        food.wrongGameObject.SetActive(false);
    }

    //====================================================
    // APPLY SHOW AND HIDE ARRAYS
    //====================================================

    private void ApplyObjects(
        GameObject[] objectsToShow,
        GameObject[] objectsToHide)
    {
        if (objectsToHide != null)
        {
            foreach (GameObject obj in objectsToHide)
            {
                if (obj != null)
                    obj.SetActive(false);
            }
        }

        if (objectsToShow != null)
        {
            foreach (GameObject obj in objectsToShow)
            {
                if (obj != null)
                    obj.SetActive(true);
            }
        }
    }

    //====================================================
    // ACTUAL UI OBJECT OVERLAP
    //====================================================

    private bool IsTouchingTarget(RectTransform draggable)
    {
        if (draggable == null || targetArea == null)
            return false;

        draggable.GetWorldCorners(draggableCorners);
        targetArea.GetWorldCorners(targetCorners);

        Camera eventCamera = GetTargetCamera();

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
    // POINTER POSITION
    //====================================================

    private bool GetPointerLocalPosition(
        RectTransform parent,
        PointerEventData eventData,
        Camera eventCamera,
        out Vector2 localPosition)
    {
        return RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parent,
            eventData.position,
            eventCamera,
            out localPosition
        );
    }

    //====================================================
    // CAMERAS
    //====================================================

    private Camera GetGoodFoodCamera()
    {
        return GetCanvasCamera(goodFoodCanvas);
    }

    private Camera GetBadFoodCamera(BadFood food)
    {
        return GetCanvasCamera(food.parentCanvas);
    }

    private Camera GetCanvasCamera(Canvas canvas)
    {
        if (canvas == null ||
            canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            return null;

        return canvas.worldCamera;
    }

    private Camera GetTargetCamera()
    {
        Canvas canvas = targetArea != null
            ? targetArea.GetComponentInParent<Canvas>()
            : null;

        if (canvas == null)
            return null;

        canvas = canvas.rootCanvas;

        if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            return null;

        return canvas.worldCamera;
    }

    //====================================================
    // RESET
    //====================================================

    public void ResetGame()
    {
        StopAllCoroutines();

        goodFoodCompleted = false;
        goodFoodProcessing = false;
        goodFoodDragging = false;

        if (goodFoodRect != null)
        {
            goodFoodRect.anchoredPosition =
                goodFoodOriginalPosition;
        }

        foreach (BadFood food in badFoods)
        {
            if (food == null)
                continue;

            food.isDragging = false;
            food.isAnimating = false;

            if (food.foodRect != null)
            {
                food.foodRect.anchoredPosition =
                    food.originalPosition;
            }

            if (food.wrongGameObject != null)
            {
                RectTransform wrongRect =
                    food.wrongGameObject.GetComponent<RectTransform>();

                if (wrongRect != null)
                    wrongRect.localRotation = Quaternion.identity;

                food.wrongGameObject.SetActive(false);
            }

            ApplyObjects(
                food.badFoodObjectsToHide,
                food.badFoodObjectsToShow
            );
        }
    }
}
