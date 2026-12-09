using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MeterDisplay : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Small child Image used as the Doppler contact indicator, not the full Doppler graphic.")]
    public RectTransform indicatorImage;

    [Tooltip("RectTransform defining the full Heart Map area.")]
    public RectTransform heartMapArea;

    [Tooltip("Optional center point for distance-based signal strength. If empty, uses target.")]
    public RectTransform target;

    [Header("Signal States (GameObjects)")]
    public GameObject noSignalObject;
    public GameObject weakSignalObject;
    public GameObject strongSignalObject;
    public GameObject heartFoundObject;

    [Header("Distance Thresholds")]
    public float noSignalDistance = 1000f;
    public float weakSignalDistance = 600f;
    public float strongSignalDistance = 300f;
    public float heartFoundDistance = 100f;

    [Header("Text Display")]
    public Text meterText;

    [Header("Heartbeat")]
    [Tooltip("The single heartbeat sound used for all signal levels.")]
    public AudioClip heartbeatSound;

    [Range(0f, 1f)] public float weakHeartbeatVolume = 0.30f;
    [Range(0f, 1f)] public float strongHeartbeatVolume = 0.60f;
    [Range(0f, 1f)] public float heartFoundHeartbeatVolume = 1.00f;

    private float currentDistance;
    private string currentState = "No Signal";
    private Coroutine heartbeatCoroutine;
    private float currentHeartbeatVolume;

    void Start()
    {
        SetActiveIfAssigned(noSignalObject, true);
        SetActiveIfAssigned(weakSignalObject, false);
        SetActiveIfAssigned(strongSignalObject, false);
        SetActiveIfAssigned(heartFoundObject, false);

        if (meterText != null)
            meterText.text = currentState;

        StopHeartbeat();
    }

    void Update()
    {
        if (indicatorImage == null || heartMapArea == null)
        {
            SetSignalState("No Signal");
            return;
        }

        // If any part of the indicator's rectangle is outside the Heart Map,
        // force No Signal regardless of its distance from the target.
        if (!IsIndicatorFullyInsideHeartMap())
        {
            SetSignalState("No Signal");
            return;
        }

        // Inside the Heart Map: use distance from the indicator to the target
        // (or the Heart Map center if no target is assigned) for signal strength.
        RectTransform distanceTarget = target != null ? target : heartMapArea;
        currentDistance = Vector3.Distance(indicatorImage.position, distanceTarget.position);

        if (currentDistance <= heartFoundDistance)
            SetSignalState("Heart Found");
        else if (currentDistance <= strongSignalDistance)
            SetSignalState("Strong");
        else if (currentDistance <= weakSignalDistance)
            SetSignalState("Weak");
        else
            SetSignalState("No Signal");
    }

    private bool IsIndicatorFullyInsideHeartMap()
    {
        Rect indicatorRect = GetScreenRect(indicatorImage);
        Rect mapRect = GetScreenRect(heartMapArea);

        // Fully inside means all indicator edges stay within the Heart Map bounds.
        return mapRect.Contains(indicatorRect.min) &&
               mapRect.Contains(indicatorRect.max);
    }

    private Rect GetScreenRect(RectTransform rt)
    {
        Vector3[] corners = new Vector3[4];
        rt.GetWorldCorners(corners);

        Camera cam = GetCanvasCamera(rt);
        Vector2 bottomLeft = RectTransformUtility.WorldToScreenPoint(cam, corners[0]);
        Vector2 topRight = RectTransformUtility.WorldToScreenPoint(cam, corners[2]);

        return Rect.MinMaxRect(
            Mathf.Min(bottomLeft.x, topRight.x),
            Mathf.Min(bottomLeft.y, topRight.y),
            Mathf.Max(bottomLeft.x, topRight.x),
            Mathf.Max(bottomLeft.y, topRight.y)
        );
    }

    private Camera GetCanvasCamera(RectTransform rt)
    {
        Canvas parentCanvas = rt.GetComponentInParent<Canvas>();

        if (parentCanvas == null || parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
            return null;

        return parentCanvas.worldCamera;
    }

    private void SetSignalState(string newState)
    {
        if (newState == currentState)
            return;

        currentState = newState;

        SetActiveIfAssigned(noSignalObject, false);
        SetActiveIfAssigned(weakSignalObject, false);
        SetActiveIfAssigned(strongSignalObject, false);
        SetActiveIfAssigned(heartFoundObject, false);

        switch (currentState)
        {
            case "Weak":
                SetActiveIfAssigned(weakSignalObject, true);
                currentHeartbeatVolume = weakHeartbeatVolume;
                break;

            case "Strong":
                SetActiveIfAssigned(strongSignalObject, true);
                currentHeartbeatVolume = strongHeartbeatVolume;
                break;

            case "Heart Found":
                SetActiveIfAssigned(heartFoundObject, true);
                currentHeartbeatVolume = heartFoundHeartbeatVolume;
                break;

            default:
                SetActiveIfAssigned(noSignalObject, true);
                currentHeartbeatVolume = 0f;
                break;
        }

        if (meterText != null)
            meterText.text = currentState;

        UpdateHeartbeat();

        Debug.Log("Signal changed to: " + currentState + " | Distance: " + currentDistance);
    }

    private void SetActiveIfAssigned(GameObject obj, bool active)
    {
        if (obj != null)
            obj.SetActive(active);
    }

    private void UpdateHeartbeat()
    {
        if (currentState == "No Signal")
        {
            StopHeartbeat();
            return;
        }

        if (heartbeatSound == null)
        {
            Debug.LogWarning("MeterDisplay: Heartbeat Sound is not assigned.");
            return;
        }

        StopHeartbeat();
        heartbeatCoroutine = StartCoroutine(HeartbeatLoop());
    }

    private IEnumerator HeartbeatLoop()
    {
        while (currentState != "No Signal")
        {
            if (AudioManager.Instance == null)
            {
                Debug.LogWarning("MeterDisplay: AudioManager.Instance is null.");
                yield break;
            }

            if (heartbeatSound == null)
                yield break;

            AudioManager.Instance.PlaySFX(heartbeatSound, currentHeartbeatVolume);
            yield return new WaitForSeconds(heartbeatSound.length);
        }

        heartbeatCoroutine = null;
    }

    private void StopHeartbeat()
    {
        if (heartbeatCoroutine != null)
        {
            StopCoroutine(heartbeatCoroutine);
            heartbeatCoroutine = null;
        }
    }

    public void SetDifficulty(float difficulty)
    {
        noSignalDistance *= difficulty;
        weakSignalDistance *= difficulty;
        strongSignalDistance *= difficulty;
        heartFoundDistance *= difficulty;
    }

    public void StopHeartbeatPublic()
    {
        StopHeartbeat();
    }
}
