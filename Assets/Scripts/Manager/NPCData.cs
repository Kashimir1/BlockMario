using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class NPCData
{
    public string prefabName; // The prefab name of the NPC
    public Vector3 position;  // NPC's position in the scene
    public int currentSectionIndex; // Dialogue section index
    public Dictionary<string, bool> activeStates = new Dictionary<string, bool>(); // State of child objects
    public Dictionary<string, Vector3> positions = new Dictionary<string, Vector3>(); // Position of child objects
}
