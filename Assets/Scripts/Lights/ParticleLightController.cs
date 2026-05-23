using System.Collections.Generic;
using UnityEngine;


public class ParticleLightController : MonoBehaviour
{
    [SerializeField]
    public new ParticleSystem particleSystem;
    public GameObject lightPrefab;  // Prefab containing Light2D component
    public float lightIntensity = 0.5f;
    public float lightOuterRadius = 1.0f;
    public float lightInnerRadius = 0.1f;  // If applicable

    private ParticleSystem.Particle[] particles;
    private List<UnityEngine.Rendering.Universal.Light2D> activeLights = new List<UnityEngine.Rendering.Universal.Light2D>();

    void Start()
    {
        particles = new ParticleSystem.Particle[particleSystem.main.maxParticles];
    }

    void Update()
    {
        int particleCount = particleSystem.GetParticles(particles);

        // Ensure we have enough lights in the pool
        while (activeLights.Count < particleCount)
        {
            GameObject lightObject = Instantiate(lightPrefab, transform);
            UnityEngine.Rendering.Universal.Light2D light2D = lightObject.GetComponent<UnityEngine.Rendering.Universal.Light2D>();
            activeLights.Add(light2D);
        }

        // Update lights to match particle positions
        for (int i = 0; i < particleCount; i++)
        {
            Vector3 worldPosition = particleSystem.transform.TransformPoint(particles[i].position);

            UnityEngine.Rendering.Universal.Light2D light = activeLights[i];
            light.transform.position = worldPosition;
            light.intensity = lightIntensity;
            light.pointLightOuterRadius = lightOuterRadius;
            light.pointLightInnerRadius = lightInnerRadius;  // If applicable

            light.enabled = true;  // Ensure light is enabled
        }

        // Disable any excess lights
        for (int i = particleCount; i < activeLights.Count; i++)
        {
            activeLights[i].enabled = false;
        }
    }
}
