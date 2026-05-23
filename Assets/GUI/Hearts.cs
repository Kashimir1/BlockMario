using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class Hearts : MonoBehaviour
{


    public float currentHealth;
    public float maxHealth;

    public int numOfHearts;

    public Image[] hearts;
    public Sprite fullHeart;
    public Sprite halfHeart;
    public Sprite emptyHeart;

    private GameObject playerGO;
    private Player player;


    public virtual void Awake()
    {
        playerGO = GameObject.FindWithTag("Player");
        player = playerGO.GetComponent<Player>();
    }

    void Update()
    {
   
        currentHealth = player.Core.Stats.currentHealth;
        maxHealth = player.Core.Stats.maxHealth;

        numOfHearts = Mathf.CeilToInt(maxHealth / 10);

        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < numOfHearts)
            {
                hearts[i].enabled = true;

                if (currentHealth >= (i + 1) * 10)
                {
                    hearts[i].sprite = fullHeart;
                }
                else if (currentHealth >= (i * 10) + 5)
                {
                    hearts[i].sprite = halfHeart;
                }
                else
                {
                    hearts[i].sprite = emptyHeart;
                }
            }
            else
            {
                hearts[i].enabled = false;
            }
        }
    }
}
