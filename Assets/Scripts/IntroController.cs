using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class IntroController : MonoBehaviour
{
    public Image displayImage;
    public TMP_Text subtitleText;
    public Sprite[] storyImages;
    [TextArea(2, 5)] public string[] subtitles;
    public float fadeDuration = 1.5f;
    public float imageDuration = 3f;
    public string nextScene = "MainMenu";
    
    void Start()
    {
        StartCoroutine(PlayIntro());
    }

    IEnumerator PlayIntro()
    {
        Color color = displayImage.color;
        Color textColor = subtitleText.color;

        for (int i = 0; i < storyImages.Length; i++)
        {
            // Mostrar imagen
            displayImage.sprite = storyImages[i];

            // Mostrar subtítulo correspondiente
            subtitleText.text = subtitles.Length > i ? subtitles[i] : "";

            // Fade in
            for (float t = 0; t < fadeDuration; t += Time.deltaTime)
            {
                color.a = t / fadeDuration;
                textColor.a = t / fadeDuration;
                displayImage.color = color;
                subtitleText.color = textColor;
                yield return null;
            }

            color.a = 1;
            textColor.a = 1;
            displayImage.color = color;
            subtitleText.color = textColor;

            yield return new WaitForSeconds(imageDuration);

            // Fade out
            for (float t = 0; t < fadeDuration; t += Time.deltaTime)
            {
                color.a = 1 - (t / fadeDuration);
                textColor.a = 1 - (t / fadeDuration);
                displayImage.color = color;
                subtitleText.color = textColor;
                yield return null;
            }

            color.a = 0;
            textColor.a = 0;
            displayImage.color = color;
            subtitleText.color = textColor;
        }

        SceneManager.LoadScene(nextScene);
    }
}
