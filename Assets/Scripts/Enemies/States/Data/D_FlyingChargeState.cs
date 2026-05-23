using UnityEngine;

[CreateAssetMenu(fileName = "newFlyingChargeStateData", menuName = "Data/State Data/Flying Charge State")]
public class D_FlyingChargeState : ScriptableObject
{
    public float chargeSpeed = 4f;
    public float minChargeTime = 1f;
    public float maxChargeTime = 3f;
}
