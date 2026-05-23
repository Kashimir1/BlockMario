using UnityEngine;

[CreateAssetMenu(fileName = "LevelConnection", menuName = "ScriptableObjects/LevelConnection", order = 1)]
public class LevelConnection : ScriptableObject
{
    public string connectionName; // This can be used to identify the connection
    public static LevelConnection ActiveConnection { get; set; } // Add this line
}
