using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class mapRoomController : MonoBehaviour
{
    public static mapRoomController Instance { get; private set; }

    [Header("Dialog Awal Kamar (Radio 6 baris + Niora 5 baris)")]
    [SerializeField] private List<dialogueLine> introRoomDialogue;

    [Header("Dialog Penutup Setelah Mengisi Oksika (Niora 4 baris)")]
    [SerializeField] private List<dialogueLine> outroRoomDialogue;

    [Header("Scene Penutup")]
    [SerializeField] private string endingSceneName = "storyDay2Scene";

    private void Awake()
    {
        Instance = this;
    }

private void Start()
    {
        bool hasAllOxygen = nioraPersist.Instance != null && nioraPersist.Instance.hasAllOxygen;
        bool introDone = nioraPersist.Instance != null && nioraPersist.Instance.hasPlayedRoomIntro;

        if (!hasAllOxygen)
        {
            if (!introDone)
            {
                // KUNJUNGAN PERTAMA: Awal Hari 1 di kamar
                if (nioraPersist.Instance != null) nioraPersist.Instance.hasPlayedRoomIntro = true;
                StartCoroutine(StartMorningRoutine());
            }
            else
            {
                // KEMBALI KE KAMAR SEBELUM 4 OKSIGEN TERKUMPUL: Jangan ulang dialog awal
                if (dialogueManager.Instance != null)
                    dialogueManager.Instance.setPlayerMovement(true);

                if (nioraPersist.Instance != null && nioraPersist.Instance.hasMask)
                    objectiveManager.Instance.setObjective("Keluar dari kamar apartemen.");
                else
                    objectiveManager.Instance.setObjective("Pakai masker dari box besi.");
            }
        }
        else
        {
            // KUNJUNGAN SETELAH MENGUMPULKAN 4 OKSIGEN
            objectiveManager.Instance.setObjective("isi penyimpanan dengan Oksigen.");
        }
    }

    private IEnumerator StartMorningRoutine()
    {
        // Freeze gerakan Niora selama jeda 3 detik
        dialogueManager.Instance.setPlayerMovement(false);
        yield return new WaitForSeconds(3f);

        // Mulai dialog Radio & Niora (otomatis menjaga Niora tetap freeze sampai selesai)
        dialogueManager.Instance.startDialogue(introRoomDialogue, freezePlayer: true, () =>
        {
            // Setelah dialog selesai: Niora unfreeze & muncul UI objektif kiri atas
            objectiveManager.Instance.setObjective("Pakai masker dari box besi.");
        });
    }

    // Dipanggil oleh boxMask.cs tepat setelah Niora menekan E memakai masker
    public void OnMaskEquipped()
    {
        objectiveManager.Instance.setObjective("Keluar dari kamar apartemen.");
    }

    // Dipanggil oleh oksikaStorage.cs tepat setelah Niora menekan E mengisi oksigen
    public void OnOxygenStoredInOksika()
    {
        objectiveManager.Instance.hideObjective();
        objectiveManager.Instance.hideInteraction();
        StartCoroutine(PlayEndingSequence());
    }

    private IEnumerator PlayEndingSequence()
    {
        dialogueManager.Instance.setPlayerMovement(false);

        // Jeda 3 detik kemudian dialog penutup Niora muncul
        yield return new WaitForSeconds(3f);

        dialogueManager.Instance.startDialogue(outroRoomDialogue, freezePlayer: true, () =>
        {
            nioraPersist.nextSpawnPointName = "";
            if (fadeController.Instance != null)
                fadeController.Instance.fadeToScene(endingSceneName);
            else
                SceneManager.LoadScene(endingSceneName);
        });
    }
}
