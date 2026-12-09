
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionUnlock : MonoBehaviour
{
    [SerializeField] private GameObject requiredObject;
    [SerializeField] private string targetSceneName;

    private void Update()
    {
        if (requiredObject != null && requiredObject.activeInHierarchy)
        {
            SceneManager.LoadScene(targetSceneName);
        }
    }
}
