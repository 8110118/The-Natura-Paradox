using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
public class fadeController : MonoBehaviour
{
    public static fadeController Instance;
    public Image fadePanel;
    public float fadeDuration = 1f;
    private bool isFading = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void fadeToScene(string sceneName)
    {
        if (isFading) return;
        StartCoroutine(fadeOutAndLoad(sceneName));
    }

    IEnumerator fadeOutAndLoad(string sceneName)
    {
        isFading = true;

        startSceneBGM bgm = FindAnyObjectByType<startSceneBGM>();
        if (bgm != null)
        {
            StartCoroutine(bgm.fadeOutBGM(fadeDuration));
        }

        float timer = 0f;
        Color color = fadePanel.color;
        yield return null;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            color.a = Mathf.Clamp01(timer / fadeDuration);
            fadePanel.color = color;
            yield return null;
        }

        SceneManager.LoadScene(sceneName);
        
        yield return StartCoroutine(fadeIn());
        isFading = false;
    }

    IEnumerator fadeIn()
    {
        float timer = 0f;
        Color color = fadePanel.color;
        yield return null;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            color.a = 1f - Mathf.Clamp01(timer / fadeDuration);
            fadePanel.color = color;
            yield return null;
        }
    }
}