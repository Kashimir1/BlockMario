using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E5_ReturnToAmbushState : ReturnToAmbushState
{
    private Enemy5 enemy;
    private Rigidbody2D rb;
    private float originalGravity;

    public E5_ReturnToAmbushState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_ReturnToAmbushState stateData, Enemy5 enemy) 
        : base(entity, stateMachine, animBoolName, stateData)
    {
        this.enemy = enemy;
    }

    public override void Enter()
    {
        base.Enter();
        rb = entity.transform.Find("Alive").GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            originalGravity = rb.gravityScale;
            rb.gravityScale = 0f; // Disable gravity for smooth flying
            Debug.Log("Gravity disabled for ReturnToAmbushState.");
        }
        else
        {
            Debug.LogError("Rigidbody2D is null in E5_ReturnToAmbushState");
        }

        SetRandomDirectionToAmbush();
    }

    public override void Exit()
    {
        base.Exit();
        if (rb != null)
        {
            rb.gravityScale = originalGravity;
        }
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        DoChecks();

        if (isPlayerInAmbushDetectionRange)
        {
            stateMachine.ChangeState(enemy.flyState); // Assuming there's a fly state for flying enemies
        }
        else if (isAtAmbushPoint)
        {
            stateMachine.ChangeState(enemy.ambushState);
        }
        else
        {
            if (movementDirection == Vector2.zero)
            {
                SetRandomDirectionToAmbush();
            }

            if (core != null && core.Movement != null)
            {
                core.Movement.SetVelocity(stateData.returnSpeed, movementDirection, 1);
            }
            else
            {
                Debug.LogError("Core or Core.Movement is null in E5_ReturnToAmbushState");
            }
        }
    }

    protected override bool CheckIfAtAmbushPoint()
    {
        return core != null && core.CollisionSenses != null && core.CollisionSenses.Ceiling;
    }

    protected override void SetRandomDirectionToAmbush()
    {
        // Randomly choose an upward direction to move towards the roof
        float randomAngle = Random.Range(60f, 120f); // Adjust the range as needed for upward movement
        movementDirection = new Vector2(Mathf.Cos(randomAngle * Mathf.Deg2Rad), Mathf.Sin(randomAngle * Mathf.Deg2Rad));
    }
}
