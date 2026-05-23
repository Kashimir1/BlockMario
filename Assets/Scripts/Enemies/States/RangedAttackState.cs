using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RangedAttackState : AttackState
{
    protected D_RangedAttack stateData;

    protected GameObject projectile;
    protected Projectile projectileScript;
    
    public RangedAttackState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, Transform attackPosition, D_RangedAttack stateData) : base(entity, stateMachine, animBoolName, attackPosition)
    {
        this.stateData = stateData;
    }

    public override void DoChecks()
    {
        base.DoChecks();

    }
    public override void Enter()
    {
        base.Enter();
        
        
    }
    
    public override void Exit()
    {
        base.Exit();
    }
    
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        
    }
    
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }

    public override void TriggerAttack()
    {
    base.TriggerAttack();

    float angleStep = stateData.angleSpread / Mathf.Max(stateData.projectileCount - 1, 1);
    float startingAngle = -stateData.angleSpread / 2;

    for (int i = 0; i < stateData.projectileCount; i++)
    {
        float currentAngle = startingAngle + (i * angleStep) + stateData.launchAngle;
        Quaternion rotation = Quaternion.Euler(0, 0, currentAngle);
        projectile = GameObject.Instantiate(stateData.projectile, attackPosition.position, rotation);
        projectileScript = projectile.GetComponent<Projectile>();
        projectileScript.FireProjectile(currentAngle, stateData.projectileSpeed, stateData.projectileSpeedSpreadMultiplier, stateData.projectileTravelDistance, stateData.projectileDamage, stateData.whatIsDamageable, core.Movement.FacingDirection);
    }
    }

    public override void FinishAttack()
    {
        base.FinishAttack();
    }
}
