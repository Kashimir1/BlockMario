using System.Collections.Generic;
using UnityEngine;

public class DialogueStateManager : MonoBehaviour
{
    public static DialogueStateManager Instance { get; private set; }
    private Dictionary<string, List<DialogueStateData>> dialogueStatesByScene = new Dictionary<string, List<DialogueStateData>>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

public void SaveDialogueStates(string sceneName)
{
    if (!dialogueStatesByScene.ContainsKey(sceneName))
    {
        dialogueStatesByScene[sceneName] = new List<DialogueStateData>();
    }
    else
    {
        dialogueStatesByScene[sceneName].Clear();
    }

    foreach (var npc in FindObjectsOfType<Uncle>())
    {
        Debug.Log($"Saving section index: {npc.currentSectionIndex} for {npc.name}");

        var dialogueState = new DialogueStateData
        {
            npcName = npc.name,
            currentSectionIndex = npc.currentSectionIndex
        };
        dialogueStatesByScene[sceneName].Add(dialogueState);
    }
}


    public void LoadDialogueStates(string sceneName)
    {
        if (dialogueStatesByScene.ContainsKey(sceneName))
        {
            foreach (var dialogueState in dialogueStatesByScene[sceneName])
            {
                var npc = FindNPCByName(dialogueState.npcName);
                if (npc != null)
                {
                    Debug.Log($"Loading section index: {dialogueState.currentSectionIndex} for {npc.name}");
                    npc.SetDialogueState(dialogueState.currentSectionIndex);
                }
                else
                {
                    Debug.LogError($"NPC {dialogueState.npcName} not found!");
                }
            }
        }
    }

    private NPC FindNPCByName(string npcName)
    {
        foreach (var npc in FindObjectsOfType<NPC>())
        {
            if (npc.name == npcName)
            {
                return npc;
            }
        }
        return null;
    }
}

