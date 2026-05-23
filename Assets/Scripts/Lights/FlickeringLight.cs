using UnityEngine;


public class FlickeringLight : MonoBehaviour
{
    [SerializeField]
    public float flickerSpeed = 0.1f;  // Speed of flickering
    public float intensityMin = 0.5f;  // Minimum intensity
    public float intensityMax = 1.5f;  // Maximum intensity
    public float sizeMultiplier = 2.0f;  // Multiplier to adjust size relative to intensity

    private UnityEngine.Rendering.Universal.Light2D light2D;
    private float targetIntensity;

    private void Start()
    {
        light2D = GetComponent<UnityEngine.Rendering.Universal.Light2D>();
        targetIntensity = light2D.intensity;
    }

    private void Update()
    {
        // Smoothly change intensity over time
        light2D.intensity = Mathf.Lerp(light2D.intensity, targetIntensity, Time.deltaTime * flickerSpeed);

        // Adjust light size based on the current intensity
        light2D.pointLightOuterRadius = light2D.intensity * sizeMultiplier;

        // Randomly change the target intensity
        if (Mathf.Abs(light2D.intensity - targetIntensity) < 0.01f)
        {
            targetIntensity = Random.Range(intensityMin, intensityMax);
        }
    }
}
