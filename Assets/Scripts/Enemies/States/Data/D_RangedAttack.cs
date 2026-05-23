using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "newRangedAttackData", menuName = "Data/State Data/Ranged Attack State")]
public class D_RangedAttack : ScriptableObject
{
    public GameObject projectile;
    public float launchAngle = 0f;
    public float projectileDamage = 10f;
    public float projectileSpeed = 12f;
    public float projectileSpeedSpreadMultiplier = 0.1f;
    public float projectileTravelDistance;
    public int projectileCount = 1;
    public float angleSpread = 0f;
    public LayerMask whatIsDamageable;
}
