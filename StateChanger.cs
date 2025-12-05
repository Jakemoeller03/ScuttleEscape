using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using Unity.VisualScripting;

public class StateChanger : MonoBehaviour
{
    public static int objectiveCount = 0;
    public PlayerHUD playerHUD;
    private Vector3 respawnPoint;
    private Rigidbody rb;
    public AudioSource ObjectiveSound;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        respawnPoint = transform.position;
    }

    void Update()
    {
        if (transform.position.y < 7f)
        {
            StartCoroutine(HandleDeath());
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Death"))
        {
            Debug.Log("You died! Respawning...");
            StartCoroutine(HandleDeath());
        }
        
        if (other.CompareTag("Objective"))
        {
            objectiveCount++;
            Debug.Log("Objective reached! Count: " + objectiveCount);
            Destroy(other.gameObject);
            playerHUD.CollectKey();
            ObjectiveSound.Play();
        }
        
        if (other.CompareTag("Checkpoint"))
        {
            respawnPoint = other.transform.position;
            Debug.Log("Checkpoint reached! New respawn point: " + respawnPoint);
            Destroy(other);
            playerHUD.ShowCheckpointMessage();
        }
    }

private IEnumerator HandleDeath()
{
    Time.timeScale = 0f;
    playerHUD.ShowDeathMessage();
    yield return new WaitForSecondsRealtime(3f);
    Time.timeScale = 1f;
    Respawn();
}

    private void Respawn()
    {   
        Collider playerCollider = GetComponent<Collider>();
        playerCollider.enabled = false;
        transform.position = respawnPoint;
        StartCoroutine(ReEnableCollider(playerCollider));
    }

    private IEnumerator ReEnableCollider(Collider col)
    {
        yield return null;
        col.enabled = true;
    }

}
