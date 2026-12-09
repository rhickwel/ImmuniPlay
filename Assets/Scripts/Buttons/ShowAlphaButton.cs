using UnityEngine;

public class ShowAlphaButton : MonoBehaviour
{
    [SerializeField] private GameObject targetObject;

    public void EnableTarget()
    {
        if (targetObject != null)
        {
            CanvasGroup canvasGroup = targetObject.GetComponent<CanvasGroup>();

            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
            }
        }
    }
}