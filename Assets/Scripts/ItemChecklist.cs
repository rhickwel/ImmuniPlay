
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ItemChecklist : MonoBehaviour
{
    [System.Serializable]
    public class ChecklistEntry
    {
        public DraggableItem draggableItem;
        public GameObject checkedObject;
    }

    [Header("Checklist Entries")]
    [SerializeField] private ChecklistEntry[] checklistEntries;
    [SerializeField] private TMP_Text counterText;

    [Header("Completion Objects")]
    [SerializeField] private GameObject[] objectsToShow;
    [SerializeField] private GameObject[] objectsToHide;

    private readonly HashSet<DraggableItem> packedItems =
        new HashSet<DraggableItem>();

    private int packedCount;
    private bool isCompleted;

    private void Awake()
    {
        packedItems.Clear();
        packedCount = 0;
        isCompleted = false;

        // Reset all checklist marks
        foreach (ChecklistEntry entry in checklistEntries)
        {
            if (entry != null && entry.checkedObject != null)
                entry.checkedObject.SetActive(false);
        }

        UpdateCounter();
    }

    public void Check(DraggableItem item)
    {
        if (item == null)
            return;

        // Prevent counting the same item twice
        if (packedItems.Contains(item))
            return;

        foreach (ChecklistEntry entry in checklistEntries)
        {
            if (entry == null || entry.draggableItem == null)
                continue;

            // Match the actual DraggableItem reference
            if (entry.draggableItem == item)
            {
                if (entry.checkedObject == null)
                {
                    Debug.LogWarning(
                        "ItemChecklist: Checked Object is not assigned for " +
                        item.gameObject.name
                    );
                    return;
                }

                packedItems.Add(item);

                entry.checkedObject.SetActive(true);

                packedCount++;

                UpdateCounter();

                CheckCompletion();

                Debug.Log("Checklist checked: " + item.gameObject.name);

                return;
            }
        }

        Debug.LogWarning(
            "ItemChecklist: No checklist entry assigned for " +
            item.gameObject.name
        );
    }

    private void CheckCompletion()
    {
        if (isCompleted)
            return;

        if (packedCount >= checklistEntries.Length &&
            checklistEntries.Length > 0)
        {
            isCompleted = true;

            Debug.Log("Baby bag minigame completed!");

            // Show completion objects
            foreach (GameObject obj in objectsToShow)
            {
                if (obj != null)
                    obj.SetActive(true);
            }

            // Hide minigame objects
            foreach (GameObject obj in objectsToHide)
            {
                if (obj != null)
                    obj.SetActive(false);
            }
        }
    }    

    private void UpdateCounter()
    {
        if (counterText != null)
        {
            counterText.text =
                $"{packedCount} / {checklistEntries.Length} packed";
        }
    }
}
