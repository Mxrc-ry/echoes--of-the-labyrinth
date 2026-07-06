using UnityEngine;

public class InteractionPrompt : MonoBehaviour
{
    public GameHUD hud;

    [Header("Prompt Message")]
    public string promptMessage = "Press E to interact";

    private bool playerInRange = false;

    private void Start()
    {
        if (hud == null)
        {
            hud = FindObjectOfType<GameHUD>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Reach") || other.CompareTag("Player"))
        {
            playerInRange = true;
            ShowPrompt();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Reach") || other.CompareTag("Player"))
        {
            playerInRange = false;
            HidePrompt();
        }
    }

    public void ShowPrompt()
    {
        if (hud != null)
        {
            hud.ShowPrompt(promptMessage);
        }
    }

    public void HidePrompt()
    {
        if (hud != null)
        {
            hud.HidePrompt();
        }
    }

    private void OnDisable()
    {
        if (playerInRange)
        {
            HidePrompt();
        }
    }

    private void OnDestroy()
    {
        if (playerInRange)
        {
            HidePrompt();
        }
    }
}