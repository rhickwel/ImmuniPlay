using UnityEngine;
using UnityEngine.EventSystems;

public class BabyBagDropZone : MonoBehaviour, IDropHandler
{
    [Header("References")]
    [SerializeField] private ItemDescPanel itemDescPanel;
    [SerializeField] private WrongItemFeedback wrongFeedback;

    [Header("Wrong Item SFX")]
    [SerializeField] private AudioClip wrongItemSFX;
    [Range(0f, 1f)]
    [SerializeField] private float wrongItemSFXVolume = 1f;

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null)
            return;

        DraggableItem item =
            eventData.pointerDrag.GetComponent<DraggableItem>();

        if (item == null)
            return;

        if (item.isCorrectItem)
        {
            Debug.Log("Correct item: " + item.gameObject.name);

            // Only display the description.
            // Checklist completion happens when Take is clicked.
            if (itemDescPanel != null)
            {
                itemDescPanel.Show(item);
            }
            else
            {
                Debug.LogError(
                    "BabyBagDropZone: Item Desc Panel is not assigned!");
            }
        }
        else
        {
            Debug.Log("Wrong item: " + item.gameObject.name);

            item.ReturnToStart();

            if (wrongFeedback != null)
            {
                wrongFeedback.ShowX();

                if (wrongItemSFX != null && AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlaySFX(
                        wrongItemSFX,
                        wrongItemSFXVolume
                    );
                }
            }
            else
            {
                Debug.LogError(
                    "BabyBagDropZone: Wrong Feedback is not assigned!");
            }
        }
    }
}