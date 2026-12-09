using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartSceneButton : MonoBehaviour
{
    public void RestartScene()
    {
        if (SaveManager.Instance != null)
        {
            string savedScene = SaveManager.Instance.CurrentSave.currentScene;

            if (!string.IsNullOrEmpty(savedScene))
            {
                Debug.Log("[RestartSceneButton] Reloading saved scene: " + savedScene);
                SceneManager.LoadScene(savedScene);
                return;
            }
        }

        // Fallback if SaveManager doesn't exist
        // or currentScene is empty
        string activeScene = SceneManager.GetActiveScene().name;

        Debug.Log("[RestartSceneButton] Reloading active scene: " + activeScene);
        SceneManager.LoadScene(activeScene);
    }
}