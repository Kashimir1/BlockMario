using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E7_PlayerDetectedState : PlayerDetectedState
{
    private Enemy7 enemy;
    private Rigidbody2D rb;
    private float originalGravity;

    public E7_PlayerDetectedState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_PlayerDetected stateData, Enemy7 enemy) : base(entity, stateMachine, animBoolName, stateData)
    {
        this.enemy = enemy;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
        SpawnRat();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (performLongRangeAction)
        {
            stateMachine.ChangeState(enemy.tauntState);
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }

    private void SpawnRat()
    {
        if (enemy.ratPrefab != null && enemy.ratSpawnPoint != null)
        {
            GameObject rat = GameObject.Instantiate(enemy.ratPrefab, enemy.ratSpawnPoint.position, Quaternion.identity);
            ApplyKnockbackToRat(rat);
        }
        else
        {
            Debug.LogError("Rat prefab or spawn point is not assigned.");
        }
    }

    private void ApplyKnockbackToRat(GameObject rat)
    {
        Core ratCore = rat.GetComponentInChildren<Core>();
        if (ratCore != null)
        {
            Combat ratCombat = ratCore.GetComponentInChildren<Combat>();
            if (ratCombat != null)
            {
                Vector2 knockbackDirection = (rat.transform.position - enemy.transform.position).normalized;
                 knockbackDirection.y = Mathf.Abs(knockbackDirection.y) - 0.9f; // Increase the vertical component for a higher arc
                knockbackDirection.Normalize();

                float knockbackStrength = 40f; // Adjust the knockback strength as needed
                int knockbackDirectionSign = knockbackDirection.x > 0 ? 1 : -1; 
            
                ratCombat.Knockback(knockbackDirection, knockbackStrength, knockbackDirectionSign);
            }
            else
            {
                Debug.LogError("Rat does not have a Combat component.");
            }
        }
        else
        {
            Debug.LogError("Rat does not have a Core component.");
        }
    }    
    public override void EndState()
    {
        base.EndState();
        performLongRangeAction = true;
    }
}
