
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

// ==========================================
// GROCERY ITEM DATA
// ==========================================

[System.Serializable]
public class GroceryItemData
{
    [Header("Item Information")]
    public string itemName;

    public GameObject itemObject;

    [TextArea(2, 5)]
    public string explanation;

    [Header("Tagalog Explanation")]
    [TextArea(2, 5)]
    public string explanationTagalog;
}

// ==========================================
// CORRECT GROCERY ITEM
// ==========================================

[System.Serializable]
public class CorrectGroceryItem : GroceryItemData
{
    [Header("Checklist")]
    public GameObject checkedIndicator;
}

// ==========================================
// WRONG GROCERY ITEM
// ==========================================

[System.Serializable]
public class WrongGroceryItem : GroceryItemData
{
}


// ==========================================
// GROCERY DROP GAME
// ==========================================

public class GroceryDropGame : MonoBehaviour
{
    // ==========================================
    // GROCERY ITEMS
    // ==========================================

    [Header("CORRECT GROCERY ITEMS")]
    public List<CorrectGroceryItem> correctItems =
        new List<CorrectGroceryItem>();

    [Header("WRONG GROCERY ITEMS")]
    public List<WrongGroceryItem> wrongItems =
        new List<WrongGroceryItem>();


    // ==========================================
    // GROCERY BASKET
    // ==========================================

    [Header("GROCERY BASKET")]
    [SerializeField]
    private RectTransform groceryBasket;


    // ==========================================
    // DROP DETECTION
    // ==========================================

    [Header("DROP DETECTION")]
    [Range(0f, 1f)]
    [SerializeField]
    private float minimumOverlapPercentage = 0.01f;


    // ==========================================
    // CORRECT EXPLANATION
    // ==========================================

    [Header("CORRECT ITEM EXPLANATION")]
    [SerializeField]
    private GameObject correctItemExplanation;

    [SerializeField]
    private RectTransform correctDescPanel;

    [SerializeField]
    private TMP_Text correctExplanationText;

    [SerializeField]
    private Button takeBtn;


    // ==========================================
    // WRONG EXPLANATION
    // ==========================================

    [Header("WRONG ITEM EXPLANATION")]
    [SerializeField]
    private GameObject wrongItemExplainPanel;

    [SerializeField]
    private RectTransform wrongDescPanel;

    [SerializeField]
    private TMP_Text wrongExplanationText;

    [SerializeField]
    private Button wrongItemContinueBtn;


    // ==========================================
    // AUDIO SETTINGS
    // ==========================================

    [Header("GROCERY SFX")]
    [SerializeField]
    private AudioClip correctItemSFX;

    [SerializeField]
    private AudioClip wrongItemSFX;


    // ==========================================
    // COMPLETION SETTINGS
    // ==========================================

    [Header("GAME COMPLETION")]

    [Tooltip("These GameObjects will become active when all correct items are collected.")]
    [SerializeField]
    private GameObject[] objectsToShowOnCompletion;

    [Tooltip("These GameObjects will become inactive when all correct items are collected.")]
    [SerializeField]
    private GameObject[] objectsToHideOnCompletion;

    [SerializeField]
    private bool completionTriggered = false;


    // ==========================================
    // DESCRIPTION PANEL SETTINGS
    // ==========================================

    [Header("DESCRIPTION PANEL AUTO RESIZE")]
    [SerializeField]
    private float minimumPanelHeight = 120f;

    [SerializeField]
    private float minimumTextHeight = 30f;


    // ==========================================
    // GAME PROGRESS
    // ==========================================

    [Header("GAME PROGRESS")]
    [SerializeField]
    private int correctItemsCollected = 0;

    private GroceryDragItem currentItem;

    private bool isWaitingForExplanation = false;

    private LanguageManager.Language lastDisplayedLanguage;

    public bool CanDrag
    {
        get { return !isWaitingForExplanation && !completionTriggered; }
    }


    // ==========================================
    // AWAKE
    // ==========================================

    private void Awake()
    {
        if (correctItemExplanation != null)
            correctItemExplanation.SetActive(false);

        if (wrongItemExplainPanel != null)
            wrongItemExplainPanel.SetActive(false);
    }

    private void Update()
    {
        if (LanguageManager.Instance == null || currentItem == null || !isWaitingForExplanation)
            return;

        LanguageManager.Language currentLanguage = LanguageManager.Instance.CurrentLanguage;
        if (currentLanguage != lastDisplayedLanguage)
        {
            RefreshCurrentExplanation();
            lastDisplayedLanguage = currentLanguage;
        }
    }

