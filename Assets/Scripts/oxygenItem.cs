using UnityEngine;

public class oxygenItem : MonoBehaviour
{
    [SerializeField] private GameObject promptUI;

    private bool isPlayerNear = false;

    private void Start()
    {
        if (promptUI != null) promptUI.SetActive(false);

        if (nioraPersist.Instance != null && nioraPersist.Instance.isOxygenAlreadyCollected(gameObject.name))
        {
            gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (isPlayerNear && Input.GetKeyDown(KeyCode.E))
        {
            takeOxygen();
        }
    }

    private void takeOxygen()
    {
        if (audioManager.Instance != null)
        {
            audioManager.Instance.playSFX(audioManager.Instance.collectOxygenSFX);
        }

        if (objectiveManager.Instance != null)
        {
            objectiveManager.Instance.hideInteraction();
        }

        if (nioraPersist.Instance != null)
        {
            nioraPersist.Instance.playInteractAnimation();
            nioraPersist.Instance.collectOxygen(gameObject.name);
            if (nioraPersist.Instance.hasAllOxygen && MapAisleDay1Controller.Instance != null)
            {
                MapAisleDay1Controller.Instance.onAllFourOxygenCollected();
            }
        }

        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.name == "Niora")
        {
            isPlayerNear = true;
            if (objectiveManager.Instance != null)
            {
                objectiveManager.Instance.showInteraction("Tekan E untuk mengambil oksigen.");
            }

        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.name == "Niora")
        {
            isPlayerNear = false;
            if (objectiveManager.Instance != null) {
                objectiveManager.Instance.hideInteraction();
            }
        }
    }
}