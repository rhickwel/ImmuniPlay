using System;

[Serializable]
public class MythFactStatement
{
    public string statement;
    public string statementTagalog;

    public string correctAnswer;

    public string explanation;
    public string explanationTagalog;
}

[Serializable]
public class MythFactData
{
    public string miniGameID;
    public MythFactStatement[] statements;
}