
using System.Collections;
using UnityEngine;

public class TeddyDrag : MonoBehaviour
{
    [Header("Drag Settings")]
    public GameObject draggableObject;
    public Transform dropArea;
    public float snapDistance = 1.5f;
    public float grabRadius = 1f;

    [Header("Baby State")]
    public GameObject babyCrying;
    public GameObject babyHappy;

    [Header("After Successful Drop")]
    public float delayDuration = 2f;
    public GameObject[] objectsToShow = new GameObject[0];
    public GameObject[] objectsToHide = new GameObject[0];

    private Camera mainCamera;
    private bool isDragging;
    private bool isComplete;
    private bool isProcessing;

    private Vector3 startPosition;
    private Vector3 dragOffset;

    private void Start()
    {
        mainCamera = Camera.main;

        if (draggableObject != null)
            startPosition = draggableObject.transform.position;
        else
            Debug.LogError("Assign Draggable Object!", this);

        if (dropArea == null)
            Debug.LogError("Assign Drop Area!", this);
    }

    private void Update()
    {
        if (isComplete || isProcessing ||
            draggableObject == null || dropArea == null ||
            mainCamera == null)
            return;

        Vector3 pointerPosition = GetPointerWorldPosition();

        // Start dragging
        if (Input.GetMouseButtonDown(0))
        {
            if (Vector2.Distance(
                pointerPosition,
                draggableObject.transform.position) <= grabRadius)
            {
                isDragging = true;
                dragOffset =
                    draggableObject.transform.position - pointerPosition;
            }
        }

        // Move draggable
        if (isDragging && Input.GetMouseButton(0))
        {
            draggableObject.transform.position =
                pointerPosition + dragOffset;
        }

        // Release draggable
        if (isDragging && Input.GetMouseButtonUp(0))
        {
            isDragging = false;

            float distance = Vector2.Distance(
                draggableObject.transform.position,
                dropArea.position);

            if (distance <= snapDistance)
            {
                draggableObject.transform.position = dropArea.position;
                StartCoroutine(CompleteMiniGame());
            }
            else
            {
                draggableObject.transform.position = startPosition;
            }
        }
    }

    private IEnumerator CompleteMiniGame()
    {
        isProcessing = true;

        // Hide the draggable object immediately.
        if (draggableObject != null)
            draggableObject.SetActive(false);

        // Update baby sprites.
        if (babyCrying != null)
            babyCrying.SetActive(false);

        if (babyHappy != null)
            babyHappy.SetActive(true);

        // Wait for the specified duration.
        yield return new WaitForSeconds(delayDuration);

        // Show assigned objects.
        foreach (GameObject obj in objectsToShow)
        {
            if (obj != null)
                obj.SetActive(true);
        }

        // Hide assigned objects.
        foreach (GameObject obj in objectsToHide)
        {
            if (obj != null)
                obj.SetActive(false);
        }

        isComplete = true;
        isProcessing = false;
    }

    private Vector3 GetPointerWorldPosition()
    {
        Vector3 pointer = Input.mousePosition;

        pointer.z = Mathf.Abs(
            mainCamera.transform.position.z -
            draggableObject.transform.position.z);

        return mainCamera.ScreenToWorldPoint(pointer);
    }
}
