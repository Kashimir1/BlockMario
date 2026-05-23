using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollowObject : MonoBehaviour
{
    private Transform playerTransform;

    [SerializeField] private float flipYRotationTime = 0.5f;

    private Coroutine turnCoroutine;

    private Player player;

    private bool isFacingRight;

    private void Start() 
    {
        // Find the player transform by tag
        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
        {
            playerTransform = playerObject.transform;
            player = playerObject.GetComponent<Player>();
        }
        else 
        {
            Debug.LogError("Player not found in the scene!");
            return;
        }

        // Check the player's facing direction
        if (player != null && player.Core != null && player.Core.Movement != null)
        {
            isFacingRight = player.Core.Movement.FacingDirection > 0;
        }
        else
        {
            Debug.LogError("Player's Core or Movement component not found!");
        }
    }

    private void FixedUpdate() 
    {
        // Check if the playerTransform is still valid
        if (playerTransform != null)
        {
            transform.position = playerTransform.position;
        }
        else
        {
            Debug.LogWarning("Player transform is null. Camera cannot follow.");
        }
    }

    public void CallTurn() 
    {
        turnCoroutine = StartCoroutine(FlipYLerp());
    }

    private IEnumerator FlipYLerp()
    {
        float startRotation = transform.localEulerAngles.y;
        float endRotationAmount = DetermineEndRotation();
        float yRotation = 0f;

        float elapsedTime = 0f;
        while (elapsedTime < flipYRotationTime)
        {
            elapsedTime += Time.deltaTime;
            yRotation = Mathf.Lerp(startRotation, endRotationAmount, (elapsedTime / flipYRotationTime));
            transform.rotation = Quaternion.Euler(0f, yRotation, 0f);
            yield return null;
        }
    }

    private float DetermineEndRotation()
    {
        isFacingRight = !isFacingRight;

        if (isFacingRight)
        {
            Debug.Log("Right");
            return 180f;
        }
        else
        {
            Debug.Log("Left");
            return 0f;
        }
    }
}
