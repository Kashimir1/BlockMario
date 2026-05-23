using System.Collections;
using UnityEngine;

public class MagicManager : MonoBehaviour
{
    private Camera mainCamera;
    private Material overlayMaterial;

    private static int waveDistanceFromCenter = Shader.PropertyToID("_mWaveDistanceFromCenter");
    private static int ringSpawnPosition = Shader.PropertyToID("_mRingSpawnPosition");

    private void Awake()
    {
        mainCamera = Camera.main; // Cache the main camera
        if (mainCamera == null) {
            Debug.LogError("No camera");
        }

        // Reference the material on the EffectOverlay object
        overlayMaterial = GameObject.Find("EffectOverlay").GetComponent<SpriteRenderer>().material;
    }

private void Start()
{
    mainCamera = Camera.main;
    GameObject overlayObject = GameObject.Find("EffectOverlay");
    
    if (overlayObject == null)
    {
        Debug.LogError("EffectOverlay object not found in the scene.");
        return;
    }

    overlayMaterial = overlayObject.GetComponent<SpriteRenderer>().material;
    
    if (overlayMaterial == null)
    {
        Debug.LogError("Overlay material not found on EffectOverlay.");
    }
}


    public void EmitMagic(Vector3 position, float distance)
    {
        EmitMagicShockwave(position, distance); 
        
        Collider2D[] objectsInRange = Physics2D.OverlapCircleAll(position, distance, LayerMask.GetMask("Enemy", "InteractiveObject"));
        foreach (Collider2D obj in objectsInRange)
        {
            IMagicReactable reactable = obj.GetComponentInParent<IMagicReactable>();
            if (reactable != null)
            {
                reactable.ReactToMagic(position, 1.0f);  // Adjust the intensity as needed
            }
        }
    }

    public void EmitMagicShockwave(Vector3 position, float distance)
    {
        // Check if the camera is still valid
        if (mainCamera == null)
        {
            Debug.LogWarning("Main Camera is missing. Shockwave not emitted.");
            return; // Exit if the camera is not found
        }

        // Convert the world position of the sound emission to viewport space
        Vector3 viewportPosition = mainCamera.WorldToViewportPoint(position);

        // Set the shader's _RingSpawnPosition to the correct viewport location
        overlayMaterial.SetVector(ringSpawnPosition, new Vector2(viewportPosition.x, viewportPosition.y));

        // Scale the end position of the shockwave based on the distance
        float endPos = distance / (2f * mainCamera.orthographicSize); // Normalize the distance to the camera height

        // Start the shockwave animation
        StartCoroutine(AnimateMagicwave(endPos));
    }


    private IEnumerator AnimateMagicwave(float endPos)
    {
        float startPos = -0.1f;
        overlayMaterial.SetFloat(waveDistanceFromCenter, startPos);

        float currentPos = startPos;
        while (currentPos < endPos)
        {
            currentPos += Time.deltaTime * 5f; // Adjust speed as needed
            overlayMaterial.SetFloat(waveDistanceFromCenter, currentPos);
            yield return null;
        }

        overlayMaterial.SetFloat(waveDistanceFromCenter, -0.1f);
        // Reset or keep the wave at the last position, depending on your effect
    }
}
