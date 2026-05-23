using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationToStateMachine : MonoBehaviour
{
    public AttackState attackState;
    public DeadState deadState;
    public PlayerDetectedState playerDetectedState;
    public AmbushReleaseState ambushReleaseState;

    private void TriggerAttack() 
    {
        attackState.TriggerAttack();    
    }
    
    private void FinishAttack() 
    {
        attackState.FinishAttack();
    }
    public void DieStart() 
    {
        deadState.DieStart();
    }
    public void DieEnd() 
    {
        deadState.DieEnd();
    }    
    public void ReturnGravity() 
    {
        if (ambushReleaseState != null)
        {
            ambushReleaseState.ReturnGravity();
        }
    }
    public void EndState() 
    {
        if (playerDetectedState != null)
        {
            playerDetectedState.EndState();
        }
        if (ambushReleaseState != null)
        {
            ambushReleaseState.EndState();
        }
    }
}