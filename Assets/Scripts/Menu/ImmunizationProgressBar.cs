
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ImmunizationProgressBar : MonoBehaviour
{
    [Header("Progress Bar UI")]
    [SerializeField] private RectTransform fillRect;
    [SerializeField] private RectTransform backgroundRect;
    [SerializeField] private TMP_Text percentageText;

    private const int TotalDoses = 14;

    private void Start()
    {
        RefreshProgress();
    }

    public void RefreshProgress()
    {
        if (SaveManager.Instance == null ||
            SaveManager.Instance.CurrentSave == null)
        {
            Debug.LogWarning("SaveManager or CurrentSave is missing!");
            return;
        }

        var save = SaveManager.Instance.CurrentSave;

        save.EnsureImmunizationRecord();

        var record = save.immunizationRecord;

        int completedDoses = 0;

        // BCG
        if (record.bcg.dose1) completedDoses++;

        // Hepatitis B
        if (record.hepatitisB.dose1) completedDoses++;

        // Pentavalent
        if (record.pentavalent.dose1) completedDoses++;
        if (record.pentavalent.dose2) completedDoses++;
        if (record.pentavalent.dose3) completedDoses++;

        // OPV
        if (record.opv.dose1) completedDoses++;
        if (record.opv.dose2) completedDoses++;
        if (record.opv.dose3) completedDoses++;

        // IPV
        if (record.ipv.dose1) completedDoses++;

        // PCV
        if (record.pcv.dose1) completedDoses++;
        if (record.pcv.dose2) completedDoses++;
        if (record.pcv.dose3) completedDoses++;

        // MMR
        if (record.mmr.dose1) completedDoses++;
        if (record.mmr.dose2) completedDoses++;

        // Calculate progress
        float progress = (float)completedDoses / TotalDoses;

        int percentage = Mathf.RoundToInt(progress * 100f);

        // Update fill width
        float fullWidth = backgroundRect.rect.width;

        fillRect.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            fullWidth * progress
        );

        // Update percentage text
        percentageText.text = percentage + "%";

        Debug.Log(
            $"Immunization Progress: {completedDoses}/{TotalDoses} ({percentage}%)"
        );
    }
}
