
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DelayedActionOnEnable : MonoBehaviour
{
    // =========================================================
    // ACTION TYPE
    // =========================================================

    public enum ActionType
    {
        None,
        GameObject,
        NextScene
    }

    // =========================================================
    // DELAY SETTINGS
    // =========================================================

    [Header("DELAY SETTINGS")]
    [Tooltip("Time to wait after this GameObject becomes enabled.")]
    [Min(0f)]
    public float delayDuration = 2f;

    // =========================================================
    // ACTION SETTINGS
    // =========================================================

    [Header("ACTION TYPE")]
    [Tooltip("Choose what happens after the delay.")]
    public ActionType actionType = ActionType.GameObject;

    // =========================================================
    // GAMEOBJECT TRANSITION
    // =========================================================

    [Header("GAMEOBJECTS TO SHOW")]
    [Tooltip("GameObjects to activate after the delay.")]
    public GameObject[] gameObjectsToShow;

    [Header("GAMEOBJECTS TO HIDE")]
    [Tooltip("GameObjects to deactivate after the delay.")]
    public GameObject[] gameObjectsToHide;

    // =========================================================
    // NEXT SCENE
    // =========================================================

    [Header("NEXT SCENE")]
    [Tooltip("Scene to load after the delay.")]
    public string nextSceneName = "";

    // =========================================================
    // COROUTINE
    // =========================================================

    private Coroutine delayCoroutine;

    // =========================================================
    // ON ENABLE
    // =========================================================

    private void OnEnable()
    {
        // Start the timer whenever this GameObject is enabled.
        delayCoroutine = StartCoroutine(ExecuteAfterDelay());
    }

    // =========================================================
    // ON DISABLE
    // =========================================================

    private void OnDisable()
    {
        // Stop the timer if this GameObject gets disabled.
        if (delayCoroutine != null)
        {
            StopCoroutine(delayCoroutine);
            delayCoroutine = null;
        }
    }

    // =========================================================
    // DELAY
    // =========================================================

    private IEnumerator ExecuteAfterDelay()
    {
        yield return new WaitForSeconds(delayDuration);

        delayCoroutine = null;

        ExecuteAction();
    }

    // =========================================================
    // EXECUTE ACTION
    // =========================================================

    private void ExecuteAction()
    {
        switch (actionType)
        {
            case ActionType.None:
                break;

            case ActionType.GameObject:
                GameObjectTransition();
                break;

            case ActionType.NextScene:
                GoToNextScene();
                break;
        }
    }

    // =========================================================
    // GAMEOBJECT TRANSITION
    // =========================================================

    private void GameObjectTransition()
    {
        // Hide GameObjects first.
        if (gameObjectsToHide != null)
        {
            foreach (GameObject obj in gameObjectsToHide)
            {
                if (obj == null)
                    continue;

                obj.SetActive(false);

                Debug.Log(
                    "DelayedActionOnEnable: Hidden: " + obj.name,
                    this
                );
            }
        }

        // Then show GameObjects.
        if (gameObjectsToShow != null)
        {
            foreach (GameObject obj in gameObjectsToShow)
            {
                if (obj == null)
                    continue;

                obj.SetActive(true);

                Debug.Log(
                    "DelayedActionOnEnable: Shown: " + obj.name,
                    this
                );
            }
        }
    }

    // =========================================================
    // NEXT SCENE
    // =========================================================

    private void GoToNextScene()
    {
        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogError(
                "DelayedActionOnEnable: Next Scene Name is empty!",
                this
            );

            return;
        }

        Debug.Log(
            "DelayedActionOnEnable: Loading scene: " + nextSceneName,
            this
        );

        SceneManager.LoadScene(nextSceneName);
    }
}
