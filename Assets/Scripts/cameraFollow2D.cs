using UnityEngine;

public class cameraFollow2D : MonoBehaviour
{
    [SerializeField] private Transform target;
    
    [SerializeField] private Vector2 offset = new Vector2(0.5f, 0.35f);
    [SerializeField] private float smoothTime = 0.2f;

    [SerializeField] private bool useBounds = true;
    [SerializeField] private float minX = 5f;
    [SerializeField] private float maxX = 15f;
    [SerializeField] private float minY = 0f;
    [SerializeField] private float maxY = 0f;

    private Vector3 velocity = Vector3.zero;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        findPlayerTarget();
    }

    // Update is called once per frame
    private void findPlayerTarget()
    {
        if (target != null) return;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj == null)
        {
            playerObj = GameObject.Find("Niora");
        }

        if (playerObj != null)
        {
            target = playerObj.transform;
            Vector3 initialPos = CalculateTargetPosition();
            transform.position = initialPos;
        }
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            findPlayerTarget();
            return;
        }

        Vector3 desiredPosition = CalculateTargetPosition();
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothTime);
    }

    private Vector3 CalculateTargetPosition()
    {
        float targetX = target.position.x + offset.x;
        float targetY = target.position.y + offset.y;

        if (useBounds)
        {
            targetX = Mathf.Clamp(targetX, minX, maxX);
            targetY = Mathf.Clamp(targetY, minY, maxY);
        }

        return new Vector3(targetX, targetY, -10f);
    }
}
