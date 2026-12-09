using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneFade : MonoBehaviour
{
    public Image fadeImage;
    public float fadeSpeed = 2f;

    // Set to true by any scene before loading the next one.
    // The next scene reads this and fades in automatically.
    public static bool ShouldFadeIn = false;

    private void Start()
    {
        if (ShouldFadeIn)
        {
            ShouldFadeIn = false;
            StartCoroutine(FadeIn());
        }
    }

    public void FadeToScene(string sceneName)
    {
        StartCoroutine(FadeOut(sceneName));
    }

    IEnumerator FadeOut(string sceneName)
    {
        Color color = fadeImage.color;
        color.a = 0f;
        fadeImage.color = color;

        while (color.a < 1f)
        {
            color.a += Time.deltaTime * fadeSpeed;
            fadeImage.color = color;
            yield return null;
        }

        // Tell the next scene to fade in.
        ShouldFadeIn = true;

        SceneManager.LoadScene(sceneName);
    }

    IEnumerator FadeIn()
    {
        // Make sure the image exists in the new scene.
        if (fadeImage == null) yield break;

        Color color = fadeImage.color;
        color.a = 1f;
        fadeImage.color = color;

        while (color.a > 0f)
        {
            color.a -= Time.deltaTime * fadeSpeed;
            fadeImage.color = color;
            yield return null;
        }

        color.a = 0f;
        fadeImage.color = color;
    }
}
