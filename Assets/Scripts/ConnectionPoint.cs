
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System;

public class ConnectionPoint : MonoBehaviour,
    IPointerDownHandler,
    IDragHandler,
    IPointerUpHandler
{
    public static Action OnConnectionChanged;

    [Header("Connection Settings")]
    public bool isStartPoint;

    [Header("Line References")]
    public Image linePrefab;
    public RectTransform lineContainer;

    [Header("Auto Snap Settings")]
    [SerializeField] private bool enableAutoSnap = true;
    [SerializeField] private float snapPadding = 5f;

    private bool isConnected = false;
    private ConnectionPoint connectedPoint;

    private ConnectionPoint previousTarget;
    private GameObject previousLine;

    private RectTransform rectTransform;
    private RectTransform currentLine;

    private Canvas canvas;
    private Camera uiCamera;

    private bool isDragging = false;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        canvas = GetComponentInParent<Canvas>();

        if (canvas != null &&
            canvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            uiCamera = canvas.worldCamera;
        }
    }

    // POINTER DOWN
    public void OnPointerDown(PointerEventData eventData)
    {
        if (!isStartPoint || isDragging)
            return;

        if (linePrefab == null || lineContainer == null)
        {
            Debug.LogWarning("Line Prefab or Line Container is missing!");
            return;
        }

        isDragging = true;

        // Remember previous connection.
        if (isConnected)
        {
            previousTarget = connectedPoint;
            DetachConnection();
        }

        // Create temporary line.
        Image newLine = Instantiate(linePrefab, lineContainer);

        currentLine = newLine.rectTransform;
        newLine.raycastTarget = false;

        currentLine.anchorMin = new Vector2(0.5f, 0.5f);
        currentLine.anchorMax = new Vector2(0.5f, 0.5f);
        currentLine.pivot = new Vector2(0f, 0.5f);
        currentLine.localScale = Vector3.one;

        UpdateLine(eventData.position);
    }

    // DRAG
    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging || currentLine == null)
            return;

        UpdateLine(eventData.position);

        // Automatically connect when the line touches a target.
        if (enableAutoSnap)
        {
            TryAutoSnap();
        }
    }

    // POINTER UP
    public void OnPointerUp(PointerEventData eventData)
    {
        if (!isDragging)
            return;

        // Keep the original manual drop as a fallback.
        isDragging = false;

        ConnectionPoint target = FindTarget(eventData);

        if (target != null && !target.isStartPoint)
        {
            ConnectToTarget(target);
        }
        else
        {
            // Invalid drop: restore previous connection.
            RestorePreviousConnection();
        }

        previousTarget = null;

        OnConnectionChanged?.Invoke();
    }

    // AUTO SNAP
    private void TryAutoSnap()
    {
        if (currentLine == null)
            return;

        ConnectionPoint[] allPoints =
            FindObjectsByType<ConnectionPoint>(
                FindObjectsSortMode.None
            );

        // Get line start and end positions in screen space.
        Vector2 lineStart =
            RectTransformUtility.WorldToScreenPoint(
                uiCamera,
                rectTransform.position
            );

        Vector2 lineEnd =
            RectTransformUtility.WorldToScreenPoint(
                uiCamera,
                currentLine.TransformPoint(
                    new Vector3(currentLine.rect.width, 0f, 0f)
                )
            );

        // Get actual line thickness in screen space.
        Vector3[] lineCorners = new Vector3[4];
        currentLine.GetWorldCorners(lineCorners);

        Vector2 corner0 =
            RectTransformUtility.WorldToScreenPoint(
                uiCamera, lineCorners[0]
            );

        Vector2 corner1 =
            RectTransformUtility.WorldToScreenPoint(
                uiCamera, lineCorners[1]
            );

        float lineThickness = Vector2.Distance(corner0, corner1);

        float padding = (lineThickness * 0.5f) + snapPadding;

        foreach (ConnectionPoint target in allPoints)
        {
            if (target == null ||
                target == this ||
                target.isStartPoint ||
                !target.gameObject.activeInHierarchy)
            {
                continue;
            }

            // Check if the actual line overlaps the target dot.
            if (DoesLineTouchTarget(
                lineStart,
                lineEnd,
                target,
                padding))
            {
                Debug.Log("AUTO SNAP: " + name + " -> " + target.name);

                // Automatically connect.
                isDragging = false;

                ConnectToTarget(target);

                previousTarget = null;

                OnConnectionChanged?.Invoke();

                return;
            }
        }
    }

    // CHECK ACTUAL LINE AND TARGET OVERLAP
    private bool DoesLineTouchTarget(
        Vector2 lineStart,
        Vector2 lineEnd,
        ConnectionPoint target,
        float padding)
    {
        Vector3[] corners = new Vector3[4];

        target.rectTransform.GetWorldCorners(corners);

        Vector2 bottomLeft =
            RectTransformUtility.WorldToScreenPoint(
                uiCamera, corners[0]
            );

        Vector2 topLeft =
            RectTransformUtility.WorldToScreenPoint(
                uiCamera, corners[1]
            );

        Vector2 topRight =
            RectTransformUtility.WorldToScreenPoint(
                uiCamera, corners[2]
            );

        Vector2 bottomRight =
            RectTransformUtility.WorldToScreenPoint(
                uiCamera, corners[3]
            );

        float minX = Mathf.Min(
            bottomLeft.x,
            topLeft.x,
            topRight.x,
            bottomRight.x
        ) - padding;

        float maxX = Mathf.Max(
            bottomLeft.x,
            topLeft.x,
            topRight.x,
            bottomRight.x
        ) + padding;

        float minY = Mathf.Min(
            bottomLeft.y,
            topLeft.y,
            topRight.y,
            bottomRight.y
        ) - padding;

        float maxY = Mathf.Max(
            bottomLeft.y,
            topLeft.y,
            topRight.y,
            bottomRight.y
        ) + padding;

        return SegmentIntersectsRect(
            lineStart,
            lineEnd,
            minX,
            minY,
            maxX,
            maxY
        );
    }

    // LINE SEGMENT VS RECTANGLE INTERSECTION
    private bool SegmentIntersectsRect(
        Vector2 start,
        Vector2 end,
        float minX,
        float minY,
        float maxX,
        float maxY)
    {
        float dx = end.x - start.x;
        float dy = end.y - start.y;

        float tMin = 0f;
        float tMax = 1f;

        if (!ClipLine(-dx, start.x - minX, ref tMin, ref tMax))
            return false;

        if (!ClipLine(dx, maxX - start.x, ref tMin, ref tMax))
            return false;

        if (!ClipLine(-dy, start.y - minY, ref tMin, ref tMax))
            return false;

        if (!ClipLine(dy, maxY - start.y, ref tMin, ref tMax))
            return false;

        return true;
    }

    private bool ClipLine(
        float p,
        float q,
        ref float tMin,
        ref float tMax)
    {
        if (Mathf.Approximately(p, 0f))
            return q >= 0f;

        float r = q / p;

        if (p < 0f)
        {
            if (r > tMax)
                return false;

            if (r > tMin)
                tMin = r;
        }
        else
        {
            if (r < tMin)
                return false;

            if (r < tMax)
                tMax = r;
        }

        return true;
    }

    // CONNECT TO TARGET
    private void ConnectToTarget(ConnectionPoint target)
    {
        if (target == null || currentLine == null)
            return;

        // Disconnect another StartDot if target is occupied.
        if (target.isConnected)
        {
            ConnectionPoint occupyingStart = target.connectedPoint;

            if (occupyingStart != null)
            {
                occupyingStart.DetachConnection();
            }
        }

        CreateConnection(target);
    }

    // CREATE CONNECTION
    private void CreateConnection(ConnectionPoint target)
    {
        if (currentLine == null)
            return;

        isConnected = true;
        target.isConnected = true;

        connectedPoint = target;
        target.connectedPoint = this;

        UpdateLineToTarget(target);

        previousLine = currentLine.gameObject;
        currentLine = null;

        Debug.Log(name + " connected to " + target.name);
    }

    // DETACH CONNECTION
    private void DetachConnection()
    {
        if (connectedPoint != null)
        {
            connectedPoint.isConnected = false;
            connectedPoint.connectedPoint = null;
        }

        if (previousLine != null)
        {
            Destroy(previousLine);
            previousLine = null;
        }

        connectedPoint = null;
        isConnected = false;
    }

    // RESTORE PREVIOUS CONNECTION
    private void RestorePreviousConnection()
    {
        if (currentLine != null)
        {
            Destroy(currentLine.gameObject);
            currentLine = null;
        }

        if (previousTarget != null && !previousTarget.isConnected)
        {
            Image restoredLine = Instantiate(linePrefab, lineContainer);

            currentLine = restoredLine.rectTransform;
            restoredLine.raycastTarget = false;

            currentLine.anchorMin = new Vector2(0.5f, 0.5f);
            currentLine.anchorMax = new Vector2(0.5f, 0.5f);
            currentLine.pivot = new Vector2(0f, 0.5f);
            currentLine.localScale = Vector3.one;

            isConnected = true;
            previousTarget.isConnected = true;

            connectedPoint = previousTarget;
            previousTarget.connectedPoint = this;

            UpdateLineToTarget(previousTarget);

            previousLine = currentLine.gameObject;
            currentLine = null;
        }

        previousTarget = null;
    }

    // UPDATE DRAGGING LINE
    private void UpdateLine(Vector2 screenPosition)
    {
        Vector2 endPosition;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            lineContainer,
            screenPosition,
            uiCamera,
            out endPosition
        );

        Vector2 startPosition =
            lineContainer.InverseTransformPoint(rectTransform.position);

        SetLinePosition(startPosition, endPosition);
    }

    // UPDATE LINE TO TARGET
    private void UpdateLineToTarget(ConnectionPoint target)
    {
        Vector2 startPosition =
            lineContainer.InverseTransformPoint(rectTransform.position);

        Vector2 endPosition =
            lineContainer.InverseTransformPoint(target.rectTransform.position);

        SetLinePosition(startPosition, endPosition);
    }

    // POSITION AND ROTATE LINE
    private void SetLinePosition(
        Vector2 startPosition,
        Vector2 endPosition)
    {
        if (currentLine == null)
            return;

        Vector2 direction = endPosition - startPosition;

        float distance = direction.magnitude;

        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;

        currentLine.localPosition = startPosition;

        currentLine.sizeDelta = new Vector2(
            distance,
            currentLine.sizeDelta.y
        );

        currentLine.localRotation =
            Quaternion.Euler(0f, 0f, angle);
    }

    // FIND TARGET (MANUAL DROP FALLBACK)
    private ConnectionPoint FindTarget(PointerEventData eventData)
    {
        if (EventSystem.current == null)
            return null;

        List<RaycastResult> results =
            new List<RaycastResult>();

        EventSystem.current.RaycastAll(eventData, results);

        foreach (RaycastResult result in results)
        {
            ConnectionPoint point =
                result.gameObject.GetComponentInParent<ConnectionPoint>();

            if (point != null &&
                point != this &&
                !point.isStartPoint)
            {
                return point;
            }
        }

        return null;
    }

    // PUBLIC INFORMATION
    public bool IsConnected()
    {
        return isConnected;
    }

    public ConnectionPoint GetConnectedPoint()
    {
        return connectedPoint;
    }

    // RESET CONNECTION
    public void ResetConnection()
    {
        DetachConnection();

        if (currentLine != null)
        {
            Destroy(currentLine.gameObject);
            currentLine = null;
        }

        previousTarget = null;
        isDragging = false;

        OnConnectionChanged?.Invoke();
    }
}
