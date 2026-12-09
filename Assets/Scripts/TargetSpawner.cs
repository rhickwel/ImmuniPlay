using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    [Header("Spawn Area")]
    [Tooltip("Heart Map RectTransform. If empty, finds the active GameObject named 'Heart Map'.")]
    public RectTransform spawnArea;

    [Tooltip("Extra space from the edges, in Heart Map local units.")]
    public Vector2 edgePadding = new Vector2(40f, 40f);

    [Header("Visibility")]
    public bool hideTarget = true;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        if (spawnArea == null)
        {
            GameObject heartMapObject = GameObject.Find("Heart Map");
            if (heartMapObject != null)
                spawnArea = heartMapObject.GetComponent<RectTransform>();
        }

        if (spawnArea == null)
            Debug.LogError("TargetSpawner: Heart Map not found. Assign its RectTransform or name it exactly 'Heart Map'.", this);
    }

    void Start()
    {
        SpawnRandomPosition();
    }

    public void SpawnRandomPosition()
    {
        if (spawnArea == null || rectTransform == null)
            return;

        // Random point inside Heart Map's own rectangle, accounting for target size.
        Rect mapRect = spawnArea.rect;
        Rect targetRect = rectTransform.rect;

        float halfW = targetRect.width * 0.5f;
        float halfH = targetRect.height * 0.5f;

        float minX = mapRect.xMin + halfW + edgePadding.x;
        float maxX = mapRect.xMax - halfW - edgePadding.x;
        float minY = mapRect.yMin + halfH + edgePadding.y;
        float maxY = mapRect.yMax - halfH - edgePadding.y;

        if (minX > maxX || minY > maxY)
        {
            Debug.LogError("TargetSpawner: Target does not fit inside Heart Map. Reduce target size or edge padding.", this);
            return;
        }

        Vector3 randomWorldPoint = spawnArea.TransformPoint(new Vector3(
            Random.Range(minX, maxX),
            Random.Range(minY, maxY),
            0f
        ));

        // Convert the point into the target parent's coordinate system.
        RectTransform parentRect = rectTransform.parent as RectTransform;
        if (parentRect != null)
        {
            Vector3 parentLocalPoint = parentRect.InverseTransformPoint(randomWorldPoint);
            rectTransform.localPosition = parentLocalPoint;
        }
        else
        {
            rectTransform.position = randomWorldPoint;
        }

        if (hideTarget)
            canvasGroup.alpha = 0f;
        else
            canvasGroup.alpha = 1f;

        Debug.Log("Target randomized inside Heart Map.");
    }

    public void RevealTarget()
    {
        if (canvasGroup != null)
            canvasGroup.alpha = 1f;

        Debug.Log("Target found and revealed!");
    }
}
