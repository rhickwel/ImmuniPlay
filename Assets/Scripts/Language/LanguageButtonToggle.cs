using TMPro;
using UnityEngine;

public class LanguageButtonToggle : MonoBehaviour
{
    [Header("UI Reference")]
    [SerializeField] private TMP_Text languageText;

    private void OnEnable()
    {
        UpdateButtonText();
    }

    public void ToggleLanguage()
    {
        if (LanguageManager.Instance == null)
        {
            Debug.LogWarning("LanguageManager not found! Make sure it exists in TitleScene.");
            return;
        }

        LanguageManager.Instance.ToggleLanguage();

        UpdateButtonText();
    }

    private void UpdateButtonText()
    {
        if (languageText == null)
        {
            Debug.LogWarning("Language TMP Text is not assigned!");
            return;
        }

        if (LanguageManager.Instance == null)
        {
            languageText.text = "English";
            return;
        }

        languageText.text =
            LanguageManager.Instance.CurrentLanguage == LanguageManager.Language.Filipino
            ? "Tagalog"
            : "English";
    }
}