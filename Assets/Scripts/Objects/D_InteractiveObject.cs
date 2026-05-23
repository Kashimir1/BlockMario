using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "newInteractiveObjectData", menuName = "Data/Interactive Object Data/Base Data")]
public class D_InteractiveObject : ScriptableObject
{
    public float soundRange = 10f;       // Range of sound emitted by the object
    public bool isFlipped;               // Whether the object is flipped (for levers, etc.)
    public GameObject linkedObject;      // Linked object, like a gate
    public string prefabName;
    public Vector2? linkedGatePosition;
    public GameObject deathChunkParticle;
    public GameObject deathBloodParticle;
    public float moveSpeed = 5.0f; // Base speed of the gate movement
    public float decelerationRate = 0.95f; // Deceleration multiplier
    public float smashThreshold = 0.1f; // Threshold distance to consider the gate as "smashed" into place
    public int requiredHits = 1;
    // Additional properties can be added as needed
}
