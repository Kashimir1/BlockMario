using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlobalStateManager : Singleton<GlobalStateManager>
{
    private Dictionary<string, bool> stateFlags = new Dictionary<string, bool>();

    public void SetState(string key, bool value)
    {
        if (stateFlags.ContainsKey(key))
        {
            stateFlags[key] = value;
        }
        else
        {
            stateFlags.Add(key, value);
        }
    }

    public bool GetState(string key)
    {
        return stateFlags.ContainsKey(key) ? stateFlags[key] : false;
    }
}
