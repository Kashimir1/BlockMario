using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    public Vector2 RawMovementInput { get; private set; }
    public int NormInputX { get; private set; }
    public int NormInputY { get; private set; }
    public bool JumpInput { get; private set; }
    public bool JumpInputStop { get; private set; }
    public bool DashInput { get; private set; }
    public bool DashInputStop { get; private set; }
    public bool GrabInput { get; private set; }
    public bool AttackInput { get; private set; }
    public bool AttackInputStop { get; private set; }
    public bool InteractionInput { get; private set; }
    public bool InteractionInputStop { get; private set; }

    [SerializeField]
    private float inputHoldTime = 0.2f;

    private bool lockMovementInputs = false;
    private bool lockActionInputs = false;

    private float jumpInputStartTime;
    private float dashInputStartTime;
    private float attackInputStartTime;
    private float interactionInputStartTime;

    private void Update()
    {
        if (!lockMovementInputs)
        {
            CheckJumpInputHoldTime();
            CheckDashInputHoldTime();
            CheckAttackInputHoldTime();
        }

        CheckInteractionInputHoldTime();  // Always check for interaction input hold time
    }

    public void OnAttackInput(InputAction.CallbackContext context)
    {
        /*
        if (lockActionInputs) return;

        if (context.started)
        {
            AttackInput = true;
            AttackInputStop = false;
            attackInputStartTime = Time.time;
        }

        if (context.canceled)
        {
            AttackInputStop = true;
        }
        */
    }

    public void OnMoveInput(InputAction.CallbackContext context)
    {
        if (lockMovementInputs) return;

        RawMovementInput = context.ReadValue<Vector2>();
        NormInputX = Mathf.RoundToInt(RawMovementInput.x);
        NormInputY = Mathf.RoundToInt(RawMovementInput.y);
    }

    public void OnJumpInput(InputAction.CallbackContext context)
    {
        if (lockActionInputs) return;

        if (context.started)
        {
            JumpInput = true;
            JumpInputStop = false;
            jumpInputStartTime = Time.time;
        }
        if (context.canceled)
        {
            JumpInputStop = true;
        }
    }

    public void OnDashInput(InputAction.CallbackContext context)
    {
        /*
        if (lockActionInputs) return;

        if (context.started)
        {
            DashInput = true;
            DashInputStop = false;
            dashInputStartTime = Time.time;
        }
        if (context.canceled)
        {
            DashInputStop = true;
        }
        */

    }

    public void OnGrabInput(InputAction.CallbackContext context)
    {
        /*
        if (lockActionInputs) return;

        if (context.started)
        {
            GrabInput = true;
        }
        if (context.canceled)
        {
            GrabInput = false;
        }
        */
    }

    public void OnInteractionInput(InputAction.CallbackContext context)
    {
        /*
        if (context.started)
        {
            InteractionInput = true;
            InteractionInputStop = false;
            interactionInputStartTime = Time.time;
        }

        if (context.canceled)
        {
            InteractionInputStop = true;
        }
        */
    }

    public void UseJumpInput() => JumpInput = false;
    public void UseDashInput() => DashInput = false;
    public void UseAttackInput() => AttackInput = false;
    public void UseInteractionInput() => InteractionInput = false;

    private void CheckJumpInputHoldTime()
    {
        if (Time.time >= jumpInputStartTime + inputHoldTime)
        {
            JumpInput = false;
        }
    }

    private void CheckDashInputHoldTime()
    {
        if (Time.time >= dashInputStartTime + inputHoldTime)
        {
            DashInput = false;
        }
    }

    private void CheckAttackInputHoldTime()
    {
        if (Time.time >= attackInputStartTime + inputHoldTime)
        {
            AttackInput = false;
        }
    }

    private void CheckInteractionInputHoldTime()
    {
        if (Time.time >= interactionInputStartTime + inputHoldTime)
        {
            InteractionInput = false;
        }
    }

    public void LockMovementInputs()
    {
        RawMovementInput = Vector2.zero;
        NormInputX = 0;
        NormInputY = 0;
        lockMovementInputs = true;
    }

    public void UnlockMovementInputs()
    {
        lockMovementInputs = false;
    }

    public void LockActionInputs()
    {
        JumpInput = false;
        DashInput = false;
        AttackInput = false;
        GrabInput = false;
        lockActionInputs = true;
    }

    public void UnlockActionInputs()
    {
        lockActionInputs = false;
    }
}
