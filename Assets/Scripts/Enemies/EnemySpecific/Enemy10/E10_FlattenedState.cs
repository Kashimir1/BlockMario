using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E10_FlattenedState : FlattenedState
{
    private Enemy10 enemy;

    public E10_FlattenedState(GameEntityBase entity, FiniteStateMachine stateMachine, string animBoolName, D_FlattenedState stateData, Enemy10 enemy)
        : base(entity, stateMachine, animBoolName, stateData)
    {
        this.enemy = enemy;
    }


    public override void Enter()
    {
        base.Enter();

        isFlattenDurationOver = false;
        entity.StartCoroutine(FlattenAndDie());

        // Squash VISUALS, not the root
        Transform vis = entity.aliveGO != null ? entity.aliveGO.transform : entity.transform;

        Vector3 originalScale = vis.localScale;
        Vector3 squashScale = stateData.flattenedScale;

        vis.localScale = squashScale;

        float yOffset = (originalScale.y - squashScale.y) * 0.5f;

        // Offset in LOCAL space
        var lp = vis.localPosition;
        vis.localPosition = new Vector3(lp.x, lp.y - yOffset, lp.z);

        core.Movement.SetVelocityZero();

        if (stateData.disableColliderOnFlatten)
        {
            Collider2D col = entity.GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
        }
    }
    

    public override void Exit()
    {
        base.Exit();

        // Cleanup or reset logic if needed (unlikely in flattened state)
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        // E10 is a simple enemy, so no transitions expected
        // If pooled, you could monitor for reactivation conditions here
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}
