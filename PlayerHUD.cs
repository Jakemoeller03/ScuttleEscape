using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class PlayerHUD : MonoBehaviour
{
    public TextMeshProUGUI keyText;
    public TextMeshProUGUI checkpointMessage;
    public TextMeshProUGUI deathMessage;

    private int keysCollected = 0;
    private int totalKeys = 3;

    void Start()
    {
        UpdateHUD();

        if (checkpointMessage != null)
            checkpointMessage.gameObject.SetActive(false);

        if (deathMessage != null)
            deathMessage.gameObject.SetActive(false);
    }

    public void CollectKey()
{
    if (keysCollected < totalKeys)
    {
        keysCollected++;
        UpdateHUD();
        if (keysCollected >= totalKeys)
        {
            Debug.Log("All keys collected! Loading Win scene...");
            SceneManager.LoadScene("Win");
        }
    }
}

    public void ShowCheckpointMessage()
    {
        StartCoroutine(ShowMessage(checkpointMessage, "Checkpoint Found!", 2f));
    }

    public void ShowDeathMessage()
    {
        StartCoroutine(ShowMessage(deathMessage, "You Died...", 3f));
    }

    private IEnumerator ShowMessage(TextMeshProUGUI messageText, string message, float duration)
    {
        messageText.text = message;
        messageText.gameObject.SetActive(true);
        yield return new WaitForSecondsRealtime(duration);
        messageText.gameObject.SetActive(false);
    }

    void UpdateHUD()
    {
        keyText.text = "Keys: " + keysCollected + " / " + totalKeys;
    }
}
