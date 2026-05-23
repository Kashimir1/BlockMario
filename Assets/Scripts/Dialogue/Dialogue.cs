using UnityEngine;

[CreateAssetMenu(fileName = "Dialogue", menuName = "ScriptableObjects/Dialogue", order = 1)]
[System.Serializable]
public class Dialogue : ScriptableObject
{
    public string characterName;
    public Sprite characterPortrait;
    [TextArea(3, 10)]
    public string[] sentences;
}
