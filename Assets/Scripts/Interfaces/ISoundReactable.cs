using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ISoundReactable
{
    void ReactToSound(Vector3 soundPosition, float intensity);
}
