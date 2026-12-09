using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class Scene3GameManager : MonoBehaviour
{
    // =========================================================
    // MINI-GAME 1: ALCOHOL
    // =========================================================

    [Header("ALCOHOL MINI-GAME")]
    public GameObject alcoholParent;
    public GameObject alcoholImage;

    [Tooltip("These GameObjects are enabled when the Alcohol mini-game starts.")]
    public GameObject[] alcoholObjectsToShow;

    [Tooltip("These GameObjects are disabled when the Alcohol mini-game starts.")]
    public GameObject[] alcoholObjectsToHide;


    // =========================================================
    // MINI-GAME 2: SYRINGE
    // =========================================================

    [Header("SYRINGE MINI-GAME")]
    public GameObject syringeParent;
    public GameObject syringeImage;

    [Tooltip("These GameObjects are enabled when the Syringe mini-game starts.")]
    public GameObject[] syringeObjectsToShow;

    [Tooltip("These GameObjects are disabled when the Syringe mini-game starts.")]
    public GameObject[] syringeObjectsToHide;


    // =========================================================
    // MINI-GAME 3: BANDAGE
    // =========================================================

    [Header("BANDAGE MINI-GAME")]
    public GameObject bandageParent;
    public GameObject bandageImage;

    [Tooltip("These GameObjects are enabled when the Bandage mini-game starts.")]
    public GameObject[] bandageObjectsToShow;

    [Tooltip("These GameObjects are disabled when the Bandage mini-game starts.")]
    public GameObject[] bandageObjectsToHide;


    // =========================================================
    // FINISH
    // =========================================================

    [Header("FINISH")]
    public GameObject popupPanel;

    [Header("SCENE TRANSITION")]
    public string nextSceneName;

    private int currentMiniGame = 0;
    private bool sceneFinished = false;

    private const int AlcoholMiniGame = 0;
    private const int SyringeMiniGame = 1;
    private const int BandageMiniGame = 2;


    // =========================================================
    // START
    // =========================================================

    private void Start()
    {
        SetActiveIfAssigned(alcoholParent, false);
        SetActiveIfAssigned(syringeParent, false);
        SetActiveIfAssigned(bandageParent, false);
        SetActiveIfAssigned(popupPanel, false);

        // Begin the first mini-game without dialogue.
        StartMiniGame(AlcoholMiniGame);
    }


    // =========================================================
    // START MINI-GAME + APPLY SHOW/HIDE ARRAYS
    // =========================================================

    private void StartMiniGame(int miniGameIndex)
    {
        if (sceneFinished)
            return;

        currentMiniGame = miniGameIndex;

        switch (miniGameIndex)
        {
            case AlcoholMiniGame:
                ApplyShowHide(alcoholObjectsToShow, alcoholObjectsToHide);
                SetActiveIfAssigned(alcoholParent, true);
                SetActiveIfAssigned(alcoholImage, true);
                Debug.Log("[Scene3GameManager] Alcohol mini-game started.");
                break;

            case SyringeMiniGame:
                ApplyShowHide(syringeObjectsToShow, syringeObjectsToHide);
                SetActiveIfAssigned(syringeParent, true);
                SetActiveIfAssigned(syringeImage, true);
                Debug.Log("[Scene3GameManager] Syringe mini-game started.");
                break;

            case BandageMiniGame:
                ApplyShowHide(bandageObjectsToShow, bandageObjectsToHide);
                SetActiveIfAssigned(bandageParent, true);
                SetActiveIfAssigned(bandageImage, true);
                Debug.Log("[Scene3GameManager] Bandage mini-game started.");
                break;

            default:
                CompleteAllMiniGames();
                break;
        }
    }


    private void ApplyShowHide(GameObject[] objectsToShow, GameObject[] objectsToHide)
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


    // =========================================================
    // MINI-GAME COMPLETION CALLBACKS
    // Keep these names for existing Unity Button/Event references.
    // =========================================================

    public void AlcoholCompleted()
    {
        if (currentMiniGame != AlcoholMiniGame || sceneFinished)
            return;

        SetActiveIfAssigned(alcoholParent, false);
        SetActiveIfAssigned(alcoholImage, false);
        StartMiniGame(SyringeMiniGame);
    }

    public void SyringeCompleted()
    {
        if (currentMiniGame != SyringeMiniGame || sceneFinished)
            return;

        SetActiveIfAssigned(syringeParent, false);
        SetActiveIfAssigned(syringeImage, false);
        StartMiniGame(BandageMiniGame);
    }

    public void BandageCompleted()
    {
        if (currentMiniGame != BandageMiniGame || sceneFinished)
            return;

        SetActiveIfAssigned(bandageParent, false);
        SetActiveIfAssigned(bandageImage, false);
        CompleteAllMiniGames();
    }


    // =========================================================
    // COMPLETE
    // =========================================================

    private void CompleteAllMiniGames()
    {
        sceneFinished = true;

        SetActiveIfAssigned(alcoholParent, false);
        SetActiveIfAssigned(syringeParent, false);
        SetActiveIfAssigned(bandageParent, false);
        SetActiveIfAssigned(popupPanel, true);

        Debug.Log("[Scene3GameManager] All mini-games completed.");
    }


    // =========================================================
    // HELPERS
    // =========================================================

    private void SetActiveIfAssigned(GameObject obj, bool active)
    {
        if (obj != null)
            obj.SetActive(active);
    }


    // =========================================================
    // FINISH SCENE
    // =========================================================

    public void FinishScene()
    {
        if (popupPanel != null)
            popupPanel.SetActive(false);

        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogWarning("[Scene3GameManager] Next Scene Name is empty!", this);
            return;
        }

        SceneManager.LoadScene(nextSceneName);
    }
}
