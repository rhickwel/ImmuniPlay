
using System.Collections;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class LanguageManager : MonoBehaviour
{
    public static LanguageManager Instance;

    public enum Language
    {
        English = 0,
        Filipino = 1
    }

    public Language CurrentLanguage { get; private set; }

    private const string LANGUAGE_KEY = "Language";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadLanguage();
    }

    private void Start()
    {
        // Apply saved language after Unity Localization initializes
        StartCoroutine(ApplySavedLanguage());
    }

    private void LoadLanguage()
    {
        int savedLanguage = PlayerPrefs.GetInt(LANGUAGE_KEY, 0);

        CurrentLanguage = (Language)savedLanguage;
    }

    public void ToggleLanguage()
    {
        if (CurrentLanguage == Language.English)
        {
            SetLanguage(Language.Filipino);
        }
        else
        {
            SetLanguage(Language.English);
        }
    }

    public void SetLanguage(Language language)
    {
        CurrentLanguage = language;

        PlayerPrefs.SetInt(LANGUAGE_KEY, (int)language);
        PlayerPrefs.Save();

        StartCoroutine(ChangeLocale(language));

        Debug.Log("Language changed to: " + CurrentLanguage);
    }

    private IEnumerator ApplySavedLanguage()
    {
        yield return LocalizationSettings.InitializationOperation;

        StartCoroutine(ChangeLocale(CurrentLanguage));
    }

    private IEnumerator ChangeLocale(Language language)
    {
        // Wait until Unity Localization is initialized
        yield return LocalizationSettings.InitializationOperation;

        string targetCode = language == Language.English ? "en" : "fil";

        Locale targetLocale = null;

        foreach (Locale locale in LocalizationSettings.AvailableLocales.Locales)
        {
            string code = locale.Identifier.Code.ToLower();

            if (language == Language.English && code.StartsWith("en"))
            {
                targetLocale = locale;
                break;
            }

            if (language == Language.Filipino &&
                (code.StartsWith("fil") || code.StartsWith("tl")))
            {
                targetLocale = locale;
                break;
            }
        }

        if (targetLocale != null)
        {
            LocalizationSettings.SelectedLocale = targetLocale;

            Debug.Log("Unity Locale switched to: " +
                      targetLocale.Identifier.Code);
        }
        else
        {
            Debug.LogWarning(
                "Locale not found: " + targetCode +
                ". Check your Unity Localization Locale settings."
            );
        }
    }
}
