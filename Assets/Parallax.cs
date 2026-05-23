using UnityEngine;

public class Parallax : MonoBehaviour
{
    public Transform platformsLayer; // Assign the Platforms layer here
    public float parallaxFactor = 0.5f; // Adjust this to control parallax strength (0 = static, 1 = same as Platforms)

    private Vector3 initialOffset;

    void Start()
    {
        // Calculate initial offset based on the difference between the current layer and the Platforms layer
        initialOffset = transform.position - platformsLayer.position;
    }

    void LateUpdate()
    {
        // Apply the parallax effect based on the camera's position and the initial offset
        Vector3 newPosition = platformsLayer.position + initialOffset * parallaxFactor;
        transform.position = new Vector3(newPosition.x, newPosition.y, transform.position.z);
    }
}
