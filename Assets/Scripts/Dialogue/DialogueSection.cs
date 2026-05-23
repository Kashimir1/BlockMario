using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialogueSection
{
    public List<DialogueSentence> sentences; 
    public DialogueTriggerType triggerType;
    public float triggerDistance;
    public bool isRepeatable;  // Add this property to determine if the section is repeatable
}
