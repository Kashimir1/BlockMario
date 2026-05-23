using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : Singleton<PlayerManager>
{

    public GameObject PlayerInstance { get; private set; }
    public GameObject playerPrefab;


    public void InitializePlayerInstance()
    {
        if (PlayerInstance == null)
        {
            PlayerInstance = GameObject.FindWithTag("Player");
            if (PlayerInstance == null)
            {
                PlayerInstance = Instantiate(playerPrefab);
            }
            else
            {
            }

            DontDestroyOnLoad(PlayerInstance);
        }
    }

    public void MovePlayerToSpawnPoint()
    {
        InitializePlayerInstance();

        GameObject respawn = GameObject.Find("RespawnPoint");
        if (respawn == null)
        {
            Debug.LogError("RespawnPoint not found in scene!");
            return;
        }

        PlayerInstance.transform.position = respawn.transform.position;

        Player player = PlayerInstance.GetComponent<Player>();
        if (player != null)
        {
            player.SetTemporaryInvulnerability(0.5f);
        }
    }



    public GameObject GetPlayerInstance()
    {
        return PlayerInstance;
    }

    public void HandleExistingPlayers()
    {
        GameObject[] existingPlayers = GameObject.FindGameObjectsWithTag("Player");
        foreach (GameObject player in existingPlayers)
        {
            if (player != PlayerInstance)
            {
                if (PlayerInstance == null)
                {
                    PlayerInstance = player;
                    DontDestroyOnLoad(PlayerInstance);
                }
                else
                {
                    Destroy(player);
                }
            }
        }
    }
    public void RespawnPlayer()
    {
        InitializePlayerInstance();

        var player = PlayerInstance.GetComponent<Player>();
        if (player != null)
        {
            player.ResetForRespawn();
        }

        MovePlayerToSpawnPoint();
    }
}
