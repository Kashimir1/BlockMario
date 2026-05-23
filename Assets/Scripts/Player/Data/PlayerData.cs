using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="newPlayerData", menuName = "Data/Player Data/Base Data")]
public class PlayerData : ScriptableObject
{
    [Header("Move State")]
    public float movementVelocity = 10f;
    
    [Header("Jump State")]
    public float jumpVelocity = 20f;
    public int amountOfJumps = 2;

    [Header("Wall Jump State")]
    public bool wallJump = false;
    public float wallJumpVelocity = 20f;
    public float wallJumpTime = 0.4f;
    public Vector2 wallJumpAngle = new Vector2(1,2);

    [Header("In Air State")]
    public float coyoteTime = 0.2f;
    public float variableJumpHeightMultiplier = 0.5f;

    [Header ("Wall Slide State")]
    public float wallSlideVelocity = 3.0f;

    [Header("Wall Climb State")]
    public float wallClimbVelocity = 3.0f;
    
    [Header("Ledge Climb State")]
    public Vector2 startOffset = new Vector2(0.45f, 0.33f);
    public Vector2 stopOffset = new Vector2(0.45f, 1.5f);
    public Vector2 lowStopOffset = new Vector2(0.45f, 1.5f);

    [Header("Dash State")]
    public bool dash = false;
    public float dashCooldown = 0.5f;
    public float dashTime = 0.2f;
    public float dashVelocityX = 30.0f;
    public float dashVelocityY = 1.0f;
    public float drag = 10.0f;
    public float distBetweenAfterImages = 0.5f;
    
    [Header("Crouch States")]
    public float crouchMovementVelocity = 3f;
    public float crouchColliderHeight = 0.9f;
    public float standColliderHeight = 1.9f;

    [Header("Attack State")]
    public float attackMovementVelocity = 2.0f;
    public float attackDamage = 10.0f;
    public float attackKnockbackStr = 10.0f;
    public Vector2 attackKnockbackAng =  new Vector2(1f, 1f);


    [Header("General")]
    public int maxHealth = 20;
    public float invuTime = 1f;
    public GameObject hitParticle;

}
