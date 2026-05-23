using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class EnemyData
{
    public string prefabName;
    public Vector2 position; // Position of the Entity
    public Vector2 alivePosition; // Position of the Alive GameObject
    public float health;
    public Dictionary<string, bool> activeStates = new Dictionary<string, bool>();
    public Dictionary<string, Vector3> positions = new Dictionary<string, Vector3>();
}
