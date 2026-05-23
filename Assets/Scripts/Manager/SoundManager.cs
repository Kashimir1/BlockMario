using System.Collections;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    private Camera mainCamera;
    private Material overlayMaterial;

    private static int waveDistanceFromCenter = Shader.PropertyToID("_WaveDistanceFromCenter");
    private static int ringSpawnPosition = Shader.PropertyToID("_RingSpawnPosition");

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

    public void EmitSound(Vector3 position, float distance)
    {
        EmitSoundShockwave(position, distance); 
        
        Collider2D[] objectsInRange = Physics2D.OverlapCircleAll(position, distance, LayerMask.GetMask("Enemy", "InteractiveObject"));
        foreach (Collider2D obj in objectsInRange)
        {
            ISoundReactable reactable = obj.GetComponentInParent<ISoundReactable>();
            if (reactable != null)
            {
                reactable.ReactToSound(position, 1.0f);  // Adjust the intensity as needed
            }
        }
    }

    public void EmitSoundShockwave(Vector3 position, float distance)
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
        StartCoroutine(AnimateShockwave(endPos));
    }

    private IEnumerator AnimateShockwave(float endPos)
    {
        float startPos = -0.1f;
        overlayMaterial.SetFloat(waveDistanceFromCenter, startPos);

        float currentPos = startPos;
        while (currentPos < endPos)
        {
            currentPos += Time.deltaTime * 3f; // Adjust speed as needed
            overlayMaterial.SetFloat(waveDistanceFromCenter, currentPos);
            yield return null;
        }

        overlayMaterial.SetFloat(waveDistanceFromCenter, -0.1f);
        // Reset or keep the wave at the last position, depending on your effect
    }

}
