using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "newDialogueStateData", menuName = "Data/State Data/Dialogue State")]

public class D_DialogueState : ScriptableObject
{
    public string characterName;
    public Sprite characterPortrait;
    public List<DialogueSection> sections;
    public RuntimeAnimatorController npcPortraitAnimator; // Add this field for the NPC's animator

}
