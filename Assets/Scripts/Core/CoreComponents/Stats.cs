using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stats : CoreComponent
{
    [SerializeField] public float maxHealth;
    public float currentHealth { get; set; }

protected  void Awake()
    {
        currentHealth = maxHealth;
    }
    public void DecreaseHealth(float amount) 
    {
        currentHealth -= amount;

        if(currentHealth <= 0)
        {
            currentHealth = 0;
        }
    }
    public void IncreaseHealth(float amount) 
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
    }
}
