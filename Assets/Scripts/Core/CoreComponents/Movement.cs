using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : CoreComponent
{
    public Rigidbody2D Rb { get; private set; }
    public int FacingDirection { get; private set; }
    public Vector2 CurrentVelocity { get; private set; }
    private Vector2 workspace;
    public bool CanSetVelocity { get; set; }
    public Transform playerTransform;

    [SerializeField]
    private GameObject cameraFollowGO;
    private CameraFollowObject cameraFollowObject;

    public override void Initialize(Core core)
    {
        base.Initialize(core);
        Rb = GetComponentInParent<Rigidbody2D>();

        if (Rb == null)
        {
            Debug.LogError("Rigidbody2D component not found for Movement");
        }

        FacingDirection = 1;
        CanSetVelocity = true;
        playerTransform = GameObject.FindWithTag("Player").transform;
        if (cameraFollowGO != null)
        {
            cameraFollowObject = cameraFollowGO.GetComponent<CameraFollowObject>();
        }
    }

    public void LogicUpdate()
    {
        if (Rb == null)
        {
            Debug.LogError("Rigidbody2D is not assigned for " + transform.name);
            return;
        }

        CurrentVelocity = Rb.velocity;
    }

    #region Set Functions   
    public void SetVelocityZero()
    {
        workspace = Vector2.zero;
        SetFinalVelocity();
    } 
    public void SetVelocity(float velocity, Vector2 angle, int direction)
    {
        angle.Normalize();    
        workspace.Set(angle.x * velocity * direction, angle.y * velocity);
        SetFinalVelocity();
    }

    public void SetVelocityX(float velocity)
    {
        workspace.Set(velocity, CurrentVelocity.y);
        SetFinalVelocity();
    }

    public void SetVelocityY(float velocity)
    {
        workspace.Set(CurrentVelocity.x, velocity);
        SetFinalVelocity();
    }
    private void SetFinalVelocity() {
        if (CanSetVelocity)
        {
        Rb.velocity = workspace;
        CurrentVelocity = workspace;
        }
    }
    #endregion
    public void CheckIfShouldFlip(int xInput)
    {
        if((xInput != 0 && xInput != FacingDirection))
        {
            Flip();
        }
    }    
    public void Flip()
    {
        FacingDirection *= -1;
        Rb.transform.Rotate(0.0f, 180.0f, 0.0f);
        if (cameraFollowObject != null)
        {
            cameraFollowObject.CallTurn();
        }
    }
    public void SetFacingDirection(int direction)
    {
        if (direction != FacingDirection)
        {
            Flip();
        }
    }
    public void FacePlayer()
    {
        if (playerTransform == null)
        {
            Debug.LogError("Player transform is not assigned for " + transform.name);
            return;
        }

        Vector3 directionToPlayer = playerTransform.position - Rb.transform.position;
        if (directionToPlayer.x > 0 && FacingDirection < 0)
        {
            Flip();
        }
        else if (directionToPlayer.x < 0 && FacingDirection > 0)
        {
            Flip();
        }
    }

    private void LogHierarchy(Transform currentTransform, string indent = "")
    {
        Debug.Log(indent + currentTransform.name);
        foreach (Transform child in currentTransform)
        {
            LogHierarchy(child, indent + "  ");
        }
    }
}
