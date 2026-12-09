using UnityEngine;

public class parallaxAisle : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float parallaxEffectX = 0.5f;
    [SerializeField] private float parallaxEffectY = 0.5f;

    private Vector3 startPosition;
    private Vector3 cameraStartPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        startPosition = transform.position;
        if (cameraTransform != null)
        {
            cameraStartPosition = cameraTransform.position;
        }
    }

    // Update is called once per frame
    private void LateUpdate()
    {
        if (cameraTransform == null) return;
        
        float distanceX = (cameraTransform.position.x - cameraStartPosition.x) * parallaxEffectX;
        float distanceY = (cameraTransform.position.y - cameraStartPosition.y) * parallaxEffectY;
        transform.position = new Vector3 (
            startPosition.x + distanceX,
            startPosition.y + distanceY,
            startPosition.z
        );
    }
}
