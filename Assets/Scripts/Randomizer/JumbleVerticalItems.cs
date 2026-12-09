
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class JumbleVerticalItems : MonoBehaviour
{
    [Header("Jumble Settings")]
    [SerializeField] private bool jumbleOnStart = true;

    private void Start()
    {
        if (jumbleOnStart)
        {
            Jumble();
        }
    }

    public void Jumble()
    {
        List<Transform> items = new List<Transform>();

        // Get all direct children
        foreach (Transform child in transform)
        {
            items.Add(child);
        }

        if (items.Count < 2)
            return;

        // Shuffle using Fisher-Yates algorithm
        for (int i = items.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            Transform temp = items[i];
            items[i] = items[randomIndex];
            items[randomIndex] = temp;
        }

        // Apply randomized order
        for (int i = 0; i < items.Count; i++)
        {
            items[i].SetSiblingIndex(i);
        }

        // Refresh Vertical Layout Group
        RectTransform rectTransform = GetComponent<RectTransform>();

        if (rectTransform != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
        }

        Debug.Log("Panels successfully randomized!");
    }
}
