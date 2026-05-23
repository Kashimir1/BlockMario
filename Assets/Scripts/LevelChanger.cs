using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelChanger : MonoBehaviour
{
    [SerializeField]
    public LevelConnection connection;
    [SerializeField]
    private string targetSceneName;

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
        {
            StartCoroutine(Transition());
        }
    }

    private IEnumerator Transition()
    {
        yield return new WaitForSeconds(0.1f);

        string currentSceneName = SceneManager.GetActiveScene().name;

        // Save the current state before transitioning
        EnemyManager.Instance.SaveRoomEnemyState(currentSceneName);
        ObjectManager.Instance.SaveRoomObjectState(currentSceneName);
        NPCManager.Instance?.SaveRoomNPCState(currentSceneName);  // Save NPCs

        // Initiate scene loading
        LevelConnection.ActiveConnection = connection;
        SceneController.Instance.LoadScene(targetSceneName);
    }


    private void Start()
    {
        if (LevelConnection.ActiveConnection == connection)
        {
            PlayerManager.Instance.MovePlayerToSpawnPoint();
        }
    }
}
