using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// Put on the stage root (e.g. MiniGame1).
/// 1) Waits until every object in "Watched" is active (CleanBroccoli, CleanCarrot, CleanPotato).
/// 2) Turns the faucet off: enables "Faucet Off Enable" (SinkClosed), disables "Faucet Off Disable" (SinkOpen),
///    and hides "Faucet Off Also Hide" (TapCue, InvBtn) so the tap cue doesn't reappear.
/// 3) Waits, then enables "Objects To Enable" (MiniGame2) and disables "Objects To Disable" (MiniGame1).
public class AllActiveWatcher : MonoBehaviour
{
    [SerializeField] GameObject[] watched;
    [SerializeField] float checkInterval = 0.2f;

    [Header("1. Turn the faucet off")]
    [SerializeField] float delayBeforeFaucetOff = 0.5f;     // lets the last veggie land first
    [SerializeField] GameObject[] faucetOffEnable;          // e.g. SinkClosed
    [SerializeField] GameObject[] faucetOffDisable;         // e.g. SinkOpen
    [SerializeField] GameObject[] faucetOffAlsoHide;        // e.g. TapCue, InvBtn

    [Header("2. Switch the stage")]
    [SerializeField] float delayAfterFaucetOff = 0.7f;      // time the player sees the faucet off
    [SerializeField] GameObject[] objectsToEnable;          // e.g. MiniGame2
    [SerializeField] GameObject[] objectsToDisable;         // e.g. MiniGame1
    public UnityEvent onAllActive;                          // optional extra hooks (sound, etc.)

    float timer;
    bool fired;

    void OnEnable()
    {
        fired = false;
        timer = 0f;
    }

    void Update()
    {
        if (fired) return;

        timer += Time.deltaTime;
        if (timer < checkInterval) return;
        timer = 0f;

        foreach (var obj in watched)
            if (obj == null || !obj.activeInHierarchy) return;

        fired = true;
        StartCoroutine(FinishRoutine());
    }

    IEnumerator FinishRoutine()
    {
        if (delayBeforeFaucetOff > 0f) yield return new WaitForSeconds(delayBeforeFaucetOff);

        // Faucet off
        if ((faucetOffEnable == null || faucetOffEnable.Length == 0) &&
            (faucetOffDisable == null || faucetOffDisable.Length == 0))
            Debug.LogWarning(name + ": faucet-off lists are empty, so the faucet will not turn off. Fill in Faucet Off Enable / Disable.", this);
        else
            Debug.Log(name + ": turning the faucet off.", this);

        SetAll(faucetOffEnable, true);
        SetAll(faucetOffDisable, false);
        SetAll(faucetOffAlsoHide, false);      // after enabling, so the children stay hidden

        // Diagnostics: shows whether something else re-hides the objects one frame later
        yield return null;
        LogState("Faucet Off Enable", faucetOffEnable);
        LogState("Faucet Off Disable", faucetOffDisable);
        LogState("Faucet Off Also Hide", faucetOffAlsoHide);

        if (delayAfterFaucetOff > 0f) yield return new WaitForSeconds(delayAfterFaucetOff);

        // Switch stage
        SetAll(objectsToEnable, true);
        onAllActive.Invoke();
        SetAll(objectsToDisable, false);       // last: this can stop the coroutine
    }

    void LogState(string label, GameObject[] list)
    {
        if (list == null) return;
        for (int i = 0; i < list.Length; i++)
            Debug.Log(label + " [" + i + "] = " + (list[i] == null ? "EMPTY SLOT" : list[i].name + " (active: " + list[i].activeInHierarchy + ")"), this);
    }

    static void SetAll(GameObject[] list, bool state)
    {
        if (list == null) return;
        foreach (var obj in list)
            if (obj != null) obj.SetActive(state);
    }
}
