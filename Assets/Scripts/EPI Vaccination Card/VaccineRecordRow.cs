using UnityEngine;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class VaccineRecordRow : MonoBehaviour
{
    [Header("Dose Signatures")]
    [SerializeField] private GameObject[] doseSignatures;

    [Header("Remarks")]
    [SerializeField] private TMP_Text completeText;

    private bool isComplete;

    private void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnLanguageChanged;
        UpdateCompleteText();
    }

    private void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnLanguageChanged;
    }

    public void UpdateRecord(params bool[] doses)
    {
        isComplete = doseSignatures.Length > 0;

        for (int i = 0; i < doseSignatures.Length; i++)
        {
            bool completed = i < doses.Length && doses[i];

            // Show or hide signature.
            if (doseSignatures[i] != null)
                doseSignatures[i].SetActive(completed);

            // Check if every required dose is completed.
            if (!completed)
                isComplete = false;
        }

        // Show remark only when all required doses are completed.
        if (completeText != null)
        {
            completeText.gameObject.SetActive(isComplete);
            UpdateCompleteText();
        }
    }

    private void OnLanguageChanged(Locale locale)
    {
        UpdateCompleteText();
    }

    private void UpdateCompleteText()
    {
        if (completeText == null)
            return;

        if (LanguageManager.Instance != null &&
            LanguageManager.Instance.CurrentLanguage == LanguageManager.Language.Filipino)
        {
            completeText.text = "KUMPLETO";
        }
        else
        {
            completeText.text = "COMPLETE";
        }
    }
}