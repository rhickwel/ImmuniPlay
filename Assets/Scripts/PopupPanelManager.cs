
using UnityEngine;
using TMPro;
using System;
using System.Collections;

public class PopupPanelManager : MonoBehaviour
{
    //====================================================
    // REFERENCES
    //====================================================

    [Header("References")]
    [SerializeField] private BabyCareManager babyCareManager;


    //====================================================
    // DIALOGUE
    //====================================================

    [Serializable]
    public class DialogueEntry
    {
        [TextArea(2, 5)]
        public string text;

        [TextArea(2, 5)]
        public string textTagalog;

        [Header("Voice")]
        public AudioClip voiceClip;
        public AudioClip voiceClipTagalog;
    }

    [Header("Dialogue UI")]
    [SerializeField] private GameObject chatBubble;
    [SerializeField] private TextMeshProUGUI dialogueText;

    [Header("Dialogue Entries")]
    [SerializeField] private DialogueEntry[] dialogues;


    //====================================================
    // DIALOGUE SETTINGS
    //====================================================

    [Header("Dialogue Settings")]
    [Min(0.001f)]
    [SerializeField] private float typingSpeed = 0.035f;

    [Range(0f, 1f)]
    [SerializeField] private float voiceVolume = 1f;

    [SerializeField] private bool startAutomatically = true;


    //====================================================
    // DIALOGUE ANIMATIONS
    //====================================================

    [Header("Dialogue Animations")]
    [SerializeField] private DialogueBoxAutoSize dialogueAutoSize;
    [SerializeField] private DialoguePopAnimation popAnimation;
    [SerializeField] private DialogueTriangleAnimation triangleAnimation;


    //====================================================
    // STATE
    //====================================================

    private int currentDialogueIndex = -1;

    private Coroutine typingCoroutine;

    private bool isTyping;
    private bool dialogueFinished;


    //====================================================
    // START
    //====================================================

    private void Start()
    {
        if (startAutomatically)
        {
            StartDialogue();
        }
    }


    //====================================================
    // START DIALOGUE
    //====================================================

    public void StartDialogue()
    {
        if (dialogues == null || dialogues.Length == 0)
        {
            Debug.LogWarning(
                "[PopupPanelManager] No dialogue entries assigned.",
                this
            );

            CompleteThermometer();
            return;
        }

        dialogueFinished = false;
        currentDialogueIndex = -1;

        if (chatBubble != null)
            chatBubble.SetActive(false);

        if (AudioManager.Instance != null)
            AudioManager.Instance.StopDialogue();

        AdvanceDialogue();
    }


    //====================================================
    // ADVANCE DIALOGUE
    //====================================================

    public void AdvanceDialogue()
    {
        if (dialogueFinished)
            return;

        // First tap: finish typing immediately.
        // Voice continues playing.
        if (isTyping)
        {
            CompleteCurrentTypingImmediately();
            return;
        }

        // Second tap: stop the previous voice.
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopDialogue();
        }

        currentDialogueIndex++;

        // Check if all dialogues are finished.
        if (
            dialogues == null ||
            currentDialogueIndex >= dialogues.Length
        )
        {
            CompleteThermometer();
            return;
        }

