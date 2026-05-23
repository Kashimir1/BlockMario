using System.Collections.Generic;
using UnityEngine;

public class ObjectManager : Singleton<ObjectManager>
{
    private Dictionary<string, Gate> allGates = new Dictionary<string, Gate>();
    private Dictionary<string, List<ObjectData>> objectsData = new Dictionary<string, List<ObjectData>>();
    private List<Lever> unlinkedLevers = new List<Lever>(); // List to store levers that need linking

    public void SaveRoomObjectState(string roomName)
    {
        if (!objectsData.ContainsKey(roomName))
        {
            objectsData[roomName] = new List<ObjectData>();
        }

        objectsData[roomName].Clear();
        InteractiveObject[] interactiveObjects = GameObject.FindObjectsOfType<InteractiveObject>();

        foreach (InteractiveObject interactiveObject in interactiveObjects)
        {
            ObjectData data = new ObjectData
            {
                prefabName = interactiveObject.prefabName,
                gateRaiseAmount = interactiveObject is Lever ? ((Lever)interactiveObject).gateRaiseAmount : 0f,
                gateLowerAmount = interactiveObject is Lever ? ((Lever)interactiveObject).gateLowerAmount : 0f,
                position = new Vector2(interactiveObject.transform.position.x, interactiveObject.transform.position.y),
                rotation = interactiveObject.transform.eulerAngles.z,
                flipped = interactiveObject is Lever ? ((Lever)interactiveObject).isFlipped : false,
                gateId = interactiveObject is Gate gateObj ? gateObj.gateId : null,
                linkedGateIds = interactiveObject is Lever leverObj ? leverObj.linkedGateIds : null,
                closedPosition = interactiveObject is Gate gate ? gate.closedPosition : Vector3.zero // Save closed position
            };

            objectsData[roomName].Add(data);
        }
    }

    public void LoadRoomObjectState(string roomName)
    {
        if (objectsData.ContainsKey(roomName))
        {
            ClearExistingObjects();  // Ensure existing objects are cleared
            unlinkedLevers.Clear();  // Clear the list of unlinked levers

            foreach (ObjectData objectData in objectsData[roomName])
            {
                if (!string.IsNullOrEmpty(objectData.gateId) && allGates.ContainsKey(objectData.gateId))
                {
                    // Gate already exists, skip loading this instance to avoid duplicates
                    continue;
                }

                GameObject objectPrefab = Resources.Load<GameObject>(objectData.prefabName);
                if (objectPrefab != null)
                {
                    GameObject obj = Instantiate(objectPrefab, new Vector3(objectData.position.x, objectData.position.y, 0), Quaternion.Euler(0, 0, objectData.rotation));
                    InteractiveObject interactiveObject = obj.GetComponent<InteractiveObject>();

                    if (interactiveObject != null)
                    {
                        if (interactiveObject is Gate gate)
                        {
                            gate.gateId = objectData.gateId; // Restore gate ID
                            gate.closedPosition = objectData.closedPosition; // Restore closed position
                            RegisterGate(gate); // Register the gate with the ObjectManager
                        }
                        else if (interactiveObject is Lever lever)
                        {
                            lever.SetFlippedState(objectData.flipped);
                            lever.SetRaiseAmount(objectData.gateRaiseAmount);
                            lever.SetLowerAmount(objectData.gateLowerAmount);
                            lever.linkedGateIds = objectData.linkedGateIds; // Restore linked gate IDs
                            unlinkedLevers.Add(lever); // Add to the list of levers to link after all gates are loaded
                        }
                    }
                }
            }

            // Finally, attempt to link levers to gates after all objects are loaded
            LinkLeversToGates();
        }
    }

    public void RegisterGate(Gate gate)
    {
        if (!string.IsNullOrEmpty(gate.gateId))
        {
            if (!allGates.ContainsKey(gate.gateId))
            {
                allGates.Add(gate.gateId, gate);
            }
            else
            {
                Debug.LogWarning($"Gate ID {gate.gateId} is already registered!");
            }
        }
        else
        {
            Debug.LogWarning("Gate ID is not set!");
        }
    }

    public Gate FindGateById(string gateId)
    {
        if (allGates.TryGetValue(gateId, out Gate gate))
        {
            return gate;
        }
        Debug.LogWarning($"Gate with ID {gateId} not found!");
        return null;
    }

    private void LinkLeversToGates()
    {
        foreach (Lever lever in unlinkedLevers)
        {
            lever.InitializeLever();  // Re-link the lever to its gates using their IDs
        }
    }

    private void ClearExistingObjects()
    {
        InteractiveObject[] existingObjects = GameObject.FindObjectsOfType<InteractiveObject>();
        foreach (InteractiveObject obj in existingObjects)
        {
            Destroy(obj.gameObject);
        }
        allGates.Clear();  // Clear the gates when clearing objects
    }
}
