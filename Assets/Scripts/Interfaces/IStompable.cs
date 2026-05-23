using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IStompable
{
    /// <summary>
    /// Called when the player stomps on this entity.
    /// Should trigger a state change or response defined in the implementing class.
    /// </summary>
    void OnStomped();
}
