using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{

    private void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        PlayerManager.Instance.InitializePlayerInstance();
        LightingManager.Instance.LoadCurrentSceneLightSettings();
        LightingManager.Instance.AdjustPlayerLight();
        CinemachineController.Instance.InitializeCamera();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneController.Instance.HandleSceneLoad();
    }

    protected void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
