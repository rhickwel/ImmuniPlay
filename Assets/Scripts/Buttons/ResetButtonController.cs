
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetButtonController : MonoBehaviour
{
    [Header("Confirmation Popup")]
    [SerializeField] private GameObject confirmationPanel;

    public void ShowConfirmation()
    {
        confirmationPanel.SetActive(true);
    }

    public void CancelReset()
    {
        confirmationPanel.SetActive(false);
    }

    public void ConfirmReset()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError("SaveManager not found!");
            return;
        }

        SaveManager.Instance.ResetGameProgress();

        confirmationPanel.SetActive(false);

        // Return to the game's starting scene.
        SceneManager.LoadScene("Scene1");
    }
}
