using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StoryDay1SceneManager : MonoBehaviour
{
    [Header("Daftar Dialog Radio Bagian 1 (10 Baris)")]
    [SerializeField] private List<dialogueLine> radioPart1;

    [Header("Daftar Dialog Radio Bagian 2 (1 Baris setelah jeda 3 detik)")]
    [SerializeField] private List<dialogueLine> radioPart2;

    [Header("Scene Tujuan")]
    [SerializeField] private string nextSceneName = "mapRoom";

    private void Start()
    {
        StartCoroutine(PlayIntroSequence());
    }

    private IEnumerator PlayIntroSequence()
    {
        // Jeda 5 detik setelah layar tanggal/jam muncul
        yield return new WaitForSeconds(5f);

        // Jalankan 10 baris pertama dialog Radio (tekan Enter untuk lanjut)
        bool part1Done = false;
        dialogueManager.Instance.startDialogue(radioPart1, freezePlayer: false, () => part1Done = true);
        yield return new WaitUntil(() => part1Done);

        // Jeda 3 detik kemudian
        yield return new WaitForSeconds(3f);

        // Jalankan baris ke-11 dialog Radio
        bool part2Done = false;
        dialogueManager.Instance.startDialogue(radioPart2, freezePlayer: false, () => part2Done = true);
        yield return new WaitUntil(() => part2Done);

        nioraPersist.nextSpawnPointName = "";
        // Pindah ke mapRoom
        if (fadeController.Instance != null)
            fadeController.Instance.fadeToScene(nextSceneName);
        else
            SceneManager.LoadScene(nextSceneName);
    }
}