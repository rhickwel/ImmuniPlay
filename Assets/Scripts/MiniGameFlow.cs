using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// Put on CameraCanvas (or an empty "Flow" object).
/// stages = MiniGame1, MiniGame2, MiniGame3, MiniGame4, MiniGame5 (and the blender stage if it's in this scene).
/// Hook each stage's completion event to StageComplete().
public class MiniGameFlow : MonoBehaviour
{
    [SerializeField] GameObject[] stages;
    [SerializeField] float delayBetween = 0.6f;
    public UnityEvent onStageChanged;       // optional: sound / transition
    public UnityEvent onAllStagesDone;      // e.g. go to the next scene/dialogue

    int current;
    bool transitioning;

    void Start()
    {
        current = 0;
        for (int i = 0; i < stages.Length; i++)
            stages[i].SetActive(i == 0);
    }

    public void StageComplete()
    {
        if (transitioning) return;          // ignores double calls
        StartCoroutine(NextRoutine());
    }

    IEnumerator NextRoutine()
    {
        transitioning = true;
        yield return new WaitForSeconds(delayBetween);

        stages[current].SetActive(false);
        current++;

        if (current < stages.Length)
        {
            stages[current].SetActive(true);
            onStageChanged.Invoke();
        }
        else onAllStagesDone.Invoke();

        transitioning = false;
    }
}
