
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AfterAnimation : MonoBehaviour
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

    [Header("ACTION TYPE")]
    public ActionType actionType = ActionType.GameObject;

    // =========================================================
    // ANIMATOR SETTINGS
    // =========================================================

    [Header("ANIMATOR SETTINGS")]
    [Tooltip("Animator whose animation completion will trigger the action.")]
    public Animator animator;

    [Tooltip("Wait for the current animation to finish.")]
    public bool waitForAnimation = true;

    // =========================================================
    // GAMEOBJECT TRANSITION
    // =========================================================

    [Header("GAMEOBJECTS TO SHOW")]
    public GameObject[] gameObjectsToShow;

    [Header("GAMEOBJECTS TO HIDE")]
    public GameObject[] gameObjectsToHide;

    // =========================================================
    // NEXT SCENE
    // =========================================================

    [Header("NEXT SCENE")]
    public string nextSceneName = "";

    // =========================================================
    // VARIABLES
    // =========================================================

    private Coroutine animationCoroutine;
    private bool actionExecuted;

    // =========================================================
    // ON ENABLE
    // =========================================================

    private void OnEnable()
    {
        actionExecuted = false;

        if (animator == null)
        {
            Debug.LogError(
                "AfterAnimation: Animator is not assigned!",
                this
            );

            return;
        }

        animationCoroutine = StartCoroutine(
            WaitForAnimation()
        );
    }

    // =========================================================
    // ON DISABLE
    // =========================================================

    private void OnDisable()
    {
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
            animationCoroutine = null;
        }
    }

    // =========================================================
    // WAIT FOR ANIMATION
    // =========================================================

    private IEnumerator WaitForAnimation()
    {
        // Wait until the Animator starts playing.
        while (!animator.isActiveAndEnabled ||
               animator.GetCurrentAnimatorStateInfo(0).length <= 0f)
        {
            yield return null;
        }

        // Wait for the animation to finish.
        while (animator.IsInTransition(0))
        {
            yield return null;
        }

        AnimatorStateInfo stateInfo =
            animator.GetCurrentAnimatorStateInfo(0);

        int currentStateHash = stateInfo.fullPathHash;

        while (true)
        {
            yield return null;

            if (!animator.isActiveAndEnabled)
                yield break;

            if (animator.IsInTransition(0))
                continue;

            stateInfo = animator.GetCurrentAnimatorStateInfo(0);

            // Check if Animator changed to another state.
            if (stateInfo.fullPathHash != currentStateHash)
                break;

            // Wait until animation reaches its end.
            if (stateInfo.normalizedTime >= 1f)
                break;
        }

        if (actionExecuted)
            yield break;

        actionExecuted = true;

        ExecuteAction();

        animationCoroutine = null;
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
        // Hide objects first.
        if (gameObjectsToHide != null)
        {
            foreach (GameObject obj in gameObjectsToHide)
            {
                if (obj != null)
                    obj.SetActive(false);
            }
        }

        // Show objects.
        if (gameObjectsToShow != null)
        {
            foreach (GameObject obj in gameObjectsToShow)
            {
                if (obj != null)
                    obj.SetActive(true);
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
                "AfterAnimation: Next Scene Name is empty!",
                this
            );

            return;
        }

        SceneManager.LoadScene(nextSceneName);
    }
}
