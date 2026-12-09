using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemDescPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private Button takeButton;
    [SerializeField] private ItemChecklist checklist;

    private DraggableItem currentItem;

    void Awake()
    {
        takeButton.onClick.AddListener(OnTakeClicked);
    }

    public void Show(DraggableItem item)
    {
        if (item == null)
            return;

        currentItem = item;

        descriptionText.text =
            $"{item.GetLocalizedItemName()}: {item.GetLocalizedDescription()}";

        gameObject.SetActive(true);
    }

    private void OnTakeClicked()
    {
        if (currentItem == null)
            return;

        // Check the item only after the player clicks Take
        if (checklist != null)
            checklist.Check(currentItem);

        currentItem.MarkAsPacked();

        currentItem = null;
        gameObject.SetActive(false);
    }
}