using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneStateController : MonoBehaviour
{
    public void LoadSceneState(string sceneName)
    {
        // Load local scene state (e.g., from save files or persistent storage)
        ObjectManager.Instance.LoadRoomObjectState(sceneName);
        EnemyManager.Instance.LoadRoomEnemyState(sceneName);

        // Apply global state changes
        ApplyGlobalStateChanges();
    }

    private void ApplyGlobalStateChanges()
    {
        if (GlobalStateManager.Instance.GetState("Boss1Defeated"))
        {
            // Apply specific changes based on the global state
            // For example, open a previously locked door or enable a shortcut
            OpenBossDoor();
        }
    }

    private void OpenBossDoor()
    {
        GameObject bossDoor = GameObject.Find("BossDoor");
        if (bossDoor != null)
        {
            bossDoor.SetActive(false); // Or trigger an animation to open it
        }
    }
}
