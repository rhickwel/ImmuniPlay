
using UnityEngine;

public class ResetProgressButton : MonoBehaviour
{
    public void ResetProgress()
    {
        SaveManager manager = SaveManager.Instance;

        if (manager == null)
        {
            Debug.LogError("[ResetProgressButton] SaveManager instance not found!");
            return;
        }

        Debug.Log("[ResetProgressButton] Resetting game progress...");

        // Reset ending PlayerPrefs flags.
        EndingManager.ResetEndingFlagsForReplay();

        // Reset saved game progress.
        manager.ResetGameProgress();

        Debug.Log("[ResetProgressButton] Game progress and ending flags reset!");
    }
}
