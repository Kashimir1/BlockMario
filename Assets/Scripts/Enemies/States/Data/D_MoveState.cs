using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "newMoveStateData", menuName = "Data/State Data/Move State")]
public class D_MoveState : ScriptableObject
{
    public float movementSpeed = 3f;
    public float minMoveTime = 0f;
    public float maxMoveTime = 0f;
}
