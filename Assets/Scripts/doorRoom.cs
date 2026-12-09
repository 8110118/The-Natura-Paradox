using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class doorRoom : MonoBehaviour
{
    public string sceneToLoad = "mapAisle";
    public string targetSpawnPoint = "spawnFromAisle";
    public bool isLocked = false;
    public string lockedMessage = "Pintu ini terkunci.";
    private bool isPlayerNear = false;
    private bool isOpening = false;

    void Update()
    {
        if (isPlayerNear && !isOpening && Input.GetKeyDown(KeyCode.E))
        {
            if (isLocked)
            {
                Debug.Log(lockedMessage);
                return;
            }

            StartCoroutine(enterDoorRoutine());
        }
    }

    private IEnumerator enterDoorRoutine()
    {
        isOpening = true;

        if (audioManager.Instance != null)
        {
            audioManager.Instance.playSFX(audioManager.Instance.openDoorSFX);
        }

        if (nioraPersist.Instance != null)
        {
            nioraPersist.Instance.playInteractAnimation();
        }

        if (objectiveManager.Instance != null)
        {
            objectiveManager.Instance.hideInteraction();
        }

        // Beri waktu 0.35 detik agar animasi tangan membuka pintu terlihat sebelum layar fade out
        yield return new WaitForSeconds(0.35f);

        if (string.IsNullOrEmpty(sceneToLoad))
        {
            Debug.LogWarning($"Pintu '{gameObject.name}' belum diisi tujuan scene-nya!");
        }

        nioraPersist.nextSpawnPointName = targetSpawnPoint;

        if (fadeController.Instance != null)
        {
            fadeController.Instance.fadeToScene(sceneToLoad);
        }
        else
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }

    public void unlockDoor()
    {
        isLocked = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.name == "Niora")
        {
            isPlayerNear = true;
            if (!isLocked && objectiveManager.Instance != null)
            {
                objectiveManager.Instance.showInteraction("Tekan E untuk membuka pintu.");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.name == "Niora")
        {
            isPlayerNear = false;
            if (objectiveManager.Instance != null)
            {
                objectiveManager.Instance.hideInteraction();
            }
        }
    }
}