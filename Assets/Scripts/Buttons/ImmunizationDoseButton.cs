
using UnityEngine;

public class ImmunizationDoseButton : MonoBehaviour
{
    public enum VaccineType
    {
        BCG,
        HepatitisB,
        Pentavalent,
        OPV,
        IPV,
        PCV,
        MMR
    }

    public enum DoseNumber
    {
        Dose1 = 1,
        Dose2 = 2,
        Dose3 = 3
    }

    [System.Serializable]
    public class ImmunizationEntry
    {
        public VaccineType vaccine;
        public DoseNumber dose;
    }

    [Header("Immunization Records")]
    [SerializeField] private ImmunizationEntry[] recordsToUpdate;

    public void UpdateImmunizationRecord()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError(
                "[ImmunizationDoseButton] SaveManager not found."
            );
            return;
        }

        if (recordsToUpdate == null || recordsToUpdate.Length == 0)
        {
            Debug.LogWarning(
                "[ImmunizationDoseButton] No immunization records assigned."
            );
            return;
        }

        foreach (ImmunizationEntry entry in recordsToUpdate)
        {
            if (entry == null)
                continue;

            SaveManager.Instance.SetImmunizationDose(
                entry.vaccine.ToString(),
                (int)entry.dose,
                true
            );

            Debug.Log(
                "[ImmunizationDoseButton] Updated " +
                entry.vaccine + " Dose " + (int)entry.dose
            );
        }

        EPIRecordManager recordManager =
            FindFirstObjectByType<EPIRecordManager>();

        if (recordManager != null)
        {
            recordManager.RefreshRecord();
        }
    }
}
