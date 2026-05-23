using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmbushState : State
{
    protected D_AmbushState stateData;

    protected bool isPlayerInAmbushDetectionRange;
    protected bool isGrounded;
    protected bool isTouchingCeiling;
    protected string ambushType;
    private float originalGravity;
    private Rigidbody2D rb;

    public AmbushState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_AmbushState stateData) : base(entity, stateMachine, animBoolName)
    {
        this.stateData = stateData;
    }

    public override void DoChecks()
    {
        base.DoChecks();
        isPlayerInAmbushDetectionRange = entity.CheckPlayerInAmbushDetectionRange(); // Replace with your actual player detection logic
        isGrounded = core.CollisionSenses.GroundCheck;
        isTouchingCeiling = core.CollisionSenses.Ceiling;
    }

    public override void Enter()
    {
        base.Enter();
        rb = entity.transform.Find("Alive").GetComponent<Rigidbody2D>();
        ambushType = stateData.ambushType;
        core.Movement.SetVelocityX(0f);
        originalGravity = rb.gravityScale;

        if (ambushType == "Hanging")
        {
            originalGravity = rb.gravityScale;
            // Specific enter logic for hanging state
        
            rb.gravityScale = -1f;
        }
        else if (ambushType == "Ground")
        {
            // Specific enter logic for hiding underground state
        }
        else if (ambushType == "Underground")
        {
            // Specific enter logic for hiding underground state
        }
    }

    public override void Exit()
    {
        base.Exit();    
        rb.gravityScale = originalGravity;
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();        
        core.Movement.SetVelocityX(0f);
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }

    protected virtual void OnPlayerDetected()
    {
        if (ambushType == "Hanging")
        {
//           stateMachine.ChangeState(entity.flyingState); // Assuming entity has a flyingState for bats
        }
        else if (ambushType == "Underground")
        {
//            stateMachine.ChangeState(entity.emergeState); // Assuming entity has an emergeState for burrowing enemies
        }
    }
}

