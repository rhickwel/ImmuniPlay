using System;
using UnityEngine;

[Serializable]
public class ChatMessage
{
    [Header("English")]
    [TextArea(2, 5)]
    public string message;

    [Header("Filipino")]
    [TextArea(2, 5)]
    public string messageTagalog;
}