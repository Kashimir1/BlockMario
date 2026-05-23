using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IKnockbackable
{
    void Knockback(Vector2 angle, float strength, int direction);
    Entity GetEntity(IKnockbackable knockbackable);
    Player GetPlayer(IKnockbackable knockbackable);
    InteractiveObject GetInteractiveObject(IKnockbackable knockbackable);
    bool IsPlayer();
    bool IsEnemy();
    bool IsInteractiveObject();
    Core GetCore(IKnockbackable knockbackable);
}
