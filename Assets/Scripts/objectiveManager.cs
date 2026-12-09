using UnityEngine;
using TMPro;

public class objectiveManager : MonoBehaviour
{
    public static objectiveManager Instance { get; private set; }

    [SerializeField] private GameObject objectivePanel;
    [SerializeField] private TextMeshProUGUI objectiveText;
    [SerializeField] private GameObject interactionPanel;
    [SerializeField] private TextMeshProUGUI interactionText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (objectivePanel != null) objectivePanel.SetActive(false);
        if (interactionPanel != null) interactionPanel.SetActive(false);
    }

    public void setObjective(string newObjective)
    {
        if (string.IsNullOrEmpty(newObjective))
        {
            if (objectivePanel != null) objectivePanel.SetActive(false);
            return;
        }

        if (objectivePanel != null) objectivePanel.SetActive(true);
        if (objectiveText != null) objectiveText.text = "Objektif: " + newObjective;
    }

    public void hideObjective()
    {
        if (objectivePanel != null) objectivePanel.SetActive(false);
    }

    public void showInteraction(string promptMessage)
    {
        if (interactionPanel != null) interactionPanel.SetActive(true);
        if (interactionText != null) interactionText.text = promptMessage;
    }

    public void hideInteraction()
    {
        if (interactionPanel != null) interactionPanel.SetActive(false);
    }
}