        ShowDialogue(dialogues[currentDialogueIndex]);
    }


    //====================================================
    // SHOW DIALOGUE
    //====================================================

    private void ShowDialogue(DialogueEntry entry)
    {
        if (entry == null)
        {
            AdvanceDialogue();
            return;
        }

        if (chatBubble != null)
            chatBubble.SetActive(true);

        if (dialogueText == null)
        {
            Debug.LogWarning(
                "[PopupPanelManager] Dialogue Text is not assigned.",
                this
            );

            CompleteThermometer();
            return;
        }

        string selectedText = GetDialogueText(entry);
        string processedText = ProcessDialogue(selectedText);

        // Resize dialogue box.
        if (dialogueAutoSize != null)
        {
            dialogueAutoSize.ResizeForText(processedText);
        }

        // Play dialogue animations.
        if (popAnimation != null)
        {
            popAnimation.PlayPop();
        }

        if (triangleAnimation != null)
        {
            triangleAnimation.PlayAnimation();
        }

        // Play voice ONCE when the dialogue starts.
        // Do not play voice inside the typewriter coroutine.
        AudioClip selectedVoice = GetDialogueVoice(entry);

        if (
            selectedVoice != null &&
            AudioManager.Instance != null
        )
        {
            AudioManager.Instance.PlayDialogue(
                selectedVoice,
                voiceVolume
            );
        }

        // Start typewriter.
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        typingCoroutine = StartCoroutine(
            TypeText(processedText)
        );
    }


    //====================================================
    // TYPEWRITER
    //====================================================

    private IEnumerator TypeText(string text)
    {
        isTyping = true;

        dialogueText.text = string.Empty;

        foreach (char character in text)
        {
            dialogueText.text += character;

            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
        typingCoroutine = null;
    }


    //====================================================
    // COMPLETE TYPING IMMEDIATELY
    //====================================================

    private void CompleteCurrentTypingImmediately()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        if (
            dialogues != null &&
            currentDialogueIndex >= 0 &&
            currentDialogueIndex < dialogues.Length
        )
        {
            dialogueText.text = ProcessDialogue(
                GetDialogueText(dialogues[currentDialogueIndex])
            );
        }

        isTyping = false;

        // IMPORTANT:
        // Do not stop or replay the voice here.
        // This matches UniversalDialogue behavior.
    }


    //====================================================
    // BABY NAME PROCESSING
    //====================================================

    private string ProcessDialogue(string text)
    {
        if (string.IsNullOrEmpty(text))
            return text;

        if (!text.Contains("{babyName}"))
            return text;

        string babyName = "{babyName}";

        if (SaveManager.Instance != null)
        {
            string savedName =
                SaveManager.Instance.GetBabyName();

            if (!string.IsNullOrEmpty(savedName))
            {
                babyName = savedName;
            }
        }
        else
        {
            Debug.LogWarning(
                "[PopupPanelManager] SaveManager.Instance is NULL. " +
                "Keeping {babyName}."
            );
        }

        return text.Replace("{babyName}", babyName);
    }



    //====================================================
    // LANGUAGE SELECTION
    //====================================================

    private bool IsFilipinoSelected()
    {
        return LanguageManager.Instance != null &&
               LanguageManager.Instance.CurrentLanguage == LanguageManager.Language.Filipino;
    }

    private string GetDialogueText(DialogueEntry entry)
    {
        if (entry == null)
            return string.Empty;

        if (IsFilipinoSelected() && !string.IsNullOrEmpty(entry.textTagalog))
            return entry.textTagalog;

        return entry.text;
    }

    private AudioClip GetDialogueVoice(DialogueEntry entry)
    {
        if (entry == null)
            return null;

        // Filipino uses only its assigned voice. No English fallback.
        if (IsFilipinoSelected())
            return entry.voiceClipTagalog;

        return entry.voiceClip;
    }

    //====================================================
    // COMPLETE THERMOMETER
    //====================================================

    public void CompleteThermometer()
    {
        if (dialogueFinished)
            return;

        dialogueFinished = true;

        // Stop typewriter.
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        isTyping = false;

        // Stop voice.
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopDialogue();
        }

        // Hide dialogue bubble.
        if (chatBubble != null)
        {
            chatBubble.SetActive(false);
        }

        // Hide popup panel.
        gameObject.SetActive(false);

        // Notify BabyCareManager.
        if (babyCareManager != null)
        {
            babyCareManager.ThermometerCompleted();

            Debug.Log(
                "[PopupPanelManager] Thermometer completed!"
            );
        }
        else
        {
            Debug.LogError(
                "[PopupPanelManager] BabyCareManager not assigned!"
            );
        }
    }


    //====================================================
    // CLEANUP
    //====================================================

    private void OnDisable()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        isTyping = false;
    }
}
