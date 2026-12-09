
using UnityEngine;
using UnityEngine.Events;

public class DropCounter : MonoBehaviour
{
    [Header("Drop Settings")]
    [SerializeField] private int required = 3;

    [Header("Objects to Show on Complete")]
    [SerializeField] private GameObject[] objectsToShow;

    [Header("Objects to Hide on Complete")]
    [SerializeField] private GameObject[] objectsToHide;

    [Header("Optional Unity Event")]
    public UnityEvent onComplete;

    private int count;
    private bool done;

    private void OnEnable()
    {
        count = 0;
        done = false;
    }

    public void Add()
    {
        if (done) return;

        count++;

        if (count >= required)
        {
            done = true;
            Complete();
        }
    }

    private void Complete()
    {
        // Show assigned GameObjects
        if (objectsToShow != null)
        {
            foreach (GameObject obj in objectsToShow)
            {
                if (obj != null)
                    obj.SetActive(true);
            }
        }

        // Hide assigned GameObjects
        if (objectsToHide != null)
        {
            foreach (GameObject obj in objectsToHide)
            {
                if (obj != null)
                    obj.SetActive(false);
            }
        }

        // Invoke optional UnityEvent
        onComplete?.Invoke();

        Debug.Log("[DropCounter] All required drops completed!");
    }
}
