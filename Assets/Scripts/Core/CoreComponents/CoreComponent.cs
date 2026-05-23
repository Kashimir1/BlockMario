using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoreComponent : MonoBehaviour
{
    protected Core core;

    public virtual void Initialize(Core core)
    {
        this.core = core;
        if (core == null)
        {
            Debug.LogError("Core not found on: " + transform.parent.name);
        }
        else
        {
        }
    }
}
