using System.Linq;

using UnityEngine;

public class DialoguePortraitAnimator : MonoBehaviour
{
    [SerializeField] private Animator playerPortraitAnimator;
    private Animator npcPortraitAnimator;

    public void SetPlayerAnimator(Animator playerAnimator)
    {
        playerPortraitAnimator = playerAnimator;
    }

    public void SetNPCAnimator(Animator npcAnimatorComponent, RuntimeAnimatorController npcController)
    {
        npcPortraitAnimator = npcAnimatorComponent;
        npcPortraitAnimator.runtimeAnimatorController = npcController;
    }

    public void UpdatePortraitAnimations(string playerTrigger, string npcTrigger, bool isShocked)
    {
        // Reset player animation triggers
        if (playerPortraitAnimator != null)
        {
            foreach (AnimatorControllerParameter parameter in playerPortraitAnimator.parameters)
            {
                if (parameter.type == AnimatorControllerParameterType.Bool)
                {
                    playerPortraitAnimator.SetBool(parameter.name, false);
                }
            }

            // Set the new player trigger
            if (!string.IsNullOrEmpty(playerTrigger))
            {
                playerPortraitAnimator.SetBool(playerTrigger, true);
            }
        }

        // Reset NPC animation triggers
        if (npcPortraitAnimator != null)
        {
            foreach (AnimatorControllerParameter parameter in npcPortraitAnimator.parameters)
            {
                if (parameter.type == AnimatorControllerParameterType.Bool && parameter.name != "isTalking")
                {
                    npcPortraitAnimator.SetBool(parameter.name, false);
                }
            }

            // Set the isShocked state
            npcPortraitAnimator.SetBool("isShocked", isShocked);

            // Set the new NPC trigger
            if (!string.IsNullOrEmpty(npcTrigger))
            {
                npcPortraitAnimator.SetBool(npcTrigger, true);
            }
        }
    }


    private void ResetAllAnimatorBoolsExceptTalking(Animator animator)
    {
        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.type == AnimatorControllerParameterType.Bool && parameter.name != "isTalking")
            {
                animator.SetBool(parameter.name, false);
            }
        }
        animator.Update(0); // Force update
    }

    public void SetTalking(bool isTalking)
    {
        if (npcPortraitAnimator != null && npcPortraitAnimator.parameters.Any(p => p.name == "isTalking"))
        {
            npcPortraitAnimator.SetBool("isTalking", isTalking);
        }

        if (playerPortraitAnimator != null && playerPortraitAnimator.parameters.Any(p => p.name == "isTalking"))
        {
            playerPortraitAnimator.SetBool("isTalking", isTalking);
        }
    }

    public void ResetPortraitAnimations()
    {
        if (playerPortraitAnimator != null)
        {
            playerPortraitAnimator.SetBool("isTalking", false);
        }

        if (npcPortraitAnimator != null)
        {
            npcPortraitAnimator.SetBool("isTalking", false);
        }
    }
}
