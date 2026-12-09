
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FeedingController : MonoBehaviour
{
    [Header("SPOONS")]
    [SerializeField] private SpoonDrag spoon1;
    [SerializeField] private SpoonDrag spoon2;

    [Header("BABY")]
    [SerializeField] private GameObject plateTarget;
    [SerializeField] private GameObject babyMouthClose;
    [SerializeField] private GameObject babyMouthOpen;

    [Header("PLATES")]
    [SerializeField] private GameObject[] plates;

    // =====================================================
    // AFTER FEEDING IS DONE
    // =====================================================

    [Header("AFTER DONE - SHOW")]
    [Tooltip("GameObjects to activate when feeding is completed.")]
    [SerializeField] private GameObject[] gameObjectsToShowAfterDone;

    [Header("AFTER DONE - HIDE")]
    [Tooltip("GameObjects to deactivate when feeding is completed.")]
    [SerializeField] private GameObject[] gameObjectsToHideAfterDone;

    // =====================================================
    // NEXT SCENE
    // =====================================================

    [Header("NEXT SCENE")]
    [Tooltip("Scene to load after the completion delay.")]
    [SerializeField] private string nextSceneName = "";

    [Tooltip("Time to wait before loading the next scene.")]
    [Min(0f)]
    [SerializeField] private float nextSceneDelay = 3f;

    // =====================================================
    // VARIABLES
    // =====================================================

    private int current = 0;
    private bool feedingCompleted = false;

    // =====================================================
    // START
    // =====================================================

    private void Start()
    {
        spoon1.Dropped += OnSpoon1DroppedOnPlate;
        spoon2.Dropped += OnSpoon2DroppedOnMouth;
    }

    private void OnDestroy()
    {
        if (spoon1 != null)
            spoon1.Dropped -= OnSpoon1DroppedOnPlate;

        if (spoon2 != null)
            spoon2.Dropped -= OnSpoon2DroppedOnMouth;
    }

    //====================================================
    // SPOON 1 -> PLATE
    //====================================================

    private void OnSpoon1DroppedOnPlate()
    {
        if (feedingCompleted)
            return;

        // Reset and disable Spoon1.
        spoon1.ResetPosition();
        spoon1.gameObject.SetActive(false);

        // Hide plate target and closed mouth.
        plateTarget.SetActive(false);
        babyMouthClose.SetActive(false);

        // Check if this is the final plate.
        if (current >= plates.Length - 1)
        {
            // Final plate: proceed to the last feeding.
            spoon2.gameObject.SetActive(true);
            babyMouthOpen.SetActive(true);

            return;
        }

        // Change to the next plate.
        plates[current].SetActive(false);

        current++;

        plates[current].SetActive(true);

        // Enable Spoon2 and open baby's mouth.
        spoon2.gameObject.SetActive(true);
        babyMouthOpen.SetActive(true);
    }

    //====================================================
    // SPOON 2 -> BABY MOUTH
    //====================================================

    private void OnSpoon2DroppedOnMouth()
    {
        if (feedingCompleted)
            return;

        // Reset and disable Spoon2.
        spoon2.ResetPosition();
        spoon2.gameObject.SetActive(false);

        // Close baby's mouth.
        babyMouthOpen.SetActive(false);
        babyMouthClose.SetActive(true);

        // CHECK IF FEEDING IS FINISHED.
        if (current >= plates.Length - 1)
        {
            CompleteFeeding();
            return;
        }

        // Enable Spoon1 and plate target again.
        spoon1.gameObject.SetActive(true);
        plateTarget.SetActive(true);
    }

    //====================================================
    // COMPLETE FEEDING
    //====================================================

    private void CompleteFeeding()
    {
        if (feedingCompleted)
            return;

        feedingCompleted = true;

        Debug.Log("Feeding activity completed!");

        // Hide assigned GameObjects.
        if (gameObjectsToHideAfterDone != null)
        {
            foreach (GameObject obj in gameObjectsToHideAfterDone)
            {
                if (obj != null)
                    obj.SetActive(false);
            }
        }

        // Show assigned GameObjects.
        if (gameObjectsToShowAfterDone != null)
        {
            foreach (GameObject obj in gameObjectsToShowAfterDone)
            {
                if (obj != null)
                    obj.SetActive(true);
            }
        }

        // Ensure baby has a closed mouth during the delay.
        babyMouthOpen.SetActive(false);
        babyMouthClose.SetActive(true);

        // Wait before loading the next scene.
        StartCoroutine(LoadNextSceneAfterDelay());
    }

    //====================================================
    // LOAD NEXT SCENE
    //====================================================

    private IEnumerator LoadNextSceneAfterDelay()
    {
        yield return new WaitForSeconds(nextSceneDelay);

        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogWarning(
                "[FeedingController] Next Scene Name is empty!"
            );

            yield break;
        }

        Debug.Log(
            "[FeedingController] Loading scene: " + nextSceneName
        );

        SceneManager.LoadScene(nextSceneName);
    }
}
