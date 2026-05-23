using UnityEngine;
using Cinemachine;

public class CinemachineController : Singleton<CinemachineController>
{
    private CinemachineVirtualCamera CVC;

    protected override void Awake()
    {
        base.Awake();
        InitializeCamera();
    }

    public void InitializeCamera()
    {
        CVC = FindObjectOfType<CinemachineVirtualCamera>();
        if (CVC == null)
        {
            Debug.LogError("CinemachineVirtualCamera not found in the scene. Ensure there is a virtual camera in each scene.");
        }
    }

    public void SetCameraTarget(Transform target)
    {
        if (CVC != null)
        {
            CVC.m_Follow = target;
        }
    }
}
