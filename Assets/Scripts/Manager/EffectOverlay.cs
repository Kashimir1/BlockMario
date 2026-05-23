using UnityEngine;

public class EffectOverlay : MonoBehaviour
{
    private static EffectOverlay instance;
    private Material material;
    private Camera mainCamera;
    
    private void Awake()
    {  
            mainCamera = Camera.main;

             // Set the GameObject to cover the screen
            transform.position = new Vector3(0, 0, 0);
            GetComponent<SpriteRenderer>().sortingOrder = 1000; // Render on top

            // Create a new material based on the existing one
            material = new Material(GetComponent<SpriteRenderer>().material);
            GetComponent<SpriteRenderer>().material = material;
    AdjustOverlaySize();

    }

    public Material GetMaterial()
    {
        return material;
    }
private void OnEnable()
{
    if (mainCamera == null)
    {
        mainCamera = Camera.main;
    }

    AdjustOverlaySize();
}
private void Update()
{
    AdjustOverlaySize();
}
private void AdjustOverlaySize()
{
    if (mainCamera == null)
    {
        mainCamera = Camera.main;
    }

    if (mainCamera != null)
    {
        // Position the overlay at the camera's position
        transform.position = new Vector3(mainCamera.transform.position.x, mainCamera.transform.position.y, 0);

        // Adjust the scale to cover the entire viewport
        float cameraHeight = 2f * mainCamera.orthographicSize;
        float cameraWidth = cameraHeight * mainCamera.aspect;
        
        // Adjust the overlay size to cover the entire camera view
        transform.localScale = new Vector3(cameraWidth, cameraHeight, 1);
    }
    else
    {
        Debug.LogError("Main Camera is missing or not assigned.");
    }
}


}
  

