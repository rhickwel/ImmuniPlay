
using System.Collections.Generic;
using UnityEngine;

public class JumbleItems : MonoBehaviour
{
    [Header("Jumble Settings")]
    [SerializeField] private bool jumbleOnStart = true;

    [Header("Random Rotation")]
    [SerializeField] private bool randomizeRotation = true;
    [SerializeField] private float minRotation = 0f;
    [SerializeField] private float maxRotation = 360f;

    [Header("Distribution Settings")]
    [SerializeField] private float padding = 10f;
    [SerializeField] private float spreadAmount = 0.8f;
    [SerializeField] private float positionVariation = 0.35f;

    [Header("Draw Order")]
    [SerializeField] private bool randomizeDrawOrder = true;

    private RectTransform parentRect;

    private void Awake()
    {
        parentRect = GetComponent<RectTransform>();
    }

    private void Start()
    {
        if (jumbleOnStart)
            Jumble();
    }

    public void Jumble()
    {
        if (parentRect == null)
        {
            Debug.LogWarning("JumbleItems requires a RectTransform!");
            return;
        }

        List<RectTransform> items = new List<RectTransform>();

        // Collect direct child items
        foreach (Transform child in transform)
        {
            RectTransform rect = child as RectTransform;

            if (rect != null && rect.gameObject.activeSelf)
                items.Add(rect);
        }

        if (items.Count == 0)
            return;

        // Shuffle item order
        Shuffle(items);

        Rect bounds = parentRect.rect;

        // Calculate grid dimensions based on parent aspect ratio
        float aspect = bounds.width / Mathf.Max(bounds.height, 1f);

        int columns = Mathf.CeilToInt(
            Mathf.Sqrt(items.Count * aspect)
        );

        columns = Mathf.Max(1, columns);

        int rows = Mathf.CeilToInt(
            (float)items.Count / columns
        );

        // Spread items across different grid cells
        for (int i = 0; i < items.Count; i++)
        {
            int column = i % columns;
            int row = i / columns;

            float cellWidth = bounds.width / columns;
            float cellHeight = bounds.height / rows;

            float centerX = bounds.xMin +
                            (column + 0.5f) * cellWidth;

            float centerY = bounds.yMax -
                            (row + 0.5f) * cellHeight;

            // Add random position variation
            float x = centerX +
                Random.Range(-cellWidth * positionVariation,
                              cellWidth * positionVariation)
                * spreadAmount;

            float y = centerY +
                Random.Range(-cellHeight * positionVariation,
                              cellHeight * positionVariation)
                * spreadAmount;

            PlaceItem(items[i], new Vector2(x, y), bounds);
        }

        // Randomize which items appear in front
        if (randomizeDrawOrder)
        {
            foreach (RectTransform item in items)
            {
                item.SetAsLastSibling();
            }
        }
    }

    private void PlaceItem(
        RectTransform item,
        Vector2 desiredPosition,
        Rect bounds)
    {
        float angle = randomizeRotation
            ? Random.Range(minRotation, maxRotation)
            : item.localEulerAngles.z;

        Quaternion rotation = Quaternion.Euler(0f, 0f, angle);

        Vector2 size = item.rect.size;
        Vector2 pivot = item.pivot;

        Vector2 minOffset = new Vector2(
            float.MaxValue, float.MaxValue);

        Vector2 maxOffset = new Vector2(
            float.MinValue, float.MinValue);

        Vector2[] corners =
        {
            new Vector2(-pivot.x * size.x, -pivot.y * size.y),
            new Vector2((1f - pivot.x) * size.x, -pivot.y * size.y),
            new Vector2(-pivot.x * size.x, (1f - pivot.y) * size.y),
            new Vector2((1f - pivot.x) * size.x,
                        (1f - pivot.y) * size.y)
        };

        // Calculate rotated item boundaries
        foreach (Vector2 corner in corners)
        {
            Vector3 scaledCorner = Vector3.Scale(
                new Vector3(corner.x, corner.y, 0f),
                item.localScale
            );

            Vector3 rotatedCorner = rotation * scaledCorner;

            minOffset = Vector2.Min(minOffset, rotatedCorner);
            maxOffset = Vector2.Max(maxOffset, rotatedCorner);
        }

        // Keep item inside parent boundaries
        float minX = bounds.xMin + padding - minOffset.x;
        float maxX = bounds.xMax - padding - maxOffset.x;

        float minY = bounds.yMin + padding - minOffset.y;
        float maxY = bounds.yMax - padding - maxOffset.y;

        if (minX > maxX || minY > maxY)
        {
            Debug.LogWarning(
                item.name + " is too large for the parent!"
            );
            return;
        }

        float finalX = Mathf.Clamp(desiredPosition.x, minX, maxX);
        float finalY = Mathf.Clamp(desiredPosition.y, minY, maxY);

        item.localRotation = rotation;

        Vector3 currentPosition = item.localPosition;

        item.localPosition = new Vector3(
            finalX,
            finalY,
            currentPosition.z
        );
    }

    private void Shuffle(List<RectTransform> items)
    {
        for (int i = 0; i < items.Count; i++)
        {
            int randomIndex = Random.Range(i, items.Count);

            RectTransform temp = items[i];
            items[i] = items[randomIndex];
            items[randomIndex] = temp;
        }
    }
}
