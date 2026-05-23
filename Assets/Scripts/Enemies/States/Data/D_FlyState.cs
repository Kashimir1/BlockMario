using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "newFlyStateData", menuName = "Data/State Data/Fly State")]
public class D_FlyState : ScriptableObject
{
    public float flyingSpeed = 3f; // Speed at which the enemy flies
    public float minChangeDirectionTime = 1f; // Minimum time before changing direction
    public float maxChangeDirectionTime = 3f; // Maximum time before changing direction
    public float minFlyTime = 0f; // Minimum time the enemy will fly before stopping
    public float maxFlyTime = 0f; // Maximum time the enemy will fly before stopping
    public float directionChangeSmoothTime = 0.5f; // Time to smooth direction change
}
