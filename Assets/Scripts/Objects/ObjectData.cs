using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ObjectData
{
    public string prefabName;
    public Vector2 position;
    public float rotation;
    public bool flipped;
    public Vector2? linkedGatePosition;  // Nullable Vector2 for the linked gate position
    public float gateRaiseAmount;
    public float gateLowerAmount;
    public string gateId; // ID of the gate
    public List<string> linkedGateIds; // List of IDs for gates linked to a lever
    public Vector3 closedPosition; // Add this line to store the closed position
}
    
