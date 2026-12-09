using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

[System.Serializable]
public class CutStep
{
    public GameObject guide;         // Container holding Start, End and line for this cut
    public RectTransform start;
    public RectTransform end;
    public RectTransform fillLine;   // green line, pivot (0, 0.5), same parent as start/end
    public GameObject[] reveal;      // parts to show after this cut
    public GameObject[] hide;        // objects to hide after this cut (whole veggie sprite, etc.)
    public UnityEvent onCut;         // hook chop sound here
}

/// Put on the full-area "Interact" object (Image with Raycast Target ON, can be transparent).
/// Drag from Start to End to cut. Works in either direction if allowReverse is on.
public class ChopController : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] CutStep[] steps;
    [SerializeField] float grabRadius = 80f;      // how close to Start (or End) the press must be
    [SerializeField] float completeAt = 0.95f;    // progress needed to finish the cut
    [SerializeField] bool allowReverse = true;    // also allow End -> Start
    public UnityEvent onAllCut;

    int index;
    bool dragging;
    bool reversed;

    void OnEnable()
    {
        index = 0;
        dragging = false;
        for (int i = 0; i < steps.Length; i++)
            if (steps[i].guide) steps[i].guide.SetActive(i == 0);
        ResetFill();
    }

    public void OnPointerDown(PointerEventData e)
    {
        if (index >= steps.Length) return;
        var s = steps[index];
        Vector2 p = ToLocal(s.start.parent as RectTransform, e);

        float dStart = Vector2.Distance(p, s.start.anchoredPosition);
        float dEnd = Vector2.Distance(p, s.end.anchoredPosition);

        if (dStart <= grabRadius) { dragging = true; reversed = false; }
        else if (allowReverse && dEnd <= grabRadius) { dragging = true; reversed = true; }
        else dragging = false;
    }

    public void OnDrag(PointerEventData e)
    {
        if (!dragging || index >= steps.Length) return;
        var s = steps[index];
        Vector2 p = ToLocal(s.start.parent as RectTransform, e);

        Vector2 a = reversed ? s.end.anchoredPosition : s.start.anchoredPosition;
        Vector2 b = reversed ? s.start.anchoredPosition : s.end.anchoredPosition;
        Vector2 ab = b - a;
        if (ab.sqrMagnitude < 0.0001f) return;

        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);

        s.fillLine.anchoredPosition = a;
        s.fillLine.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(ab.y, ab.x) * Mathf.Rad2Deg);
        s.fillLine.sizeDelta = new Vector2(ab.magnitude * t, s.fillLine.sizeDelta.y);

        if (t >= completeAt) CompleteStep();
    }

    public void OnPointerUp(PointerEventData e)
    {
        if (!dragging) return;
        dragging = false;
        ResetFill();    // released early, cut resets
    }

    void CompleteStep()
    {
        dragging = false;
        var s = steps[index];

        if (s.guide) s.guide.SetActive(false);
        foreach (var go in s.hide) if (go) go.SetActive(false);
        foreach (var go in s.reveal) if (go) go.SetActive(true);
        s.onCut.Invoke();

        index++;
        if (index < steps.Length)
        {
            if (steps[index].guide) steps[index].guide.SetActive(true);
            ResetFill();
        }
        else onAllCut.Invoke();
    }

    void ResetFill()
    {
        if (index >= steps.Length) return;
        var f = steps[index].fillLine;
        if (f) f.sizeDelta = new Vector2(0, f.sizeDelta.y);
    }

    static Vector2 ToLocal(RectTransform space, PointerEventData e)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(space, e.position, e.pressEventCamera, out var local);
        return local;
    }
}
