using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : Singleton<EnemyManager>
{
    private Dictionary<string, List<EnemyData>> enemiesData = new Dictionary<string, List<EnemyData>>();
    private List<string> slimesToCombine = new List<string>();

    private void SaveGameObjectState(Transform parentTransform, EnemyData data)
    {
        foreach (Transform child in parentTransform)
        {
            data.activeStates[child.name] = child.gameObject.activeSelf;
            data.positions[child.name] = child.localPosition; // Use localPosition instead of position
            SaveGameObjectState(child, data); // Recursive call for nested children
        }
    }

    public void SaveRoomEnemyState(string roomName)
    {
        if (!enemiesData.ContainsKey(roomName))
        {
            enemiesData[roomName] = new List<EnemyData>();
        }

        enemiesData[roomName].Clear();
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            Entity entity = enemy.GetComponent<Entity>();
            if (entity != null && entity.IsAlive())
            {
                Transform aliveTransform = enemy.transform.Find("Alive");
                EnemyData data = new EnemyData
                {
                    prefabName = entity.prefabName,
                    position = new Vector2(enemy.transform.position.x, enemy.transform.position.y), // Save only x and y components
                    alivePosition = new Vector2(aliveTransform.position.x, aliveTransform.position.y), // Save position of Alive
                    health = entity.Core.Stats.currentHealth
                };

                // Save the state and position of all relevant GameObjects
                SaveGameObjectState(enemy.transform, data);

                enemiesData[roomName].Add(data);
            }
        }
    }

    private void LoadGameObjectState(Transform parentTransform, EnemyData data)
    {
        foreach (Transform child in parentTransform)
        {
            if (data.activeStates.ContainsKey(child.name))
            {
                child.gameObject.SetActive(data.activeStates[child.name]);
            }

            if (data.positions.ContainsKey(child.name))
            {
                child.localPosition = data.positions[child.name]; // Use localPosition instead of position
            }

            LoadGameObjectState(child, data); // Recursive call for nested children
        }
    }

public void LoadRoomEnemyState(string roomName)
{
    if (enemiesData.ContainsKey(roomName))
    {
        ClearExistingEnemies();  // Ensure existing enemies are cleared

        foreach (EnemyData enemyData in enemiesData[roomName])
        {
            GameObject enemyPrefab = Resources.Load<GameObject>(enemyData.prefabName);
            if (enemyPrefab != null)
            {
                GameObject enemy = Instantiate(enemyPrefab, new Vector3(enemyData.position.x, enemyData.position.y, 0), Quaternion.identity);
                Entity entity = enemy.GetComponent<Entity>();
                if (entity != null)
                {
                    Rigidbody2D rb2d = enemy.GetComponent<Rigidbody2D>();
                    if (rb2d != null)
                    {
                        rb2d.isKinematic = true; // Temporarily disable physics
                        rb2d.velocity = Vector2.zero; // Ensure no velocity is carried over
                        rb2d.angularVelocity = 0f; // Reset any angular velocity
                    }

                    // Ensure that we activate the main enemy GameObject first
                    enemy.SetActive(true);

                    // Restore the state and position of all relevant GameObjects
                    LoadGameObjectState(enemy.transform, enemyData);

                    // Ensure the correct activation states after loading
                    ActivateCoreComponents(enemy.transform);

                    entity.Core.Initialize(entity.Core); // Ensure Core initialization
                    entity.Core.Stats.currentHealth = enemyData.health;

                    if (rb2d != null)
                    {
                        rb2d.isKinematic = false; // Re-enable physics
                    }
                }
            }
        }
    }
}


    private void ActivateCoreComponents(Transform parentTransform)
    {
        foreach (Transform child in parentTransform)
        {
            // Only activate Core components if their parent is active
            if (child.gameObject.activeSelf)
            {
                Core coreComponent = child.GetComponentInChildren<Core>(true);
                if (coreComponent != null)
                {
                    coreComponent.gameObject.SetActive(true);
                }
            }

            // Recursively activate core components in children
            ActivateCoreComponents(child);
        }
    }

    private void ClearExistingEnemies()
    {
        GameObject[] existingEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in existingEnemies)
        {
            Destroy(enemy);
        }
    }

