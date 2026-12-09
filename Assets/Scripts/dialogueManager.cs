using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[System.Serializable]
public class dialogueLine
{
    public string speakerName;
    [TextArea(2, 4)]
    public string sentence;
    [Tooltip("Isi 0 jika pemain harus menekan Enter. Isi > 0 (misal 5f) jika lanjut otomatis sesuai durasi detik.")]
    public float autoDuration = 0f;
}

public class dialogueManager : MonoBehaviour
{
    public static dialogueManager Instance { get; private set; }

    [Header("Komponen UI Dialogue Box")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI speakerText;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private GameObject enterPromptIcon;
    [SerializeField] private float typingSpeed = 0.03f;

    public bool isDialogueActive { get; private set; }

    private Queue<dialogueLine> sentencesQueue = new Queue<dialogueLine>();
    private Coroutine activeRoutine;
    private Action onDialogueCompleteCallback;
    private bool lockMovementDuringDialogue = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (dialoguePanel != null) dialoguePanel.SetActive(false);
    }

    /// <summary>
    /// Memulai rangkaian dialog baru.
    /// freezePlayer = true untuk dialog cutscene/kamar; false untuk monolog jalan/lift.
    /// </summary>
    public void startDialogue(List<dialogueLine> lines, bool freezePlayer = true, Action onComplete = null)
    {
        if (activeRoutine != null) StopCoroutine(activeRoutine);

        sentencesQueue.Clear();
        foreach (dialogueLine line in lines)
        {
            sentencesQueue.Enqueue(line);
        }

        lockMovementDuringDialogue = freezePlayer;
        onDialogueCompleteCallback = onComplete;
        isDialogueActive = true;

        if (lockMovementDuringDialogue) setPlayerMovement(false);
        if (dialoguePanel != null) dialoguePanel.SetActive(true);

        displayNextSentence();
    }

    public void displayNextSentence()
    {
        if (sentencesQueue.Count == 0)
        {
            endDialogue();
            return;
        }

        dialogueLine currentLine = sentencesQueue.Dequeue();

        if (activeRoutine != null) StopCoroutine(activeRoutine);
        activeRoutine = StartCoroutine(runDialogueLine(currentLine));
    }

    private IEnumerator runDialogueLine(dialogueLine line)
    {
        if (speakerText != null) speakerText.text = line.speakerName;
        if (dialogueText != null) dialogueText.text = "";

        // Tampilkan ikon Enter hanya jika mode manual (autoDuration <= 0)
        if (enterPromptIcon != null)
            enterPromptIcon.SetActive(line.autoDuration <= 0f);

        // Efek ketik huruf demi huruf
        foreach (char letter in line.sentence.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        // MODE 1: Otomatis lanjut setelah durasi waktu tertentu (misal 5 detik, 4 detik, dll.)
        if (line.autoDuration > 0f)
        {
            // Kurangi waktu ketik yang sudah terpakai agar total durasi sesuai transkrip
            float remainingTime = Mathf.Max(0.5f, line.autoDuration - (line.sentence.Length * typingSpeed));
            yield return new WaitForSeconds(remainingTime);
            displayNextSentence();
        }
        // MODE 2: Manual menunggu pemain menekan tombol Enter (Return)
        else
        {
            yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter));
            yield return null;
            displayNextSentence();
        }
    }

    private void endDialogue()
    {
        isDialogueActive = false;
        if (dialoguePanel != null) dialoguePanel.SetActive(false);

        if (lockMovementDuringDialogue) setPlayerMovement(true);

        Action callback = onDialogueCompleteCallback;
        onDialogueCompleteCallback = null;
        callback?.Invoke();
    }

    public void setPlayerMovement(bool canMove)
    {
        if (nioraPersist.Instance == null) return;

        nioraMovement moveScript = nioraPersist.Instance.GetComponent<nioraMovement>();
        if (moveScript != null)
        {
            moveScript.enabled = canMove;
        }

        if (!canMove)
        {
            Rigidbody2D rb = nioraPersist.Instance.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = Vector2.zero;
        }
    }
}