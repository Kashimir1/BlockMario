using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "newMeleeAttackData", menuName = "Data/State Data/Melee Attack State")]
public class D_MeleeAttack : ScriptableObject
{
    public float attackRadius = 0.5f;
    public float attackDamage = 10f;

    public float attackKnockbackStr = 20.0f;
    public Vector2 attackKnockbackAng =  new Vector2(1f, 1f);

    public LayerMask whatIsPlayer;
    public LayerMask whatIsDamageable;
}
