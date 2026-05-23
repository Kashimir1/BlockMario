using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerToCore : MonoBehaviour
{
    private Core core;

    private void Awake()
    {
        core = GetComponent<Core>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
    }
}