    private string GetItemExplanation(GroceryItemData item)
    {
        if (item == null)
            return string.Empty;

        bool isFilipino = LanguageManager.Instance != null &&
            LanguageManager.Instance.CurrentLanguage == LanguageManager.Language.Filipino;

        if (isFilipino && !string.IsNullOrWhiteSpace(item.explanationTagalog))
            return item.explanationTagalog;

        return item.explanation;
    }

    private void RefreshCurrentExplanation()
    {
        if (currentItem == null)
            return;

        if (currentItem.IsCorrect)
        {
            if (correctExplanationText != null)
                correctExplanationText.text = GetItemExplanation(currentItem.ItemData);

            ResizeDescriptionPanel(correctDescPanel, correctExplanationText, takeBtn);
        }
        else
        {
            if (wrongExplanationText != null)
                wrongExplanationText.text = GetItemExplanation(currentItem.ItemData);

            ResizeDescriptionPanel(wrongDescPanel, wrongExplanationText, wrongItemContinueBtn);
        }
    }


    // ==========================================
    // START
    // ==========================================

    private void Start()
    {
        InitializeItems();

        if (takeBtn != null)
            takeBtn.onClick.AddListener(TakeCorrectItem);
        else
            Debug.LogError("TakeBtn is not assigned!");

        if (wrongItemContinueBtn != null)
            wrongItemContinueBtn.onClick.AddListener(ReturnWrongItem);
        else
            Debug.LogError("Wrong Item Continue Button is not assigned!");

        SetupDescriptionPanel(
            correctDescPanel,
            correctExplanationText
        );

        SetupDescriptionPanel(
            wrongDescPanel,
            wrongExplanationText
        );
    }


    private void OnDestroy()
    {
        if (takeBtn != null)
            takeBtn.onClick.RemoveListener(TakeCorrectItem);

        if (wrongItemContinueBtn != null)
            wrongItemContinueBtn.onClick.RemoveListener(ReturnWrongItem);
    }


    // ==========================================
    // INITIALIZE ITEMS
    // ==========================================

    private void InitializeItems()
    {
        correctItemsCollected = 0;

        completionTriggered = false;

        currentItem = null;

        isWaitingForExplanation = false;

        foreach (CorrectGroceryItem item in correctItems)
        {
            SetupItem(item, true);

            if (item.checkedIndicator != null)
                item.checkedIndicator.SetActive(false);
            else
                Debug.LogWarning(
                    "Missing Checked indicator: " + item.itemName
                );
        }

        foreach (WrongGroceryItem item in wrongItems)
        {
            SetupItem(item, false);
        }
    }


    private void SetupItem(GroceryItemData item, bool isCorrect)
    {
        if (item.itemObject == null)
        {
            Debug.LogWarning(
                "Missing grocery object: " + item.itemName
            );
            return;
        }

        Image image = item.itemObject.GetComponent<Image>();

        if (image == null)
        {
            Debug.LogError(
                item.itemName + " needs an Image component!"
            );
            return;
        }

        image.raycastTarget = true;

        GroceryDragItem dragItem =
            item.itemObject.GetComponent<GroceryDragItem>();

        if (dragItem == null)
            dragItem = item.itemObject.AddComponent<GroceryDragItem>();

        dragItem.Initialize(this, item, isCorrect);
    }


    // ==========================================
    // AUDIO MANAGER
    // ==========================================

