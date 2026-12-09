using UnityEngine;
using System.Collections;
using System;

public class startSceneBGM : MonoBehaviour
{
    private AudioSource bgmSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bgmSource = GetComponent<AudioSource>();
    }

    public IEnumerator fadeOutBGM(float duration)
    {
        if (bgmSource == null) yield break;

        float startVolume = bgmSource.volume;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            bgmSource.volume = Mathf.Lerp(startVolume, 0f, timer / duration);
            yield return null;
        }

        bgmSource.volume = 0f;
        bgmSource.Stop();
    }
}