public void CombineSlimes(Enemy1 slime1, Enemy1 slime2)
{
    // Ensure only one combine process happens at a time for the pair
    if (slime1.isCombining || slime2.isCombining) return;

    slime1.isCombining = true;
    slime2.isCombining = true;

    // Determine which slime has higher and lower health
    float higherHealth = Mathf.Max(slime1.Core.Stats.currentHealth, slime2.Core.Stats.currentHealth);
    float lowerHealth = Mathf.Min(slime1.Core.Stats.currentHealth, slime2.Core.Stats.currentHealth);

    // Combine health with the lower one contributing only a quarter
    float combinedHealth = higherHealth + (lowerHealth / 2);

    // Calculate the midpoint for the new slime
    Vector3 newPosition = (slime1.aliveGO.transform.position + slime2.aliveGO.transform.position) / 2;

    // Instantiate a new slime at the calculated position
    GameObject enemyPrefab = Resources.Load<GameObject>(slime1.prefabName);
    if (enemyPrefab != null)
    {
        GameObject newSlimeObject = Instantiate(enemyPrefab, newPosition, Quaternion.identity);
        Enemy1 newSlime = newSlimeObject.GetComponent<Enemy1>();

        if (newSlime != null)
        {
            newSlimeObject.SetActive(true);

            newSlime.Core.Initialize(newSlime.Core);
            newSlime.Core.Stats.currentHealth = combinedHealth;
            newSlime.UpdateSizeBasedOnHealth();
        }
        else
        {
            Debug.LogError("Failed to find the Enemy1 component on the new slime.");
        }
    }
    else
    {
        Debug.LogError($"Failed to load slime prefab: {slime1.prefabName}");
    }

    // Destroy the original slimes
    slime1.Die();
    slime2.Die();
    Destroy(slime1.gameObject, 0.1f);
    Destroy(slime2.gameObject, 0.1f);
    
}
public void CombineSlimes(Enemy2 slime1, Enemy2 slime2)
{
    // Ensure only one combine process happens at a time for the pair
    if (slime1.isCombining || slime2.isCombining) return;

    slime1.isCombining = true;
    slime2.isCombining = true;

    // Determine which slime has higher and lower health
    float higherHealth = Mathf.Max(slime1.Core.Stats.currentHealth, slime2.Core.Stats.currentHealth);
    float lowerHealth = Mathf.Min(slime1.Core.Stats.currentHealth, slime2.Core.Stats.currentHealth);

    // Combine health with the lower one contributing only a quarter
    float combinedHealth = higherHealth + (lowerHealth / 2);

    // Calculate the midpoint for the new slime
    Vector3 newPosition = (slime1.aliveGO.transform.position + slime2.aliveGO.transform.position) / 2;

    // Instantiate a new slime at the calculated position
    if (combinedHealth < 100) 
    {
        GameObject enemyPrefab = Resources.Load<GameObject>(slime1.prefabName);
        if (enemyPrefab != null)
        {
            GameObject newSlimeObject = Instantiate(enemyPrefab, newPosition, Quaternion.identity);
            Enemy2 newSlime = newSlimeObject.GetComponent<Enemy2>();
            if (newSlime != null)
            {
                newSlimeObject.SetActive(true);

                newSlime.Core.Initialize(newSlime.Core);
                newSlime.Core.Stats.currentHealth = combinedHealth;

                newSlime.UpdateSizeBasedOnHealth();

            }   
            else
            {
                Debug.LogError("Failed to find the Enemy2 component on the new slime.");
            }
        } 
    }
    else 
    {
        GameObject enemyPrefab = Resources.Load<GameObject>("slime_2_big");
        if (enemyPrefab != null)
        {
            GameObject newSlimeObject = Instantiate(enemyPrefab, newPosition, Quaternion.identity);

            Enemy8 newSlime = newSlimeObject.GetComponent<Enemy8>();
            if (newSlime != null)
            {
                newSlimeObject.SetActive(true);

                newSlime.Core.Initialize(newSlime.Core);
                newSlime.Core.Stats.currentHealth = combinedHealth;

                newSlime.UpdateSizeBasedOnHealth();

            }   
            else
            {
                Debug.LogError("Failed to find the Enemy2 component on the new slime.");
            }
        }
    }

    // Destroy the original slimes
    slime1.Die();
    slime2.Die();
    Destroy(slime1.gameObject, 0.1f);
    Destroy(slime2.gameObject, 0.1f);
}

public void CombineSlimes(Enemy8 slime1, Enemy2 slime2)
{
    // Ensure only one combine process happens at a time for the pair
    if (slime1.isCombining || slime2.isCombining) return;

    slime1.isCombining = true;
    slime2.isCombining = true;

    // Determine which slime has higher and lower health
    float higherHealth = Mathf.Max(slime1.Core.Stats.currentHealth, slime2.Core.Stats.currentHealth);
    float lowerHealth = Mathf.Min(slime1.Core.Stats.currentHealth, slime2.Core.Stats.currentHealth);

    // Combine health with the lower one contributing only a half
    slime1.Core.Stats.IncreaseHealth(lowerHealth / 2);

    slime2.Die();
    Destroy(slime2.gameObject, 0.1f);
}

}
