using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapAisleDay1Controller : MonoBehaviour
{
    public static MapAisleDay1Controller Instance { get; private set; }

    [Header("1. Dialog Masuk Lorong (2 baris manual Enter)")]
    [SerializeField] private List<dialogueLine> enterAisleDialogue;

    [Header("2. Dialog Berjalan Menuju Lift (3 baris otomatis: 5s, 4s, 5.5s)")]
    [SerializeField] private List<dialogueLine> walkingToLiftDialogue;

    [Header("3. Dialog Naik Mast Climber (4 baris otomatis: 3s, 4s, 4s, 5s)")]
    [SerializeField] private List<dialogueLine> goingUpDialogue;

    [Header("4. Dialog Selesai Kumpulkan 4 Oksigen (1 baris otomatis: 5s)")]
    [SerializeField] private List<dialogueLine> allOxygenCollectedDialogue;

    [Header("5. Dialog Turun Mast Climber (4 baris otomatis: 2.5s, 5s, 5s, 5s)")]
    [SerializeField] private List<dialogueLine> goingDownDialogue;

    private Coroutine liftDialogueRoutine;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        bool aisleIntroDone = nioraPersist.Instance != null && nioraPersist.Instance.hasPlayedAisleIntro;

        if (!aisleIntroDone)
        {
            if (nioraPersist.Instance != null) nioraPersist.Instance.hasPlayedAisleIntro = true;

            // Kunjungan pertama ke lorong: Niora freeze dan dialog awal diputar
            dialogueManager.Instance.setPlayerMovement(false);
            objectiveManager.Instance.setObjective("Pergi ke Mast Climber.");

            dialogueManager.Instance.startDialogue(enterAisleDialogue, freezePlayer: true, () =>
            {
                // Niora unfreeze, sembari Niora berjalan muncul dialog otomatis (autoDuration > 0)
                dialogueManager.Instance.startDialogue(walkingToLiftDialogue, freezePlayer: false);
            });
        }
        else
        {
            // Kunjungan ulang (mapAisle > mapRoom > mapAisle): Langsung bisa bergerak tanpa dialog ulang
            dialogueManager.Instance.setPlayerMovement(true);
            if (nioraPersist.Instance.hasAllOxygen)
                objectiveManager.Instance.setObjective("Kembali ke kamar.");
            else
                objectiveManager.Instance.setObjective("Pergi ke Mast Climber.");
        }
    }

    // Dipanggil saat Niora masuk ke dalam area trigger Mast Climber (di bawah)
    public void onPlayerEnterMastClimber(bool isAtTop)
    {
        if (!isAtTop)
        {
            objectiveManager.Instance.setObjective("Pergi ke atap apartemen.");
            objectiveManager.Instance.showInteraction("Tekan E untuk naik Mast Climber.");
        }
        else if (nioraPersist.Instance != null && nioraPersist.Instance.hasAllOxygen)
        {
            objectiveManager.Instance.showInteraction("Tekan E untuk turun.");
        }
    }

    // Dipanggil oleh MastClimber.cs saat tombol E ditekan untuk naik atau turun
    public void onMastClimberStartMove(bool goingUp)
    {
        objectiveManager.Instance.hideInteraction();

        if (liftDialogueRoutine != null) StopCoroutine(liftDialogueRoutine);
        liftDialogueRoutine = StartCoroutine(PlayLiftDialogueDelayed(goingUp ? goingUpDialogue : goingDownDialogue));
    }

    private IEnumerator PlayLiftDialogueDelayed(List<dialogueLine> lines)
    {
        // Dialog pertama muncul 3 detik setelah lift mulai bergerak
        yield return new WaitForSeconds(3f);
        dialogueManager.Instance.startDialogue(lines, freezePlayer: false);
    }

    // Dipanggil oleh MastClimber.cs saat lift berhenti sempurna di atas atau bawah
    public void onMastClimberArrived(bool arrivedAtTop)
    {
        if (arrivedAtTop)
        {
            objectiveManager.Instance.setObjective("Kumpulkan 4 oksigen.");
        }
        else
        {
            objectiveManager.Instance.setObjective("Kembali ke kamar.");
        }
    }

    // Dipanggil oleh nioraPersist / oxygenItem saat tabung ke-4 selesai diambil
    public void onAllFourOxygenCollected()
    {
        objectiveManager.Instance.hideInteraction();

        // Niora freeze sementara selama monolog 5 detik
        dialogueManager.Instance.startDialogue(allOxygenCollectedDialogue, freezePlayer: true, () =>
        {
            objectiveManager.Instance.setObjective("Turun dengan Mast Climber.");
        });
    }
}