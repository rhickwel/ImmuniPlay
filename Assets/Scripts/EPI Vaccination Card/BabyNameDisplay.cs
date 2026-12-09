
using UnityEngine;
using TMPro;

public class BabyNameDisplay : MonoBehaviour
{
    [Header("Baby Name Display")]
    [SerializeField] private TMP_Text babyNameText;

    [SerializeField] private string fallbackName = "Baby";

    private void OnEnable()
    {
        DisplayBabyName();
    }

    public void DisplayBabyName()
    {
        if (babyNameText == null)
        {
            Debug.LogWarning("BabyNameDisplay: TMP Text is not assigned!");
            return;
        }

        if (SaveManager.Instance == null)
        {
            babyNameText.text = fallbackName;
            return;
        }

        string babyName = SaveManager.Instance.GetBabyName();

        if (string.IsNullOrWhiteSpace(babyName))
        {
            babyName = fallbackName;
        }

        babyNameText.text = babyName;
    }
}
