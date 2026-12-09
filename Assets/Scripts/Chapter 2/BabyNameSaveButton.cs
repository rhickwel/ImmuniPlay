
using System.Collections;
using UnityEngine;
using TMPro;

public class BabyNameSaveButton : MonoBehaviour
{
    [Header("Baby Name Input")]
    public TMP_InputField babyNameInput;

    [Header("Error Message")]
    public TMP_Text errorText;

    [Header("Error Sound")]
    [SerializeField] private AudioClip errorSound;
    [SerializeField, Range(0f, 1f)] private float errorVolume = 1f;

    [Header("Shake Animation")]
    [SerializeField] private float shakeDuration = 0.3f;
    [SerializeField] private float shakeStrength = 8f;
    [SerializeField] private float shakeSpeed = 35f;

    [Header("Objects To Show")]
    [SerializeField] private GameObject[] showObjects;

    [Header("Objects To Hide")]
    [SerializeField] private GameObject[] hideObjects;

    private RectTransform errorRect;
    private Vector2 originalPosition;
    private Coroutine shakeCoroutine;

    private void Awake()
    {
        if (babyNameInput != null)
            babyNameInput.onValueChanged.AddListener(OnBabyNameChanged);

        if (errorText != null)
        {
            errorRect = errorText.GetComponent<RectTransform>();
            originalPosition = errorRect.anchoredPosition;

            errorText.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (babyNameInput != null)
            babyNameInput.onValueChanged.RemoveListener(OnBabyNameChanged);
    }

    private void OnBabyNameChanged(string text)
    {
        string uppercaseText = text.ToUpper();

        if (babyNameInput.text != uppercaseText)
        {
            int caretPosition = babyNameInput.caretPosition;

            babyNameInput.SetTextWithoutNotify(uppercaseText);
            babyNameInput.caretPosition = caretPosition;
        }

        if (!string.IsNullOrWhiteSpace(text))
        {
            HideError();
        }
    }

    public void SaveBabyName()
    {
        if (babyNameInput == null)
        {
            Debug.LogError("Baby Name Input is not assigned.");
            return;
        }

        string enteredName = babyNameInput.text.Trim();

        // Check if baby name is empty.
        if (string.IsNullOrEmpty(enteredName))
        {
            ShowError();
            babyNameInput.ActivateInputField();
            return;
        }

        // Check SaveManager.
        if (SaveManager.Instance == null)
        {
            Debug.LogError("SaveManager.Instance is null.");
            return;
        }

        // Save baby name.
        SaveManager.Instance.SetBabyName(enteredName);

        PlayerPrefs.SetString("BabyName", enteredName);
        PlayerPrefs.Save();

        HideError();

        // Show assigned GameObjects.
        if (showObjects != null)
        {
            foreach (GameObject obj in showObjects)
            {
                if (obj != null)
                    obj.SetActive(true);
            }
        }

        // Hide assigned GameObjects.
        if (hideObjects != null)
        {
            foreach (GameObject obj in hideObjects)
            {
                if (obj != null)
                    obj.SetActive(false);
            }
        }

        Debug.Log("Baby name saved: " + enteredName);
    }

    private void ShowError()
    {
        // Play error sound.
        if (AudioManager.Instance != null && errorSound != null)
        {
            AudioManager.Instance.PlaySFX(errorSound, errorVolume);
        }

        if (errorText == null)
        {
            Debug.LogWarning("Error Text is not assigned.");
            return;
        }

        errorText.gameObject.SetActive(true);

        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        shakeCoroutine = StartCoroutine(ShakeError());
    }

    private void HideError()
    {
        if (errorText == null)
            return;

        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            shakeCoroutine = null;
        }

        if (errorRect != null)
            errorRect.anchoredPosition = originalPosition;

        errorText.gameObject.SetActive(false);
    }

    private IEnumerator ShakeError()
    {
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsed / shakeDuration);

            float offset = Mathf.Sin(elapsed * shakeSpeed)
                           * shakeStrength
                           * (1f - progress);

            errorRect.anchoredPosition =
                originalPosition + new Vector2(offset, 0f);

            yield return null;
        }

        errorRect.anchoredPosition = originalPosition;
        shakeCoroutine = null;
    }
}
