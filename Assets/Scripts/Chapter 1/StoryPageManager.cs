
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PageManager : MonoBehaviour
{
    public enum LastPageAction
    {
        ShowHideGameObjects,
        NextScene
    }

    [Header("Pages")]
    [SerializeField] private GameObject[] pages;

    [Header("Last Page Action")]
    [SerializeField] private LastPageAction lastPageAction =
        LastPageAction.ShowHideGameObjects;

    [Header("Next Scene Settings")]
    [SerializeField] private string nextSceneName;

    [Header("Objects to Hide After Last Page")]
    [SerializeField] private GameObject[] objectsToHide;

    [Header("Objects to Show After Last Page")]
    [SerializeField] private GameObject[] objectsToShow;

    [Header("Transition Settings")]
    [SerializeField] private float transitionDuration = 0.5f;

    [Header("Page Transition SFX")]
    [SerializeField] private AudioClip pageTurnSFX;

    [SerializeField, Range(0f, 1f)]
    private float pageTurnVolume = 0.8f;

    private int currentPageIndex = 0;
    private bool isTransitioning;

    private RectTransform[] pageRects;
    private float[] originalWidths;

    private void Awake()
    {
        if (pages == null)
            return;

        pageRects = new RectTransform[pages.Length];
        originalWidths = new float[pages.Length];

        for (int i = 0; i < pages.Length; i++)
        {
            if (pages[i] == null)
                continue;

            pageRects[i] = pages[i].GetComponent<RectTransform>();

            if (pageRects[i] != null)
                originalWidths[i] = pageRects[i].rect.width;
        }
    }

    private void Start()
    {
        if (pages == null || pages.Length == 0)
            return;

        currentPageIndex = 0;

        for (int i = 0; i < pages.Length; i++)
        {
            if (pages[i] != null)
                pages[i].SetActive(i == 0);
        }
    }

    public void NextPage()
    {
        if (isTransitioning)
            return;

        if (pages == null || pages.Length == 0)
            return;

        if (currentPageIndex >= pages.Length)
            return;

        if (pages[currentPageIndex] == null)
            return;

        StartCoroutine(ChangePage());
    }

    private IEnumerator ChangePage()
    {
        isTransitioning = true;

        // Handle the last page
        if (currentPageIndex >= pages.Length - 1)
        {
            if (pages[currentPageIndex] != null)
                pages[currentPageIndex].SetActive(false);

            // Choose what happens after the last page
            switch (lastPageAction)
            {
                case LastPageAction.ShowHideGameObjects:

                    foreach (GameObject obj in objectsToHide)
                    {
                        if (obj != null)
                            obj.SetActive(false);
                    }

                    foreach (GameObject obj in objectsToShow)
                    {
                        if (obj != null)
                            obj.SetActive(true);
                    }

                    break;

                case LastPageAction.NextScene:

                    if (!string.IsNullOrEmpty(nextSceneName))
                    {
                        SceneManager.LoadScene(nextSceneName);
                    }
                    else
                    {
                        Debug.LogWarning(
                            "PageManager: Next Scene Name is empty."
                        );
                    }

                    break;
            }

            isTransitioning = false;
            yield break;
        }

        int nextIndex = currentPageIndex + 1;

        RectTransform currentRect = pageRects[currentPageIndex];
        RectTransform nextRect = pageRects[nextIndex];

        if (currentRect == null || nextRect == null)
        {
            Debug.LogWarning(
                "PageManager: A page is missing its RectTransform."
            );

            isTransitioning = false;
            yield break;
        }

        // Restore original widths
        currentRect.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            originalWidths[currentPageIndex]
        );

        nextRect.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            originalWidths[nextIndex]
        );

        // Activate next page underneath current page
        pages[nextIndex].SetActive(true);

        // Play page-turn SFX
        if (AudioManager.Instance != null && pageTurnSFX != null)
        {
            AudioManager.Instance.PlaySFX(
                pageTurnSFX,
                pageTurnVolume
            );
        }

        // Animate current page shrinking from right to left
        float elapsed = 0f;

        while (elapsed < transitionDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / transitionDuration);

            // Smooth animation
            t = Mathf.SmoothStep(0f, 1f, t);

            float width = Mathf.Lerp(
                originalWidths[currentPageIndex],
                0f,
                t
            );

            currentRect.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Horizontal,
                width
            );

            yield return null;
        }

        // Ensure width reaches zero
        currentRect.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            0f
        );

        // Hide previous page
        pages[currentPageIndex].SetActive(false);

        // Restore previous page width for future use
        currentRect.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            originalWidths[currentPageIndex]
        );

        // Update current page index
        currentPageIndex = nextIndex;

        isTransitioning = false;
    }
}
