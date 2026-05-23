using System.Collections.Generic;
using UnityEngine;

public class Core : MonoBehaviour
{
    public Player player { get; private set; }
    public Entity entity { get; private set; }
    public InteractiveObject interactiveObject { get; private set; }

    private Movement movement;
    private CollisionSenses collisionSenses;
    private Combat combat;
    private Stats stats;

    public Movement Movement => movement ? movement : GetCoreComponent(ref movement);
    public CollisionSenses CollisionSenses => collisionSenses ? collisionSenses : GetCoreComponent(ref collisionSenses);
    public Combat Combat => combat ? combat : GetCoreComponent(ref combat);
    public Stats Stats => stats ? stats : GetCoreComponent(ref stats);

    private void Awake()
    {
        player = GetComponentInParent<Player>();
        entity = GetComponentInParent<Entity>();
        interactiveObject = GetComponentInParent<InteractiveObject>();
        Initialize(this);
    }

    public void Initialize(Core core)
    {
        GetCoreComponent(ref movement);
        GetCoreComponent(ref collisionSenses);
        GetCoreComponent(ref combat);
        GetCoreComponent(ref stats);
    }

    private T GetCoreComponent<T>(ref T value) where T : CoreComponent
    {
        if (value == null)
        {
            value = GetComponentInChildren<T>();
            value?.Initialize(this);
        }
        return value;
    }

    public void LogicUpdate()
    {
        if (this == null) return;  // Ensure this Core instance is still valid
        Movement?.LogicUpdate();
        Combat?.LogicUpdate();
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (player != null)
        {
            player.AddToDetected(collision);
        }
        else if (entity != null)
        {
            entity?.AddToDetected(collision);
        }
        else 
        {            
            interactiveObject?.AddToDetected(collision);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (player != null)
        {
            player.RemoveFromDetected(collision);
        }
        else if (entity != null)
        {
            entity?.RemoveFromDetected(collision);
        }
        else
        {            
            interactiveObject?.RemoveFromDetected(collision);
        }
    }
}
