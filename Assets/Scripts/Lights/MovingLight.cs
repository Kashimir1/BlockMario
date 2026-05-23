using UnityEngine;

public class MovingLight : MonoBehaviour
{
    [SerializeField]
    public float moveSpeed = 0.5f;       // Speed of movement
    public float moveRadius = 0.5f;      // Maximum distance from the starting point

    private Vector3 initialPosition;
    private Vector3 currentDirection;    // The current direction of movement
    private Vector3 targetDirection;     // The target direction for movement

    private void Start()
    {
        initialPosition = transform.position;
        currentDirection = Random.insideUnitCircle.normalized;
        SetNewTargetDirection();
    }

    private void Update()
    {
        // Gradually change direction using Slerp to achieve a smooth curve
        currentDirection = Vector3.Slerp(currentDirection, targetDirection, Time.deltaTime * moveSpeed);

        // Move in the current direction
        transform.position += currentDirection * moveSpeed * Time.deltaTime;

        // Clamp the light within a certain radius from the initial position
        Vector3 offsetFromInitial = transform.position - initialPosition;
        if (offsetFromInitial.magnitude > moveRadius)
        {
            transform.position = initialPosition + offsetFromInitial.normalized * moveRadius;
            SetNewTargetDirection();  // Change direction if we hit the radius limit
        }

        // Periodically change the target direction
        if (Random.value < 0.01f)  // Adjust probability as needed for smoother direction changes
        {
            SetNewTargetDirection();
        }
    }

    private void SetNewTargetDirection()
    {
        // Choose a new random direction within a circle
        targetDirection = Random.insideUnitCircle.normalized;
    }
}
