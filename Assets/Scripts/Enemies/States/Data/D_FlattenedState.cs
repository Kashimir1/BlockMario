using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "newFlattenedStateData", menuName = "Data/State Data/Flattened State")]
public class D_FlattenedState : ScriptableObject
{
    [Header("Flattened Behavior")]
    public float flattenedDuration = 0.5f;
    public Vector3 flattenedScale = new Vector3(1.2f, 0.4f, 1f);
    public bool destroyOnFlatten = true;
    public bool disableColliderOnFlatten = true;
}
