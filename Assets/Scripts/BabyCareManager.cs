using UnityEngine;
using UnityEngine.SceneManagement;

public class BabyCareManager : MonoBehaviour
{
    // ====================================================
    // THERMOMETER MINI-GAME
    // ====================================================

    [Header("Thermometer Mini-Game")]
    public GameObject thermometerParent;
    public GameObject thermometerImage;

    // ====================================================
    // MILK MINI-GAME
    // ====================================================

    [Header("Milk Mini-Game")]
    public GameObject milkParent;
    public GameObject milkImage;

    // ====================================================
    // TOWEL MINI-GAME
    // ====================================================

    [Header("Towel Mini-Game")]
    public GameObject towelParent;
    public GameObject towelImage;

    [Header("Baby Visuals")]
    public GameObject mainWetBaby;
    public GameObject mainDriedBaby;

    // ====================================================
    // AFTER ALL MINI-GAMES
    // ====================================================

    [Header("After All Mini-Games")]
    [Tooltip("Objects to activate after Thermometer, Towel, and Milk are completed.")]
    public GameObject[] objectsToShowAfterAllMiniGames;

    [Tooltip("Objects to deactivate after Thermometer, Towel, and Milk are completed.")]
    public GameObject[] objectsToHideAfterAllMiniGames;

    [Header("Finish")]
    public GameObject popupPanel;

    [Header("Scene Transition")]
    public string nextSceneName;

    // ====================================================
    // INTERNAL STATE
    // ====================================================

    private enum MiniGame
    {
        None,
        Thermometer,
        Towel,
        Milk,
        Finished
    }

    private MiniGame currentMiniGame = MiniGame.None;

    // ====================================================
    // START
    // ====================================================

    private void Start()
    {
        SetActiveIfAssigned(thermometerParent, false);
        SetActiveIfAssigned(thermometerImage, false);
        SetActiveIfAssigned(milkParent, false);
        SetActiveIfAssigned(milkImage, false);
        SetActiveIfAssigned(towelParent, false);
        SetActiveIfAssigned(towelImage, false);
        SetActiveIfAssigned(popupPanel, false);

        StartThermometerMiniGame();
    }

    // ====================================================
    // MINI-GAME START METHODS
    // ====================================================

    private void StartThermometerMiniGame()
    {
        currentMiniGame = MiniGame.Thermometer;
        SetActiveIfAssigned(thermometerParent, true);
        SetActiveIfAssigned(thermometerImage, true);
        Debug.Log("[BabyCareManager] Thermometer mini-game started.");
    }

    private void StartTowelMiniGame()
    {
        currentMiniGame = MiniGame.Towel;
        SetActiveIfAssigned(towelParent, true);
        SetActiveIfAssigned(towelImage, true);
        Debug.Log("[BabyCareManager] Towel mini-game started.");
    }

    private void StartMilkMiniGame()
    {
        currentMiniGame = MiniGame.Milk;
        SetActiveIfAssigned(milkParent, true);
        SetActiveIfAssigned(milkImage, true);
        Debug.Log("[BabyCareManager] Milk mini-game started.");
    }

    // ====================================================
    // MINI-GAME COMPLETION CALLBACKS
    // Call these from the corresponding mini-game scripts.
    // ====================================================

    public void ThermometerCompleted()
    {
        if (currentMiniGame != MiniGame.Thermometer)
        {
            Debug.LogWarning("[BabyCareManager] ThermometerCompleted called, but Thermometer is not the active mini-game.");
            return;
        }

        SetActiveIfAssigned(thermometerParent, false);
        SetActiveIfAssigned(thermometerImage, false);
        StartTowelMiniGame();
    }

    public void TowelCompleted()
    {
        if (currentMiniGame != MiniGame.Towel)
        {
            Debug.LogWarning("[BabyCareManager] TowelCompleted called, but Towel is not the active mini-game.");
            return;
        }

        SetActiveIfAssigned(towelParent, false);
        SetActiveIfAssigned(towelImage, false);

        // Change the baby visual after the towel mini-game.
        SetActiveIfAssigned(mainWetBaby, false);
        SetActiveIfAssigned(mainDriedBaby, true);

        StartMilkMiniGame();
    }

    public void MilkCompleted()
    {
        if (currentMiniGame != MiniGame.Milk)
        {
            Debug.LogWarning("[BabyCareManager] MilkCompleted called, but Milk is not the active mini-game.");
            return;
        }

        Debug.Log("[BabyCareManager] Milk mini-game completed.");

        SetActiveIfAssigned(milkParent, false);
        SetActiveIfAssigned(milkImage, false);

        CompleteAllMiniGames();
    }

    // ====================================================
    // AFTER ALL MINI-GAMES
    // ====================================================

    private void CompleteAllMiniGames()
    {
        currentMiniGame = MiniGame.Finished;

        SetActiveIfAssigned(thermometerParent, false);
        SetActiveIfAssigned(thermometerImage, false);
        SetActiveIfAssigned(towelParent, false);
        SetActiveIfAssigned(towelImage, false);
        SetActiveIfAssigned(milkParent, false);
        SetActiveIfAssigned(milkImage, false);

        // Hide first, then show. If an object is in both arrays,
        // it will end up active.
        ApplyShowHideArrays(
            objectsToShowAfterAllMiniGames,
            objectsToHideAfterAllMiniGames
        );

        SetActiveIfAssigned(popupPanel, true);

        Debug.Log("[BabyCareManager] All baby-care mini-games completed. After-all arrays applied.");
    }

    private void ApplyShowHideArrays(GameObject[] objectsToShow, GameObject[] objectsToHide)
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

    private void SetActiveIfAssigned(GameObject obj, bool active)
    {
        if (obj != null)
            obj.SetActive(active);
    }

    // ====================================================
    // FINISH SCENE
    // ====================================================

    public void FinishScene()
    {
        SetActiveIfAssigned(popupPanel, false);

        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogWarning("[BabyCareManager] Next scene name is not set!", this);
            return;
        }

        SceneManager.LoadScene(nextSceneName);
    }
}
