using UnityEngine;

[CreateAssetMenu(fileName = "SceneLightSettings", menuName = "ScriptableObjects/SceneLightSettings", order = 1)]
public class SceneLightSettings : ScriptableObject
{
    [SerializeField]
    public float lightIntensity = 0.5f;
    [SerializeField]
    public Color lightColor = Color.white;
    [SerializeField]
    public float globalLightIntensity = 0.5f;
    [SerializeField]
    public Color globalLightColor = Color.white;
}
