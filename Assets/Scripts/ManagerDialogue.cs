using UnityEngine;

public class ManagerDialogue : MonoBehaviour
{
    [Header("Alcohol Mini-Game")]
    public GameObject alcoholParent;
    public GameObject alcoholImage;

    [Tooltip("GameObjects to enable when the mini-game starts.")]
    public GameObject[] objectsToShow;

    [Tooltip("GameObjects to disable when the mini-game starts.")]
    public GameObject[] objectsToHide;

    private bool miniGameStarted;
    private bool miniGameCompleted;

    private void Start()
    {
        // Start with the mini-game and its related image hidden.
        SetActiveIfAssigned(alcoholParent, false);
        SetActiveIfAssigned(alcoholImage, false);

        // Apply the show/hide setup without dialogue.
        ApplyShowHideArrays();

        // Start the mini-game.
        SetActiveIfAssigned(alcoholParent, true);
        SetActiveIfAssigned(alcoholImage, true);
        miniGameStarted = true;
    }

    private void ApplyShowHideArrays()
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

    public void AlcoholCompleted()
    {
        if (!miniGameStarted || miniGameCompleted)
            return;

        miniGameCompleted = true;

        SetActiveIfAssigned(alcoholParent, false);
        SetActiveIfAssigned(alcoholImage, false);

        Debug.Log("[ManagerDialogue] Alcohol mini-game completed.");
    }

    // Kept for any existing Unity Button or EventTrigger references.
    // It no longer advances or displays dialogue.
    public void ContinueDialogue()
    {
        Debug.Log("[ManagerDialogue] Dialogue has been removed; ContinueDialogue does nothing.");
    }

    public void AdvanceDialogue()
    {
        Debug.Log("[ManagerDialogue] Dialogue has been removed; AdvanceDialogue does nothing.");
    }

    private void SetActiveIfAssigned(GameObject obj, bool active)
    {
        if (obj != null)
            obj.SetActive(active);
    }
}
