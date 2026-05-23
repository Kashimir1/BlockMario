using System.Collections.Generic;
using UnityEngine;

public class NPCManager : Singleton<NPCManager>
{
    private Dictionary<string, List<NPCData>> npcDataByScene = new Dictionary<string, List<NPCData>>();

    public void SaveRoomNPCState(string roomName)
    {
        Debug.Log($"Saving NPC states for scene: {roomName}");

        if (!npcDataByScene.ContainsKey(roomName))
        {
            npcDataByScene[roomName] = new List<NPCData>();
        }
        else
        {
            npcDataByScene[roomName].Clear(); // Clear existing data for this room
        }

        foreach (var npc in FindObjectsOfType<NPC>())
        {
            int sectionIndex = npc.GetCurrentSectionIndex();
            Debug.Log($"Saving CurrentSectionIndex: {sectionIndex} for NPC: {npc.name}");

            var npcData = new NPCData
            {
                prefabName = npc.prefabName,  // Make sure prefabName is correct
                currentSectionIndex = sectionIndex
            };

            npcDataByScene[roomName].Add(npcData);
        }
    }

    public void LoadRoomNPCState(string roomName)
    {
        Debug.Log($"Loading NPC states for scene: {roomName}");

        if (npcDataByScene.ContainsKey(roomName))
        {
            foreach (var npcData in npcDataByScene[roomName])
            {
                Debug.Log($"Loading NPC state for: {npcData.prefabName}, Section Index: {npcData.currentSectionIndex}");

                var npcPrefab = Resources.Load<GameObject>(npcData.prefabName);
                if (npcPrefab != null)
                {
                    var npcInstance = Instantiate(npcPrefab);
                    var npc = npcInstance.GetComponent<NPC>();

                    if (npc != null)
                    {
                        Debug.Log($"Setting dialogue state for {npc.name} to section {npcData.currentSectionIndex}");
                        
                        // Set dialogue state directly
                        npc.SetDialogueState(npcData.currentSectionIndex);
                        
                        // Ensure the NPC position is restored if necessary
                        npcInstance.transform.position = npcData.position;
                    }
                    else
                    {
                        Debug.LogError($"Failed to load NPC component for {npcData.prefabName}");
                    }
                }
                else
                {
                    Debug.LogError($"Failed to load NPC prefab for {npcData.prefabName}");
                }
            }
        }
        else
        {
            Debug.LogWarning($"No NPC data found for scene: {roomName}");
        }
    }



    private void ClearExistingNPCs()
    {
        foreach (var npc in FindObjectsOfType<NPC>())
        {
            Destroy(npc.gameObject);
        }
    }
}
