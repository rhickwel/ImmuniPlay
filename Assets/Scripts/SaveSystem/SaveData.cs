using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    public bool termsAccepted = false;

    public bool chapter1Completed = false;
    public bool chapter2Completed = false;
    public bool chapter3Completed = false;
    public bool chapter4Completed = false;
    public bool chapter5Completed = false;

    public string currentScene = "";

    public string lastSceneChapter1 = "";
    public string lastSceneChapter2 = "";
    public string lastSceneChapter3 = "";
    public string lastSceneChapter4 = "";
    public string lastSceneChapter5 = "";

    public string lastSceneReplayChapter1 = "";
    public string lastSceneReplayChapter2 = "";
    public string lastSceneReplayChapter3 = "";
    public string lastSceneReplayChapter4 = "";
    public string lastSceneReplayChapter5 = "";

    public int quizScoreChapter1 = 0;
    public int quizScoreChapter2 = 0;
    public int quizScoreChapter3 = 0;
    public int quizScoreChapter4 = 0;
    public int quizScoreChapter5 = 0;

    public bool quizAttemptedChapter1 = false;
    public bool quizAttemptedChapter2 = false;
    public bool quizAttemptedChapter3 = false;
    public bool quizAttemptedChapter4 = false;
    public bool quizAttemptedChapter5 = false;

    public string babyName = "";

    public string IsGiveVaccine = "";

    // Gallery: IDs of every video the player has finished watching.
    public List<string> viewedVideos = new List<string>();

    // Chapter progress milestones. Stored as parallel lists.
    // progressChapterKeys[i]      — chapter name (e.g. "Chapter1")
    // progressMilestoneValues[i]  — comma-separated completed milestone IDs
    // progressMilestoneTotals[i]  — total milestone count for percentage calculation
    public List<string> progressChapterKeys    = new List<string>();
    public List<string> progressMilestoneValues = new List<string>();
    public List<int>    progressMilestoneTotals = new List<int>();

    // Child Immunization Record.
    // Keep this field initialized for new save files. Call EnsureImmunizationRecord()
    // after loading so older save files also receive the new data.
    public ImmunizationRecordData immunizationRecord = new ImmunizationRecordData();

    public void EnsureImmunizationRecord()
    {
        if (immunizationRecord == null)
            immunizationRecord = new ImmunizationRecordData();

        if (immunizationRecord.bcg == null)
            immunizationRecord.bcg = new SingleDoseVaccineData();

        if (immunizationRecord.hepatitisB == null)
            immunizationRecord.hepatitisB = new SingleDoseVaccineData();

        if (immunizationRecord.pentavalent == null)
            immunizationRecord.pentavalent = new ThreeDoseVaccineData();

        if (immunizationRecord.opv == null)
            immunizationRecord.opv = new ThreeDoseVaccineData();

        if (immunizationRecord.ipv == null)
            immunizationRecord.ipv = new SingleDoseVaccineData();

        if (immunizationRecord.pcv == null)
            immunizationRecord.pcv = new ThreeDoseVaccineData();

        if (immunizationRecord.mmr == null)
            immunizationRecord.mmr = new TwoDoseVaccineData();
    }

    // Completion checks. These methods are not serialized into JSON.
    public bool IsBcgComplete()
    {
        EnsureImmunizationRecord();
        return immunizationRecord.bcg.dose1;
    }

    public bool IsHepatitisBComplete()
    {
        EnsureImmunizationRecord();
        return immunizationRecord.hepatitisB.dose1;
    }

    public bool IsPentavalentComplete()
    {
        EnsureImmunizationRecord();
        return immunizationRecord.pentavalent.dose1
            && immunizationRecord.pentavalent.dose2
            && immunizationRecord.pentavalent.dose3;
    }

    public bool IsOpvComplete()
    {
        EnsureImmunizationRecord();
        return immunizationRecord.opv.dose1
            && immunizationRecord.opv.dose2
            && immunizationRecord.opv.dose3;
    }

    public bool IsIpvComplete()
    {
        EnsureImmunizationRecord();
        return immunizationRecord.ipv.dose1;
    }

    public bool IsPcvComplete()
    {
        EnsureImmunizationRecord();
        return immunizationRecord.pcv.dose1
            && immunizationRecord.pcv.dose2
            && immunizationRecord.pcv.dose3;
    }

    public bool IsMmrComplete()
    {
        EnsureImmunizationRecord();
        return immunizationRecord.mmr.dose1
            && immunizationRecord.mmr.dose2;
    }
}

[Serializable]
public class ImmunizationRecordData
{
    public SingleDoseVaccineData bcg = new SingleDoseVaccineData();
    public SingleDoseVaccineData hepatitisB = new SingleDoseVaccineData();

    public ThreeDoseVaccineData pentavalent = new ThreeDoseVaccineData();
    public ThreeDoseVaccineData opv = new ThreeDoseVaccineData();

    public SingleDoseVaccineData ipv = new SingleDoseVaccineData();

    public ThreeDoseVaccineData pcv = new ThreeDoseVaccineData();
    public TwoDoseVaccineData mmr = new TwoDoseVaccineData();
}

[Serializable]
public class SingleDoseVaccineData
{
    public bool dose1 = false;
}

[Serializable]
public class TwoDoseVaccineData
{
    public bool dose1 = false;
    public bool dose2 = false;
}

[Serializable]
public class ThreeDoseVaccineData
{
    public bool dose1 = false;
    public bool dose2 = false;
    public bool dose3 = false;
}
