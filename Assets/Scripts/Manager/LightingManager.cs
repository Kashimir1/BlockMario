using UnityEngine;
using UnityEngine.SceneManagement;


public class LightingManager : Singleton<LightingManager>
{

    private SceneLightSettings sceneLightSettings;
    private SceneLightSettings defaultLightSettings;

    protected override void Awake()
    {
        base.Awake();
        if (defaultLightSettings == null)
        {
            defaultLightSettings = ScriptableObject.CreateInstance<SceneLightSettings>();
            defaultLightSettings.lightIntensity = 0.5f;
            defaultLightSettings.lightColor = Color.white;
            defaultLightSettings.globalLightIntensity = 0.5f;
            defaultLightSettings.globalLightColor = Color.white;
        }
    }

    public void LoadCurrentSceneLightSettings()
    {
        SceneLightSettings loadedLightSettings = Resources.Load<SceneLightSettings>("SceneLightSettings/" + SceneManager.GetActiveScene().name);
        if (loadedLightSettings != null)
        {
            sceneLightSettings = loadedLightSettings;
        }
        else
        {
            sceneLightSettings = defaultLightSettings;
        }
    }

    public void AdjustPlayerLight()
    {
        GameObject playerInstance = PlayerManager.Instance.PlayerInstance;
        if (playerInstance == null)
        {
            Debug.LogError("Player instance is not assigned.");
            return;
        }

        UnityEngine.Rendering.Universal.Light2D playerLight = playerInstance.GetComponentInChildren<UnityEngine.Rendering.Universal.Light2D>();
        if (playerLight == null)
        {
            Debug.LogError("Player light not found in the player's children.");
            return;
        }

        playerLight.intensity = sceneLightSettings.lightIntensity;
        //playerLight.color = sceneLightSettings.lightColor;
    }
    public void AdjustGlobalLight()
    {
        // Find the Global Light 2D object in the scene by name
        GameObject globalLightObject = GameObject.Find("Global Light 2D");

        if (globalLightObject == null)
        {
            Debug.LogError("Global Light 2D not found in the scene.");
            return;
        }

        UnityEngine.Rendering.Universal.Light2D globalLight = globalLightObject.GetComponent<UnityEngine.Rendering.Universal.Light2D>();
        if (globalLight == null)
        {
            Debug.LogError("Global Light 2D component not found on the object.");
            return;
        }

        // Adjust the global light settings
        globalLight.intensity = sceneLightSettings.globalLightIntensity;
        globalLight.color = sceneLightSettings.globalLightColor;
    }
    public void AdjustGlobalLight(Color tintColor, float tintIntensity)
    {
        // Find the Global Light 2D object in the scene by name
        GameObject globalLightObject = GameObject.Find("Global Light 2D");

        if (globalLightObject == null)
        {
            Debug.LogError("Global Light 2D not found in the scene.");
            return;
        }

        UnityEngine.Rendering.Universal.Light2D globalLight = globalLightObject.GetComponent<UnityEngine.Rendering.Universal.Light2D>();
        if (globalLight == null)
        {
            Debug.LogError("Global Light 2D component not found on the object.");
            return;
        }

        // Blend the current global light color with the tint color
        Color blendedColor = Color.Lerp(globalLight.color, tintColor, tintIntensity);

        // Set the new color to the global light
        globalLight.color = blendedColor;
    }
}
