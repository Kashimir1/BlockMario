using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionSenses : CoreComponent
{
    #region Check Transforms
    
    public Transform GroundCheck 
    { 
        get 
        {
            if(groundCheck)
                return groundCheck;

            Debug.LogError("No Ground Check on " + core.transform.parent.name);
            return null;
        } 
        private set => groundCheck = value; 
    }
    public Transform CeilingCheck 
    {         
        get 
        {
            if(ceilingCheck)
                return ceilingCheck;

            Debug.LogError("No Ceiling Check on " + core.transform.parent.name);
            return null;
        }
        private set => ceilingCheck = value; }
        
    public Transform WallCheck 
    { 
        get 
        {
            if(wallCheck)
                return wallCheck;

            Debug.LogError("No Wall Check on " + core.transform.parent.name);
            return null;
        }
        private set => wallCheck = value; }
    public Transform LowWallCheck 
    {
        get 
        {
            if(lowWallCheck)
                return lowWallCheck;

            Debug.LogError("No LowWall Check on " + core.transform.parent.name);
            return null;
        }
         private set => lowWallCheck = value; }
    public Transform LedgeCheckHorizontal 
    { 
        get 
        {
            if(ledgeCheckHorizontal)
                return ledgeCheckHorizontal;

            Debug.LogError("No ledgeCheckHorizontal on " + core.transform.parent.name);
            return null;
        }
        private set => ledgeCheckHorizontal = value; }
    public Transform LedgeCheckVertical {
        get 
        {
            if(ledgeCheckVertical)
                return ledgeCheckVertical;

            Debug.LogError("No ledgeCheckVertical on " + core.transform.parent.name);
            return null;
        }        
         private set => ledgeCheckVertical  = value; }
    public float GroundCheckRadius { get => groundCheckRadius; set => groundCheckRadius = value; }
    public float WallCheckDistance { get => wallCheckDistance; set => wallCheckDistance = value; }
    public LayerMask WhatIsGround { get => whatIsGround; set => whatIsGround = value; }
    public LayerMask WhatIsEnemy { get => whatIsEnemy; set => whatIsEnemy = value; }

    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform ceilingCheck;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private Transform lowWallCheck;
    [SerializeField] private Transform ledgeCheckHorizontal;
    [SerializeField] private Transform ledgeCheckVertical;
    [SerializeField] private float groundCheckRadius;
    [SerializeField] private float wallCheckDistance;
    [SerializeField] private LayerMask whatIsGround;
    [SerializeField] private LayerMask whatIsEnemy;

    #endregion

    #region Checks
    public bool Ground
    {
        get => Physics2D.OverlapCircle(GroundCheck.position,groundCheckRadius,whatIsGround);
    }        
    public bool Ceiling
    {
        get => Physics2D.OverlapCircle(CeilingCheck.position,groundCheckRadius,whatIsGround);
    }
    public bool WallFront
    {
        get => Physics2D.Raycast(WallCheck.position, Vector2.right * core.Movement.FacingDirection, wallCheckDistance, whatIsGround);
    }
    public bool LowWallFront
    {
        get => Physics2D.Raycast(LowWallCheck.position, Vector2.right * core.Movement.FacingDirection, wallCheckDistance, whatIsGround);
    }
    public bool WallBack
    {
        get => Physics2D.Raycast(WallCheck.position, Vector2.right * -core.Movement.FacingDirection, wallCheckDistance, whatIsGround);
    }
    public bool LowWallBack
    {
        get => Physics2D.Raycast(LowWallCheck.position, Vector2.right * -core.Movement.FacingDirection, wallCheckDistance, whatIsGround);
    }
    public bool LedgeHorizontal
    {
        get => Physics2D.Raycast(LedgeCheckHorizontal.position, Vector2.right * core.Movement.FacingDirection, wallCheckDistance, whatIsGround);
    }   
    public bool LedgeVertical
    {
        get => Physics2D.Raycast(LedgeCheckVertical.position, Vector2.down, wallCheckDistance, whatIsGround);
    }

    public bool WallInRadius
    {
        get => Physics2D.OverlapCircle(WallCheck.position, wallCheckDistance, whatIsGround);
    }
    public float CheckDirectionForWall(Vector2 direction)
    {
        RaycastHit2D hit = Physics2D.Raycast(WallCheck.position, direction, wallCheckDistance, whatIsGround);
        if (hit.collider != null)
        {
            return hit.distance;
        }
        return wallCheckDistance;
    }

        private void OnDrawGizmos()
    {
        if (CeilingCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(CeilingCheck.position, groundCheckRadius);
        }
        if (GroundCheck != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(GroundCheck.position, groundCheckRadius);
        }
    }
    public IStompable StompableTarget
    {
        get
        {
            Collider2D hit = Physics2D.OverlapCircle(GroundCheck.position, groundCheckRadius, whatIsEnemy);
            if (hit != null)
            {
                return hit.GetComponentInParent<IStompable>();
            }
            return null;
        }
    }
    #endregion
}