    private void PlayGrocerySFX(AudioClip clip)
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
                "AudioManager.Instance is missing!"
            );
        }
    }


    // ==========================================
    // ITEM DROP DETECTION
    // ==========================================

    public void OnItemDropped(GroceryDragItem draggedItem)
    {
        if (draggedItem == null)
            return;

        if (!CanDrag)
        {
            draggedItem.ReturnToOriginalPosition();
            return;
        }

        if (!IsOverBasket(draggedItem.GetRectTransform()))
        {
            draggedItem.ReturnToOriginalPosition();
            return;
        }

        currentItem = draggedItem;

        isWaitingForExplanation = true;

        if (draggedItem.IsCorrect)
        {
            ShowCorrectExplanation(draggedItem);
        }
        else
        {
            ShowWrongExplanation(draggedItem);
        }
    }


    // ==========================================
    // RECTANGLE OVERLAP DETECTION
    // ==========================================

    private bool IsOverBasket(RectTransform itemRect)
    {
        if (groceryBasket == null || itemRect == null)
            return false;

        Canvas canvas =
            groceryBasket.GetComponentInParent<Canvas>();

        Camera cam = null;

        if (canvas != null &&
            canvas.rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            cam = canvas.rootCanvas.worldCamera;
        }

        Rect itemScreenRect = GetScreenRect(itemRect, cam);

        Rect basketScreenRect = GetScreenRect(groceryBasket, cam);

        float overlapLeft = Mathf.Max(
            itemScreenRect.xMin,
            basketScreenRect.xMin
        );

        float overlapRight = Mathf.Min(
            itemScreenRect.xMax,
            basketScreenRect.xMax
        );

        float overlapBottom = Mathf.Max(
            itemScreenRect.yMin,
            basketScreenRect.yMin
        );

        float overlapTop = Mathf.Min(
            itemScreenRect.yMax,
            basketScreenRect.yMax
        );

        if (overlapRight <= overlapLeft ||
            overlapTop <= overlapBottom)
            return false;

        float overlapArea =
            (overlapRight - overlapLeft) *
            (overlapTop - overlapBottom);

        float itemArea =
            itemScreenRect.width *
            itemScreenRect.height;

        if (itemArea <= 0f)
            return false;

        float overlapPercentage = overlapArea / itemArea;

        Debug.Log(
            "Grocery overlap: " +
            (overlapPercentage * 100f).ToString("F1") + "%"
        );

        return overlapPercentage >= minimumOverlapPercentage;
    }


    // ==========================================
    // GET SCREEN RECTANGLE
    // ==========================================

    private Rect GetScreenRect(
        RectTransform rectTransform,
        Camera cam)
    {
        Vector3[] corners = new Vector3[4];

        rectTransform.GetWorldCorners(corners);

        Vector2 min = new Vector2(
            float.MaxValue,
            float.MaxValue
        );

        Vector2 max = new Vector2(
            float.MinValue,
            float.MinValue
        );

        for (int i = 0; i < 4; i++)
        {
            Vector2 point =
                RectTransformUtility.WorldToScreenPoint(
                    cam,
                    corners[i]
                );

            min = Vector2.Min(min, point);

            max = Vector2.Max(max, point);
        }

        return Rect.MinMaxRect(
            min.x,
            min.y,
            max.x,
            max.y
        );
    }


    // ==========================================
    // DESCRIPTION PANEL SETUP
    // ==========================================

    private void SetupDescriptionPanel(
        RectTransform panel,
        TMP_Text descriptionText)
    {
        if (panel == null || descriptionText == null)
            return;

        VerticalLayoutGroup layoutGroup =
            panel.GetComponent<VerticalLayoutGroup>();

        if (layoutGroup == null)
            layoutGroup =
                panel.gameObject.AddComponent<VerticalLayoutGroup>();

        layoutGroup.childControlWidth = true;
        layoutGroup.childControlHeight = true;

        layoutGroup.childForceExpandWidth = true;
        layoutGroup.childForceExpandHeight = false;

        ContentSizeFitter fitter =
            panel.GetComponent<ContentSizeFitter>();

        if (fitter == null)
            fitter =
                panel.gameObject.AddComponent<ContentSizeFitter>();

        fitter.horizontalFit =
            ContentSizeFitter.FitMode.Unconstrained;

        fitter.verticalFit =
            ContentSizeFitter.FitMode.PreferredSize;

        descriptionText.enableWordWrapping = true;

        descriptionText.overflowMode =
            TextOverflowModes.Overflow;

        LayoutElement textLayout =
            descriptionText.GetComponent<LayoutElement>();

        if (textLayout == null)
            textLayout =
                descriptionText.gameObject.AddComponent<LayoutElement>();

        textLayout.flexibleHeight = 0f;
        textLayout.minHeight = minimumTextHeight;
        textLayout.flexibleWidth = 1f;
    }


    // ==========================================
    // RESIZE DESCRIPTION PANEL
    // ==========================================

    private void ResizeDescriptionPanel(
        RectTransform panel,
        TMP_Text descriptionText,
        Button actionButton)
    {
        if (panel == null || descriptionText == null)
            return;

        Canvas.ForceUpdateCanvases();

        VerticalLayoutGroup layoutGroup =
            panel.GetComponent<VerticalLayoutGroup>();

        if (layoutGroup == null)
            return;

        float availableWidth =
            panel.rect.width -
            layoutGroup.padding.left -
            layoutGroup.padding.right;

        if (availableWidth <= 0f)
            return;

        descriptionText.ForceMeshUpdate();

        Vector2 preferredSize =
            descriptionText.GetPreferredValues(
                descriptionText.text,
                availableWidth,
                0f
            );

        float requiredTextHeight =
            Mathf.Max(preferredSize.y, minimumTextHeight);

        LayoutElement textLayout =
            descriptionText.GetComponent<LayoutElement>();

        if (textLayout == null)
            textLayout =
                descriptionText.gameObject.AddComponent<LayoutElement>();

        textLayout.preferredHeight = requiredTextHeight;
        textLayout.minHeight = minimumTextHeight;
        textLayout.flexibleHeight = 0f;

        if (actionButton != null)
        {
            LayoutElement buttonLayout =
                actionButton.GetComponent<LayoutElement>();

            if (buttonLayout == null)
                buttonLayout =
                    actionButton.gameObject.AddComponent<LayoutElement>();

            RectTransform buttonRect =
                actionButton.GetComponent<RectTransform>();

            if (buttonLayout.preferredHeight < 0f &&
                buttonRect != null)
            {
                buttonLayout.preferredHeight =
                    buttonRect.rect.height;
            }

            buttonLayout.flexibleHeight = 0f;
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(panel);

        Canvas.ForceUpdateCanvases();
    }


    // ==========================================
    // SHOW CORRECT EXPLANATION
    // ==========================================

    private void ShowCorrectExplanation(GroceryDragItem item)
    {
        if (correctItemExplanation != null)
            correctItemExplanation.SetActive(true);

        if (wrongItemExplainPanel != null)
            wrongItemExplainPanel.SetActive(false);

        if (correctExplanationText != null)
            correctExplanationText.text = GetItemExplanation(item.ItemData);

        lastDisplayedLanguage = LanguageManager.Instance != null ? LanguageManager.Instance.CurrentLanguage : default;

        ResizeDescriptionPanel(
            correctDescPanel,
            correctExplanationText,
            takeBtn
        );

        // PLAY CORRECT ITEM SFX.
        PlayGrocerySFX(correctItemSFX);

        Debug.Log("Correct item: " + item.ItemData.itemName);
    }


    // ==========================================
    // TAKE CORRECT ITEM
    // ==========================================

    public void TakeCorrectItem()
    {
        if (currentItem == null || !currentItem.IsCorrect)
            return;

        CorrectGroceryItem itemData =
            currentItem.ItemData as CorrectGroceryItem;

        if (itemData == null)
            return;

        // Hide collected grocery image.
        currentItem.gameObject.SetActive(false);

        // Activate corresponding checklist indicator.
        if (itemData.checkedIndicator != null)
            itemData.checkedIndicator.SetActive(true);

        correctItemsCollected++;

        Debug.Log(
            "Correct items collected: " +
            correctItemsCollected +
            "/" + correctItems.Count
        );

        // Hide explanation.
        if (correctItemExplanation != null)
            correctItemExplanation.SetActive(false);

        currentItem = null;

        isWaitingForExplanation = false;

        // CHECK GAME COMPLETION.
        CheckGameCompletion();
    }


    // ==========================================
    // GAME COMPLETION
    // ==========================================

    private void CheckGameCompletion()
    {
        if (completionTriggered)
            return;

        if (correctItems.Count == 0)
            return;

        if (correctItemsCollected < correctItems.Count)
            return;

        // Prevent completion from running more than once.
        completionTriggered = true;

        Debug.Log("GROCERY MINI-GAME COMPLETED!");

        // ======================================
        // SHOW GAMEOBJECTS
        // ======================================

        if (objectsToShowOnCompletion != null)
        {
            foreach (GameObject obj in objectsToShowOnCompletion)
            {
                if (obj != null)
                    obj.SetActive(true);
            }
        }

        // ======================================
        // HIDE GAMEOBJECTS
        // ======================================

        if (objectsToHideOnCompletion != null)
        {
            foreach (GameObject obj in objectsToHideOnCompletion)
            {
                if (obj != null)
                    obj.SetActive(false);
            }
        }

        Debug.Log("Grocery completion objects updated!");
    }


    // ==========================================
    // SHOW WRONG EXPLANATION
    // ==========================================

    private void ShowWrongExplanation(GroceryDragItem item)
    {
        if (wrongItemExplainPanel != null)
            wrongItemExplainPanel.SetActive(true);

        if (correctItemExplanation != null)
            correctItemExplanation.SetActive(false);

        if (wrongExplanationText != null)
            wrongExplanationText.text = GetItemExplanation(item.ItemData);

        lastDisplayedLanguage = LanguageManager.Instance != null ? LanguageManager.Instance.CurrentLanguage : default;

        ResizeDescriptionPanel(
            wrongDescPanel,
            wrongExplanationText,
            wrongItemContinueBtn
        );

        // PLAY WRONG ITEM SFX.
        PlayGrocerySFX(wrongItemSFX);

        Debug.Log("Wrong item: " + item.ItemData.itemName);
    }


    // ==========================================
    // RETURN WRONG ITEM
    // ==========================================

    public void ReturnWrongItem()
    {
        if (currentItem == null || currentItem.IsCorrect)
            return;

        currentItem.ReturnToOriginalPosition();

        if (wrongItemExplainPanel != null)
            wrongItemExplainPanel.SetActive(false);

        currentItem = null;

        isWaitingForExplanation = false;
    }


    // ==========================================
    // PROGRESS
    // ==========================================

    public int GetCorrectItemsCollected()
    {
        return correctItemsCollected;
    }

    public int GetTotalCorrectItems()
    {
        return correctItems.Count;
    }

    public bool IsGameCompleted()
    {
        return completionTriggered;
    }
}


