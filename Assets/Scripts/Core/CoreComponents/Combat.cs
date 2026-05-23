using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Combat : CoreComponent, IDamageable, IKnockbackable
{

    public void LogicUpdate()
    {
    }

    public void Damage(float amount)
    {
        if (core == null) 
        {
            return;
        }

        if (core.interactiveObject != null)
        {
            core.interactiveObject.Damage(amount);
        }
        else if (core.entity != null)
        {
            core.entity.Damage(amount);
        }
        else if (core.player != null)
        {
            core.player.Damage(amount);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Detect by actual types, not IDamageable gate
        bool isPlayer = collision.GetComponentInParent<Player>() != null;
        bool isEntity = collision.GetComponentInParent<Entity>() != null;
        bool isInteractive = collision.GetComponentInParent<InteractiveObject>() != null;

        if (!(isPlayer || isEntity || isInteractive))
            return;

        if (core != null && core.entity != null)
        {
            core.entity.EnemyDetected(collision);
        }
        else if (core != null && core.interactiveObject != null)
        {
            core.interactiveObject.EnemyDetected(collision);
        }
    }
    public void Knockback(Vector2 angle, float strength, int direction)
    {
        if (core == null) 
        {
            return;
        }

        if (core.interactiveObject != null)
        {
            core.interactiveObject.Knockback(angle, strength, direction);
        }
        else if (core.entity != null)
        {
            core.entity.Knockback(angle, strength, direction);
        }
        else if (core.player != null)
        {
            core.player.Knockback(angle, strength, direction);
        }
    }






    public Entity GetEntity(IDamageable damageable)
    {
        return core?.entity;
    }

    public Player GetPlayer(IDamageable damageable)
    {
        return core?.player;
    }   
    public InteractiveObject GetInteractiveObject(IDamageable damageable)
    {
        return core?.interactiveObject;
    }

    public Core GetCore(IDamageable damageable)
    {
        return core;
    }

    public Entity GetEntity(IKnockbackable knockbackable)
    {
        return core?.entity;
    }

    public Player GetPlayer(IKnockbackable knockbackable)
    {
        return core?.player;
    }    
    public InteractiveObject GetInteractiveObject(IKnockbackable knockbackable)
    {
        return core?.interactiveObject;
    }

    public Core GetCore(IKnockbackable knockbackable)
    {
        return core;
    }

    public bool IsEnemy()
    {
        return core?.entity != null;
    }

    public bool IsPlayer()
    {
        return core?.player != null;
    }

    public bool IsInteractiveObject()
    {
        return core?.interactiveObject != null;
    }

  public bool IsAlive()
{
    if (core?.entity != null)
    {
        return core.entity.IsAlive();
    }
    else if (core?.player != null)
    {
        return core.player.IsAlive();
    }
    else if (core?.interactiveObject != null)
    {
        return core.interactiveObject.IsAlive();
    }
    return false; // Default to false if no applicable component is found
}


}
