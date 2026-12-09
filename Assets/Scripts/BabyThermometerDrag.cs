
using System;
using System.Collections;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class BabyThermometerDrag : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("References")]
    [SerializeField] RectTransform target;
    [SerializeField] GameObject placedThermometer;
    [SerializeField] GameObject result;
    [SerializeField] TMP_Text tempText;

    [Header("Completion GameObjects")]
    [Tooltip("These GameObjects will be hidden after the mini-game completes.")]
    [SerializeField] GameObject[] hideOnComplete;

    [Tooltip("These GameObjects will be shown after the mini-game completes.")]
    [SerializeField] GameObject[] showOnComplete;

    [Header("Settings")]
    [SerializeField] float snapRadius = 80f;
    [SerializeField] bool snapToTarget = true;
    [SerializeField] float placedShowTime = 1.5f;
    [SerializeField] float targetTemp = 36f;

    [Tooltip("How long the final temperature stays visible before completion objects change.")]
    [SerializeField] float resultDisplayDuration = 2f;

    [SerializeField] float returnSpeed = 2000f;

    public event Action<float> Completed;

    private RectTransform _rect;
    private RectTransform _parent;
    private RectTransform _canvasRect;
    private CanvasGroup _group;

    private Vector2 _startPos;
    private Vector2 _grabOffset;

    private bool _dragging;
    private bool _busy;
    private bool _done;

    private void Awake()
    {
        _rect = transform as RectTransform;
        _parent = _rect.parent as RectTransform;

        Canvas canvas = GetComponentInParent<Canvas>();
        _canvasRect = canvas != null
            ? canvas.rootCanvas.transform as RectTransform
            : null;

        _group = GetComponent<CanvasGroup>();

        if (_group == null)
            _group = gameObject.AddComponent<CanvasGroup>();

        _startPos = _rect.anchoredPosition;

        ResetGame();
    }

    private void OnEnable()
    {
        if (_rect != null)
            ResetGame();
    }

    public void ResetGame()
    {
        StopAllCoroutines();

        _dragging = false;
        _busy = false;
        _done = false;

        _rect.anchoredPosition = _startPos;

        _group.alpha = 1f;
        _group.blocksRaycasts = true;

        if (placedThermometer != null)
            placedThermometer.SetActive(false);

        if (result != null)
            result.SetActive(false);

        if (tempText != null)
            tempText.text = FormatTemp(0f);
    }

    public void OnBeginDrag(PointerEventData e)
    {
        if (_done || _busy)
            return;

        _dragging = true;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _parent,
            e.position,
            e.pressEventCamera,
            out Vector2 p
        );

        _grabOffset = _rect.anchoredPosition - p;
    }

    public void OnDrag(PointerEventData e)
    {
        if (!_dragging)
            return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _parent,
            e.position,
            e.pressEventCamera,
            out Vector2 p
        );

        _rect.anchoredPosition = p + _grabOffset;
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (!_dragging)
            return;

        _dragging = false;

        if (IsOnTarget())
        {
            if (snapToTarget)
                SnapToTarget();

            StartCoroutine(PlayResult());
        }
        else
        {
            StartCoroutine(ReturnToStart());
        }
    }

    private bool IsOnTarget()
    {
        if (target == null || _canvasRect == null)
            return false;

        Vector2 a = _canvasRect.InverseTransformPoint(_rect.position);
        Vector2 b = _canvasRect.InverseTransformPoint(target.position);

        return Vector2.Distance(a, b) <= snapRadius;
    }

    private void SnapToTarget()
    {
        if (target != null)
            _rect.position = target.position;
    }

    private IEnumerator ReturnToStart()
    {
        _busy = true;

        while (Vector2.Distance(_rect.anchoredPosition, _startPos) > 1f)
        {
            _rect.anchoredPosition = Vector2.MoveTowards(
                _rect.anchoredPosition,
                _startPos,
                returnSpeed * Time.deltaTime
            );

            yield return null;
        }

        _rect.anchoredPosition = _startPos;
        _busy = false;
    }

    private IEnumerator PlayResult()
    {
        _busy = true;
        _done = true;

        // 1. Hide the dragged thermometer and show the placed thermometer.
        _group.alpha = 0f;
        _group.blocksRaycasts = false;

        if (placedThermometer != null)
            placedThermometer.SetActive(true);

        yield return new WaitForSeconds(placedShowTime);

        // 2. Hide the placed thermometer and show the result.
        if (placedThermometer != null)
            placedThermometer.SetActive(false);

        if (result != null)
            result.SetActive(true);

        // 3. Display the final temperature immediately.
        // No counting or number animation.
        if (tempText != null)
            tempText.text = FormatTemp(targetTemp);

        // 4. Keep the result visible for the configured duration.
        yield return new WaitForSeconds(
            Mathf.Max(0f, resultDisplayDuration)
        );

        // 5. Apply completion GameObject changes after the delay.
        SetGameObjectsActive(hideOnComplete, false);
        SetGameObjectsActive(showOnComplete, true);

        _busy = false;

        // Notify listeners that the mini-game is complete.
        Completed?.Invoke(targetTemp);
    }

    private void SetGameObjectsActive(
        GameObject[] objects,
        bool activeState)
    {
        if (objects == null)
            return;

        foreach (GameObject obj in objects)
        {
            if (obj != null)
                obj.SetActive(activeState);
        }
    }

    private static string FormatTemp(float value)
    {
        return value.ToString("0.00", CultureInfo.InvariantCulture);
    }
}