// ==================================================
// GROCERY DRAG ITEM
// ==================================================

public class GroceryDragItem : MonoBehaviour,
    IPointerDownHandler,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    private GroceryDropGame gameManager;

    public GroceryItemData ItemData { get; private set; }

    public bool IsCorrect { get; private set; }

    private RectTransform rectTransform;

    private RectTransform canvasRect;

    private Canvas rootCanvas;

    private CanvasGroup canvasGroup;

    private Transform originalParent;

    private Vector2 originalAnchoredPosition;

    private Vector3 originalLocalScale;

    private Quaternion originalLocalRotation;

    private int originalSiblingIndex;

    private Camera dragCamera;

    private bool isDragging;


    // ==========================================
    // INITIALIZE
    // ==========================================

    public void Initialize(
        GroceryDropGame manager,
        GroceryItemData itemData,
        bool isCorrect)
    {
        gameManager = manager;

        ItemData = itemData;

        IsCorrect = isCorrect;

        rectTransform = GetComponent<RectTransform>();

        Canvas parentCanvas =
            GetComponentInParent<Canvas>();

        if (parentCanvas == null)
        {
            Debug.LogError(
                ItemData.itemName + " is not inside a Canvas!"
            );
            return;
        }

        rootCanvas = parentCanvas.rootCanvas;

        canvasRect = rootCanvas.transform as RectTransform;

        if (rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            dragCamera = rootCanvas.worldCamera;

        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        canvasGroup.blocksRaycasts = true;

        SaveOriginalPosition();
    }


    // ==========================================
    // SAVE ORIGINAL POSITION
    // ==========================================

    private void SaveOriginalPosition()
    {
        originalParent = transform.parent;

        originalAnchoredPosition =
            rectTransform.anchoredPosition;

        originalLocalScale = transform.localScale;

        originalLocalRotation = transform.localRotation;

        originalSiblingIndex = transform.GetSiblingIndex();
    }


    // ==========================================
    // GET RECT TRANSFORM
    // ==========================================

    public RectTransform GetRectTransform()
    {
        return rectTransform;
    }


    // ==========================================
    // POINTER DOWN
    // ==========================================

    public void OnPointerDown(PointerEventData eventData)
    {
    }


    // ==========================================
    // BEGIN DRAG
    // ==========================================

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (gameManager == null || !gameManager.CanDrag)
            return;

        if (canvasRect == null)
            return;

        SaveOriginalPosition();

        isDragging = true;

        transform.SetParent(canvasRect, true);

        transform.SetAsLastSibling();

        canvasGroup.blocksRaycasts = false;
    }


    // ==========================================
    // DRAG
    // ==========================================

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging)
            return;

        Vector3 worldPosition;

        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
            canvasRect,
            eventData.position,
            dragCamera,
            out worldPosition))
        {
            rectTransform.position = worldPosition;
        }
    }


    // ==========================================
    // END DRAG
    // ==========================================

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isDragging)
            return;

        isDragging = false;

        canvasGroup.blocksRaycasts = true;

        if (gameManager != null)
            gameManager.OnItemDropped(this);
        else
            ReturnToOriginalPosition();
    }


    // ==========================================
    // RETURN TO ORIGINAL POSITION
    // ==========================================

    public void ReturnToOriginalPosition()
    {
        if (originalParent == null)
            return;

        transform.SetParent(originalParent, false);

        rectTransform.anchoredPosition =
            originalAnchoredPosition;

        transform.localScale = originalLocalScale;

        transform.localRotation = originalLocalRotation;

        transform.SetSiblingIndex(originalSiblingIndex);

        if (canvasGroup != null)
            canvasGroup.blocksRaycasts = true;
    }
}
