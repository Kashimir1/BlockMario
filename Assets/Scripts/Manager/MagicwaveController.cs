using System.Collections;
using UnityEngine;

public class MagicwaveController : MonoBehaviour
{
    [SerializeField]
    private float shockwaveSpeed = 3f;

    private Material material;
    private static int waveDistanceFromCenter = Shader.PropertyToID("_mWaveDistanceFromCenter");
    private static int ringSpawnPosition = Shader.PropertyToID("_mRingSpawnPosition");

    private void Awake() 
    {
        material = GameObject.FindObjectOfType<EffectOverlay>().GetMaterial();
    }

    public void SetRingSpawnPosition(Vector3 viewportPosition)
    {
        material.SetVector(ringSpawnPosition, new Vector2(viewportPosition.x, viewportPosition.y));
    }

    public void CallShockwave(float endPos)
    {
        StartCoroutine(ShockwaveAction(-0.1f, endPos));
    }

    private IEnumerator ShockwaveAction(float startPos, float endPos)
    {
        material.SetFloat(waveDistanceFromCenter, startPos);

        float currentPos = startPos;
        while (currentPos < endPos)
        {
            currentPos += shockwaveSpeed * Time.deltaTime;
            material.SetFloat(waveDistanceFromCenter, currentPos);
            yield return null;
        }
        material.SetFloat(waveDistanceFromCenter, -0.1f);
    }
}
