using UnityEngine;
using Cinemachine;

public class ParticleFollowPath : MonoBehaviour
{
    public CinemachinePathBase path;
    public float speedMultiplier = 1.0f;
    public float pathInfluence = 0.7f;
    public float initialPathInfluence = 0.1f; // Start with lower influence
    public float randomStrength = 0.1f;
    public float randomFrequency = 0.5f;
    public LayerMask collisionLayers;

    public ParticleSystem frontParticleSystem;  // Particle system for particles in front of the player
    public ParticleSystem backParticleSystem;   // Particle system for particles behind the player

    private ParticleSystem.Particle[] frontParticles;
    private ParticleSystem.Particle[] backParticles;
    private Vector2[] frontRandomOffsets;
    private Vector2[] backRandomOffsets;
    private float[] randomSeeds;
    private Transform bossTransform;
    private Vector3 offset = new Vector3(-2.0f, 2.0f, 0);

    public string bossPrefabName = "Skeleton_boss"; // Prefab name of the boss to find

    void Start()
    {        
        if (GlobalStateManager.Instance.GetState("CeilingFallen"))
        {
            Destroy(gameObject);
            Debug.Log("Floor destroyed because the ceiling fell in the previous room.");
        }else{
        Initialize();
        }
    }

    void Initialize()
    {
        if (frontParticleSystem == null || backParticleSystem == null)
        { 
            Debug.LogError("Both front and back Particle Systems must be assigned.");
            return;
        }

        int maxParticles = frontParticleSystem.main.maxParticles;

        if (frontParticles == null || frontParticles.Length != maxParticles)
        {
            frontParticles = new ParticleSystem.Particle[maxParticles];
            backParticles = new ParticleSystem.Particle[maxParticles];
            frontRandomOffsets = new Vector2[maxParticles];
            backRandomOffsets = new Vector2[maxParticles];
            randomSeeds = new float[maxParticles];

            for (int i = 0; i < randomSeeds.Length; i++)
            {
                randomSeeds[i] = Random.value * 100f;
            }
        }

        FindBossTransform();
    }

    void FindBossTransform()
    {
        Entity[] entities = GameObject.FindObjectsOfType<Entity>();
        foreach (Entity entity in entities)
        {
            if (entity.prefabName == bossPrefabName)
            {
                bossTransform = entity.aliveGO.transform;
                break;
            }
        }

        if (bossTransform == null)
        {
        }
    }

    void Update()
    {
        if (frontParticleSystem == null || backParticleSystem == null || path == null) return;

        if (bossTransform == null)
        {
            FindBossTransform();  // Try to find the boss again if it's null (e.g., after scene load)
        }

        if (bossTransform != null)
        {
            // Get the facing direction from the Entity's Core.Movement
            Entity bossEntity = bossTransform.GetComponentInParent<Entity>();
            int facingDirection = bossEntity.Core.Movement.FacingDirection;

            // Adjust the offset based on the facing direction
            Vector3 adjustedOffset = new Vector3(offset.x * facingDirection, offset.y, offset.z);

            // Attach the particle systems' positions to the boss
            frontParticleSystem.transform.position = bossTransform.position + adjustedOffset;
            backParticleSystem.transform.position = bossTransform.position + adjustedOffset;

            // Move the first point of the path to the boss's position
            if (path is CinemachineSmoothPath smoothPath && smoothPath.m_Waypoints.Length > 0)
            {
                smoothPath.m_Waypoints[0].position = bossTransform.position + adjustedOffset;
            }
        }

        UpdateParticles(frontParticleSystem, frontParticles, frontRandomOffsets);
        UpdateParticles(backParticleSystem, backParticles, backRandomOffsets);
    }

    void UpdateParticles(ParticleSystem ps, ParticleSystem.Particle[] particles, Vector2[] randomOffsets)
    {
        int numParticlesAlive = ps.GetParticles(particles);

        for (int i = 0; i < numParticlesAlive; i++)
        {
            float normalizedLifetime = 1f - (particles[i].remainingLifetime / particles[i].startLifetime);
            float currentPathInfluence = Mathf.Lerp(initialPathInfluence, pathInfluence, normalizedLifetime); // Gradually increase path influence

            float pathPosition = normalizedLifetime * path.MaxUnit(CinemachinePathBase.PositionUnits.Distance);
            Vector2 targetPosition = (Vector2)path.EvaluatePositionAtUnit(pathPosition, CinemachinePathBase.PositionUnits.Distance);

            float timeOffset = Time.time * randomFrequency + randomSeeds[i];
            float noiseX = Mathf.PerlinNoise(timeOffset, randomSeeds[i]) * 2f - 1f;
            float noiseY = Mathf.PerlinNoise(timeOffset + 100f, randomSeeds[i]) * 2f - 1f;
            Vector2 potentialRandomOffset = new Vector2(noiseX, noiseY) * randomStrength;        
            Vector2 potentialPosition = (Vector2)particles[i].position + potentialRandomOffset;

            if (!Physics2D.OverlapCircle(potentialPosition, 0.1f, collisionLayers))
            {
                randomOffsets[i] = Vector2.Lerp(randomOffsets[i], potentialRandomOffset, 0.1f);
            }

            particles[i].position = Vector2.Lerp((Vector2)particles[i].position + randomOffsets[i], targetPosition, currentPathInfluence);
        }

        ps.SetParticles(particles, numParticlesAlive);
    }
}
