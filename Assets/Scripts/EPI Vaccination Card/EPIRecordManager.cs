
using UnityEngine;

public class EPIRecordManager : MonoBehaviour
{
    [Header("Vaccine Rows")]
    [SerializeField] private VaccineRecordRow bcgRow;
    [SerializeField] private VaccineRecordRow hepatitisBRow;
    [SerializeField] private VaccineRecordRow pentavalentRow;
    [SerializeField] private VaccineRecordRow opvRow;
    [SerializeField] private VaccineRecordRow ipvRow;
    [SerializeField] private VaccineRecordRow pcvRow;
    [SerializeField] private VaccineRecordRow mmrRow;

    private void OnEnable()
    {
        RefreshRecord();
    }

    private void Start()
    {
        // Refresh after SaveManager has initialized and loaded save.json.
        RefreshRecord();
    }

    public void RefreshRecord()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogWarning("[EPIRecordManager] SaveManager not found.");
            return;
        }

        SaveData data = SaveManager.Instance.CurrentSave;

        if (data == null)
        {
            Debug.LogWarning("[EPIRecordManager] CurrentSave is null.");
            return;
        }

        data.EnsureImmunizationRecord();

        ImmunizationRecordData record = data.immunizationRecord;

        // BCG - 1 Dose
        UpdateRow(bcgRow, record.bcg.dose1);

        // Hepatitis B - 1 Dose
        UpdateRow(hepatitisBRow, record.hepatitisB.dose1);

        // Pentavalent - 3 Doses
        UpdateRow(
            pentavalentRow,
            record.pentavalent.dose1,
            record.pentavalent.dose2,
            record.pentavalent.dose3
        );

        // OPV - 3 Doses
        UpdateRow(
            opvRow,
            record.opv.dose1,
            record.opv.dose2,
            record.opv.dose3
        );

        // IPV - 1 Dose
        UpdateRow(ipvRow, record.ipv.dose1);

        // PCV - 3 Doses
        UpdateRow(
            pcvRow,
            record.pcv.dose1,
            record.pcv.dose2,
            record.pcv.dose3
        );

        // MMR - 2 Doses
        UpdateRow(
            mmrRow,
            record.mmr.dose1,
            record.mmr.dose2
        );

        Debug.Log("[EPIRecordManager] Immunization record refreshed.");
    }

    private void UpdateRow(VaccineRecordRow row, params bool[] doses)
    {
        if (row == null)
        {
            Debug.LogWarning(
                "[EPIRecordManager] A vaccine row is not assigned."
            );
            return;
        }

        row.UpdateRecord(doses);
    }
}
