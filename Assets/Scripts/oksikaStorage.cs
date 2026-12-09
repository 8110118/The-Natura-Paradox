using UnityEngine;

public class oksikaStorage : MonoBehaviour
{
    private bool isPlayerNear = false;

    private void Update()
    {
        if (isPlayerNear && Input.GetKeyDown(KeyCode.E))
        {
            InteractOksika();
        }
    }

    private void InteractOksika()
    {
        if (nioraPersist.Instance == null) return;

        if (nioraPersist.Instance.isOxygenStored) return;

        if (!nioraPersist.Instance.hasAllOxygen)
        {
            int sisa = nioraPersist.Instance.targetOxygen - nioraPersist.Instance.oxygenCollected;
            Debug.Log($"Oksigen belum cukup! Masih kurang {sisa} tabung lagi.");
            return;
        }

        nioraPersist.Instance.playInteractAnimation();

        nioraPersist.Instance.storeOxygen();

        if (mapRoomController.Instance != null)
        {
            mapRoomController.Instance.OnOxygenStoredInOksika();
        }
        else
        {
            Debug.LogError("MapRoomDay1Controller tidak ditemukan di scene mapRoom!");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.name == "Niora")
        {
            isPlayerNear = true;

            if (nioraPersist.Instance != null && nioraPersist.Instance.hasAllOxygen && !nioraPersist.Instance.isOxygenStored)
            {
                if (objectiveManager.Instance != null)
                {
                    objectiveManager.Instance.showInteraction("Tekan E untuk mengisi.");
                }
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