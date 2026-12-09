using UnityEngine;

public class boxMask : MonoBehaviour
{
    [SerializeField] private doorRoom roomDoor;

    private bool isPlayerNear = false;
    private bool isMaskTaken = false;

    private void Start()
    {
        if (nioraPersist.Instance != null && nioraPersist.Instance.hasMask)
        {
            isMaskTaken = true;
            if (roomDoor != null) roomDoor.unlockDoor();
        }
    }

    private void Update()
    {
        if (isPlayerNear && !isMaskTaken && Input.GetKeyDown(KeyCode.E))
        {
            takeMask();
        }
    }

    private void takeMask()
    {
        isMaskTaken = true;

        if (nioraPersist.Instance != null)
        {
            nioraPersist.Instance.equipMask();
            nioraPersist.Instance.playInteractAnimation();
        }

        if (roomDoor != null)
        {
            roomDoor.unlockDoor();
        }

        if (objectiveManager.Instance != null)
        {
            objectiveManager.Instance.hideInteraction();
        }

        // Ubah objektif kiri atas menjadi: "Keluar dari kamar apartemen."
        if (mapRoomController.Instance != null)
        {
            mapRoomController.Instance.OnMaskEquipped();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isMaskTaken) return;

        if (other.CompareTag("Player") || other.name == "Niora")
        {
            isPlayerNear = true;
            if (objectiveManager.Instance != null)
            {
                objectiveManager.Instance.showInteraction("Tekan E untuk memakai masker.");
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