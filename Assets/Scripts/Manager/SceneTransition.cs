using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{

    [SerializeField]
    private string transitionTo;
    [SerializeField]
    private Transform startPoint;
    [SerializeField]
    private Vector2 exitDirection;
    [SerializeField]
    private float exitTime;
    [SerializeField]
    private LayerMask whatIsPlayer;
    
    private void OnTriggerEnter2D(Collider2D collider) 
    {
         if (collider.tag == "Player")
        {
           StartCoroutine(Transition());
        }
    }
    private IEnumerator Transition()
    {
        // Optionally, you can add some delay or animation before transitioning
        yield return new WaitForSeconds(exitTime);

        // Load the new scene
        SceneManager.LoadScene(transitionTo,LoadSceneMode.Single);

        // Optionally, set the player's position in the new scene
        // This might require some logic in the new scene to set the player's position
    }
    private void Start() 
    {

    }
}
