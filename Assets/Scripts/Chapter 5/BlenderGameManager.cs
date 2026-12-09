using UnityEngine;

/// Attach to MiniGame6/GameManager.
/// Each BlenderVeggieDrop calls OnVeggieDropped() when a veggie lands in the blender.
/// When all 3 veggies are in, MiniGame6 is deactivated and MiniGame7 is activated.
public class BlenderGameManager : MonoBehaviour
{
    [Header("Mini-Game Root Objects")]
    [Tooltip("The MiniGame6 root GameObject (parent of this manager)")]
    [SerializeField] GameObject miniGame6;

    [Tooltip("The MiniGame7 root GameObject (inactive at start)")]
    [SerializeField] GameObject miniGame7;

    [Header("Settings")]
    [SerializeField] int requiredCount = 3;

    // ── state ────────────────────────────────────────────────────────────────
    int  _count;
    bool _done;

    void OnEnable()
    {
        _count = 0;
        _done  = false;
    }

    // Called by each BlenderVeggieDrop on a successful drop.
    public void OnVeggieDropped()
    {
        if (_done) return;

        _count++;
        Debug.Log($"[BlenderGameManager] Veggies in blender: {_count}/{requiredCount}");

        if (_count >= requiredCount)
        {
            _done = true;
            CompleteMinigame();
        }
    }

    void CompleteMinigame()
    {
        Debug.Log("[BlenderGameManager] All veggies dropped – switching to MiniGame7.");

        if (miniGame7 != null)
            miniGame7.SetActive(true);

        // Deactivate MiniGame6 last so MiniGame7 is ready first
        if (miniGame6 != null)
            miniGame6.SetActive(false);
    }
}
