using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyState : State
{
    protected D_FlyState stateData;
    protected bool isPlayerInAmbushDetectionRange;
    protected bool isPlayerInMinAgroRange;
    protected bool isPlayerInMaxAgroRange;
    protected bool isGrounded; // Might not be needed for flying entities
    protected bool isChangeDirectionTimeOver;
    protected float changeDirectionTime;
    protected Vector2 movementDirection;
    protected Vector2 smoothDirection;
    protected bool isFlyTimeOver;
    protected float flyTime;
    protected bool isDetectingWall;
    private Rigidbody2D rb;
    private float originalGravity;
    private Vector2 velocity = Vector2.zero;

    public FlyState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_FlyState stateData) 
        : base(entity, stateMachine, animBoolName)
    {
        this.stateData = stateData;
    }

    public override void DoChecks()
    {
        base.DoChecks();

        isPlayerInAmbushDetectionRange = entity.CheckPlayerInAmbushDetectionRange();
        isPlayerInMinAgroRange = entity.CheckPlayerInMinAgroRange();
        isPlayerInMaxAgroRange = entity.CheckPlayerInMaxAgroRange();
        isDetectingWall = core.CollisionSenses.WallInRadius; // Check for walls in radius
    }

    public override void Enter()
    {
        base.Enter();
        isFlyTimeOver = false;
        SetRandomDirection();
        SetRandomChangeDirectionTime();
        SetRandomFlyTime();
        rb = entity.transform.Find("Alive").GetComponent<Rigidbody2D>();
        originalGravity = rb.gravityScale;
        rb.gravityScale = 0f; // Disable gravity for smooth flying
    }

    public override void Exit()
    {
        base.Exit();
        rb.gravityScale = originalGravity;
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (Time.time >= startTime + changeDirectionTime)
        {
            isChangeDirectionTimeOver = true;
            SetRandomDirection();
            SetRandomChangeDirectionTime();
        }
        if ((flyTime > 0) && Time.time >= startTime + flyTime)
        {
            isFlyTimeOver = true;
        }

        if (isDetectingWall)
        {
            SetDirectionAwayFromWall();
        }

        // Smoothly interpolate movement direction
        smoothDirection = Vector2.SmoothDamp(smoothDirection, movementDirection, ref velocity, stateData.directionChangeSmoothTime);

        // Apply movement
        core.Movement.SetVelocity(stateData.flyingSpeed, smoothDirection, 1);

        // Check if we need to flip the entity
        if (smoothDirection.x < 0 && core.Movement.FacingDirection > 0)
        {
            core.Movement.Flip();
        }
        else if (smoothDirection.x > 0 && core.Movement.FacingDirection < 0)
        {
            core.Movement.Flip();
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }

    private void SetRandomDirection()
    {
        // Randomly choose a direction to move
        float randomAngle = Random.Range(0f, 360f);
        movementDirection = new Vector2(Mathf.Cos(randomAngle), Mathf.Sin(randomAngle));
    }

    private void SetRandomChangeDirectionTime()
    {
        changeDirectionTime = Random.Range(stateData.minChangeDirectionTime, stateData.maxChangeDirectionTime);
    }

    private void SetRandomFlyTime()
    {
        flyTime = Random.Range(stateData.minFlyTime, stateData.maxFlyTime);
    }

    private void SetDirectionAwayFromWall()
    {
        int maxAttempts = 10;
        float maxAngle = 360f;
        Vector2[] directions = new Vector2[maxAttempts];
        float[] distances = new float[maxAttempts];

        for (int i = 0; i < maxAttempts; i++)
        {
            float angle = Random.Range(0f, maxAngle) * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            directions[i] = direction;
            distances[i] = core.CollisionSenses.CheckDirectionForWall(direction);
        }

        float maxDistance = Mathf.Max(distances);
        int bestDirectionIndex = System.Array.IndexOf(distances, maxDistance);

        if (maxDistance > 0)
        {
            movementDirection = directions[bestDirectionIndex];
        }
        else
        {
            movementDirection = -movementDirection;
        }
    }
}
