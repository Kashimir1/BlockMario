using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : Singleton<SceneController>
{
    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadSceneCoroutine(sceneName));
    }

    private IEnumerator LoadSceneCoroutine(string sceneName)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);

        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        // Call HandleSceneLoad after the scene is loaded
        HandleSceneLoad();
    }

    public void HandleSceneLoad()
    {
        // Initialize MagicManager and SoundManager
        InitializeManagers();
        SceneStateController sceneStateController = FindObjectOfType<SceneStateController>();
        if (sceneStateController != null)
        {
            sceneStateController.LoadSceneState(SceneManager.GetActiveScene().name);
        }
        else
        {
            Debug.LogError("SceneStateController not found! Ensure it's attached to an active GameObject in the scene.");
        }
        
        EnemyManager.Instance.LoadRoomEnemyState(SceneManager.GetActiveScene().name);
        ObjectManager.Instance.LoadRoomObjectState(SceneManager.GetActiveScene().name);
        NPCManager.Instance?.LoadRoomNPCState(SceneManager.GetActiveScene().name);
        
        PlayerManager.Instance.HandleExistingPlayers();
        PlayerManager.Instance.MovePlayerToSpawnPoint();
        LightingManager.Instance.LoadCurrentSceneLightSettings();
        //LightingManager.Instance.AdjustPlayerLight();
        //LightingManager.Instance.AdjustGlobalLight();

        // Set the camera target to follow the player
        CinemachineController.Instance.InitializeCamera(); 
        GameObject cameraFollowObject = GameObject.FindWithTag("CameraFollowObject");
        if (cameraFollowObject != null)
        {
            CinemachineController.Instance.SetCameraTarget(cameraFollowObject.transform);
        }
        else
        {
            Debug.LogError("CameraFollowObject not found in the scene. Please ensure it is properly set up.");
        }
    }

    private void InitializeManagers()
    {
        MagicManager magicManager = FindObjectOfType<MagicManager>();
        SoundManager soundManager = FindObjectOfType<SoundManager>();

        if (magicManager == null)
        {
            Debug.LogError("MagicManager not found! Ensure it is attached to the GameManager.");
        }

        if (soundManager == null)
        {
            Debug.LogError("SoundManager not found! Ensure it is attached to the GameManager.");
        }
    }
}
