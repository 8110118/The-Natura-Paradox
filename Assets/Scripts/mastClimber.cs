using UnityEngine;

public class mastClimber : MonoBehaviour
{
    [SerializeField] private float bottomY = -2.615f;
    [SerializeField] private float topY = 1.337f;
    [Tooltip("Set ke 0.18 agar durasi naik/turun tepat 22 detik sesuai transkrip")]
    [SerializeField] private float moveSpeed = 0.18f;
    [SerializeField] private AudioSource elevatorAudioSource;
    [SerializeField] private AudioClip elevatorMoveClip;
    [SerializeField] private Collider2D leftGateCollider;

    private bool isPlayerInside = false;
    private bool isAtTop = false;
    private bool isMoving = false;
    private float targetY;

    private GameObject playerObject;
    private nioraMovement playerMovement;

    private void Start()
    {
        Vector3 startPos = transform.position;
        startPos.y = bottomY;
        transform.position = startPos;
        targetY = bottomY;

        if (leftGateCollider != null) leftGateCollider.enabled = false;
        
        if (elevatorAudioSource == null) elevatorAudioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (isPlayerInside && !isMoving && Input.GetKeyDown(KeyCode.E))
        {
            startElevator();
        }

        if (isMoving)
        {
            moveElevator();
        }
    }

    private void startElevator()
    {
        bool isGoingUp = !isAtTop;

        isMoving = true;
        isAtTop = !isAtTop;
        targetY = isAtTop ? topY : bottomY;

        if (nioraPersist.Instance != null)
        {
            nioraPersist.Instance.playInteractAnimation();
        }
        
        if (elevatorAudioSource != null && elevatorMoveClip != null)
        {
            elevatorAudioSource.clip = elevatorMoveClip;
            elevatorAudioSource.loop = true;
            elevatorAudioSource.Play();    
        }

        if (playerMovement != null)
        {
            playerMovement.enabled = false;
            Rigidbody2D playerRb = playerObject.GetComponent<Rigidbody2D>();
            if (playerRb != null) playerRb.linearVelocity = Vector2.zero;
        }

        if (leftGateCollider != null) leftGateCollider.enabled = true;

        // Picu dialog naik / turun lift setelah jeda 3 detik di MapAisleDay1Controller
        if (MapAisleDay1Controller.Instance != null)
        {
            MapAisleDay1Controller.Instance.onMastClimberStartMove(isGoingUp);
        }
    }

    private void moveElevator()
    {
        Vector3 currentPos = transform.position;
        float newY = Mathf.MoveTowards(currentPos.y, targetY, moveSpeed * Time.deltaTime);
        transform.position = new Vector3(currentPos.x, newY, currentPos.z);

        if (Mathf.Approximately(newY, targetY))
        {
            isMoving = false;

            if (elevatorAudioSource != null && elevatorAudioSource.isPlaying)
            {
                elevatorAudioSource.Stop();    
            }

            if (playerMovement != null)
            {
                playerMovement.enabled = true;
            }

            if (leftGateCollider != null) leftGateCollider.enabled = false;

            // Beri tahu controller bahwa lift sudah tiba di atas (Kumpulkan 4 oksigen) atau di bawah (Kembali ke kamar)
            if (MapAisleDay1Controller.Instance != null)
            {
                MapAisleDay1Controller.Instance.onMastClimberArrived(isAtTop);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.name == "Niora")
        {
            isPlayerInside = true;
            playerObject = other.gameObject;
            playerMovement = playerObject.GetComponent<nioraMovement>();

            playerObject.transform.SetParent(transform);

            if (MapAisleDay1Controller.Instance != null && !isMoving)
            {
                MapAisleDay1Controller.Instance.onPlayerEnterMastClimber(isAtTop);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.name == "Niora")
        {
            isPlayerInside = false;

            if (playerObject != null)
            {
                playerObject.transform.SetParent(null);
                DontDestroyOnLoad(playerObject);
            }

            if (objectiveManager.Instance != null)
            {
                objectiveManager.Instance.hideInteraction();
            }

            playerObject = null;
            playerMovement = null;
        }
    }
}