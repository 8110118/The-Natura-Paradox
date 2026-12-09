using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class audioManager : MonoBehaviour
{
    public static audioManager Instance { get; private set; }
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    public AudioClip day1GameplayBGM;
    public AudioClip collectOxygenSFX;
    public AudioClip dialogueTypeSFX;
    public AudioClip openDoorSFX;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    private void Start()
    {
        checkSceneBGM(SceneManager.GetActiveScene().name);
    }
    
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        checkSceneBGM(scene.name);
    }

    private void checkSceneBGM(string sceneName)
    {
        if (sceneName == "mapRoom" || sceneName == "mapAisle")
        {
            if (bgmSource != null && day1GameplayBGM != null)
            {
                if (bgmSource.clip != day1GameplayBGM || !bgmSource.isPlaying)
                {
                    bgmSource.clip = day1GameplayBGM;
                    bgmSource.loop = true;
                    bgmSource.Play();
                }
            }
        }
        else if (bgmSource != null && bgmSource.isPlaying)
        {
            StartCoroutine(FadeOutBGM(1.0f));
        }
    }
    public void playSFX(AudioClip clip, float volume = 1f, float pitch = 1f)
    {
        if (sfxSource == null || clip == null) return;
        sfxSource.pitch = pitch;
        sfxSource.PlayOneShot(clip, volume);
    }

    public IEnumerator FadeOutBGM(float duration)
    {
        if (bgmSource == null) yield break;

        float startVol = bgmSource.volume;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            bgmSource.volume = Mathf.Lerp(startVol, 0f, timer / duration);
            yield return null;
        }

        bgmSource.Stop();
        bgmSource.volume = startVol;
    }
}


