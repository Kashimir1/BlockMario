using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlattenedState : State
{
    protected D_FlattenedState stateData;

    protected bool isFlattenDurationOver;
    protected bool isGrounded;

    public FlattenedState(GameEntityBase entity, FiniteStateMachine stateMachine, string animBoolName, D_FlattenedState stateData)
        : base(entity, stateMachine, animBoolName)
    {
        this.stateData = stateData;
    }

    public override void DoChecks()
    {
        base.DoChecks();
        isGrounded = core.CollisionSenses.Ground;
    }
    
    public override void Enter()
    {
        base.Enter();
        foreach (var col in entity.GetComponentsInChildren<Collider2D>())
        {
            col.enabled = false;
        }

        // Optional: freeze physics completely
        if (entity.TryGetComponent<Rigidbody2D>(out var rb))
        {
            rb.velocity = Vector2.zero;
            rb.simulated = false;
        }

        // THEN do your squish visuals
        Transform vis = entity.aliveGO.transform;

        Vector3 originalScale = vis.localScale;
        Vector3 squashScale = stateData.flattenedScale;
        vis.localScale = squashScale;

        float yOffset = (originalScale.y - squashScale.y) * 0.5f;
        var lp = vis.localPosition;
        vis.localPosition = new Vector3(lp.x, lp.y - yOffset, lp.z);

        entity.StartCoroutine(FlattenAndDie());
    }


    public override void LogicUpdate()
    {
        base.LogicUpdate();

        // Optional transitions can be handled here by derived classes
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }

    protected virtual IEnumerator FlattenAndDie()
    {
        Debug.Log("Coroutine Started");
        if (entity.HitboxCollider != null)
            entity.HitboxCollider.enabled = false;

        core.Movement.SetVelocityZero();

        yield return new WaitForSeconds(stateData.flattenedDuration);

        if (stateData.destroyOnFlatten)
        {
            GameObject.Destroy(entity.gameObject);
        }
        else
        {
            // Don't disable Core GO. Disable the enemy logic component instead.
            var enemy = entity.GetComponent<Enemy10>();
            if (enemy) enemy.enabled = false;
        }
    }


}
