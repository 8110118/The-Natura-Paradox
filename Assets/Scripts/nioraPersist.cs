using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class nioraPersist : MonoBehaviour
{
    public static nioraPersist Instance { get; private set; }
    public static string nextSpawnPointName = "";

    public bool hasMask = false;
    public bool hasPlayedRoomIntro = false;
    public bool hasPlayedAisleIntro = false;
    [SerializeField] private RuntimeAnimatorController maskedAnimatorController;
    private Animator animator;

    public int oxygenCollected = 0;
    public int targetOxygen = 4;
    public bool isOxygenStored = false;

    private HashSet<string> collectedOxygenIDs = new HashSet<string>();

    public bool hasAllOxygen => oxygenCollected >= targetOxygen;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        animator = GetComponent<Animator>();
    }
    
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void equipMask()
    {
        hasMask = true;

        if (animator != null && maskedAnimatorController != null)
        {
            animator.runtimeAnimatorController = maskedAnimatorController;
        }
        else
        {
            Debug.LogWarning("Animator belum terpasang");
        }
    }

    public void playInteractAnimation()
    {
        if (animator != null)
        {
            animator.SetTrigger("interact");

            nioraMovement movement = GetComponent<nioraMovement>();
            if (movement != null)
            {
                StartCoroutine(LockMovementDuringAnimation(movement));
            }
        }
    }

    private System.Collections.IEnumerator LockMovementDuringAnimation(nioraMovement movement)
    {
        movement.isInteracting = true;
        yield return new WaitForSeconds(0.8f); 
        movement.isInteracting = false;
    }

    public void collectOxygen(string oxygenID)
    {
        if (collectedOxygenIDs.Contains(oxygenID)) return;

        collectedOxygenIDs.Add(oxygenID);
        oxygenCollected++;
        Debug.Log($"Oksigen terkumpul: {oxygenCollected} / {targetOxygen}");

        if (hasAllOxygen)
        {
            Debug.Log("Semua oksigen di atap terkumpul! Kembali ke kamar untuk menyimpannya.");
        }
    }

    public bool isOxygenAlreadyCollected(string oxygenID)
    {
        return collectedOxygenIDs.Contains(oxygenID);
    }

    public void storeOxygen()
    {
        if (!hasAllOxygen || isOxygenStored) return;

        isOxygenStored = true;
        Debug.Log("Semua pasokan oksigen berhasil disimpan di dalam tabung Oksika!");
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        bool isStoryCutscene = scene.name == "storyDay1Scene" || scene.name == "storyDay2Scene";
        
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.enabled = !isStoryCutscene;
        
        nioraMovement movement = GetComponent<nioraMovement>();
        if (movement != null) movement.enabled = !isStoryCutscene;
        
        if (isStoryCutscene || string.IsNullOrEmpty(nextSpawnPointName)) return;
        
        GameObject spawnPoint = GameObject.Find(nextSpawnPointName);
        if (nextSpawnPointName != null)
        {
            Vector3 targetPos = spawnPoint.transform.position;
            targetPos.z = 0f;
            transform.position = targetPos;
        }
        else
        {
            Debug.LogWarning($"Spawn point '{nextSpawnPointName}' tidak ditemukan di scene {scene.name}");
        }
    }
}
