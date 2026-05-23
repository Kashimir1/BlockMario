using UnityEngine;
using Cinemachine;

public class CameraController : MonoBehaviour
{
    [SerializeField]
    public Transform player; // The player's transform
    [SerializeField]
    public BoxCollider2D levelBounds; // The box collider defining the level bounds

    private float xMin, xMax, yMin, yMax;
    private float camHalfWidth, camHalfHeight;
    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        camHalfHeight = cam.orthographicSize;
        camHalfWidth = camHalfHeight * cam.aspect;

        xMin = levelBounds.bounds.min.x + camHalfWidth;
        xMax = levelBounds.bounds.max.x - camHalfWidth;
        yMin = levelBounds.bounds.min.y + camHalfHeight;
        yMax = levelBounds.bounds.max.y - camHalfHeight;
    }

    void LateUpdate()
    {
        Vector3 playerPosition = player.position;
        float clampedX = Mathf.Clamp(playerPosition.x, xMin, xMax);
        float clampedY = Mathf.Clamp(playerPosition.y, yMin, yMax);
        
        transform.position = new Vector3(clampedX, clampedY, transform.position.z);
    }
}
