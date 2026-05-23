using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDamageable
{
    void Damage(float amount);
    bool IsAlive();
    Entity GetEntity(IDamageable damageable);
    Player GetPlayer(IDamageable damageable);
    InteractiveObject GetInteractiveObject(IDamageable damageable);
    bool IsPlayer();
    bool IsEnemy();
    bool IsInteractiveObject();
    Core GetCore(IDamageable damageable);
    
}
