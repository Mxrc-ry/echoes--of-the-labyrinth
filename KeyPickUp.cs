using UnityEngine;

public class KeyPickUp : MonoBehaviour
{
    [Header("Key")]
    public string keyName = "WardenKey";

    [Header("Interaction")]
    public KeyCode interactKey = KeyCode.E;
    public string interactButtonName = "Interact";

    [Header("Prompt")]
    public GameHUD hud;
    public string promptMessage = "Press E to pick up key";

    private bool inReach = false;
    private bool pickedUp = false;
    private PlayerKeyInventory playerInventory;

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
            inReach = true;

            FindPlayerInventory(other);

            if (hud != null)
            {
                hud.ShowPrompt(promptMessage);
            }

            Debug.Log("Key in reach. Press E to pick up.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Reach") || other.CompareTag("Player"))
        {
            inReach = false;

            if (hud != null)
            {
                hud.HidePrompt();
            }

            playerInventory = null;
        }
    }

    private void Update()
    {
        if (pickedUp)
            return;

        if (inReach && PressedInteract())
        {
            PickUpKey();
        }
    }

    private bool PressedInteract()
    {
        if (Input.GetKeyDown(interactKey))
            return true;

        try
        {
            if (Input.GetButtonDown(interactButtonName))
                return true;
        }
        catch
        {
            // Stops errors if "Interact" is not set up in Input Manager.
        }

        return false;
    }

    private void PickUpKey()
    {
        pickedUp = true;

        if (hud != null)
        {
            hud.HidePrompt();
        }

        if (playerInventory == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player != null)
            {
                playerInventory = player.GetComponent<PlayerKeyInventory>();
            }
        }

        if (playerInventory != null)
        {
            playerInventory.AddKey(keyName);
            Debug.Log("Picked up key: " + keyName);
        }
        else
        {
            Debug.LogWarning("Key picked up but PlayerKeyInventory was not found on the Player.");
        }

        Destroy(gameObject);
    }

    private void FindPlayerInventory(Collider other)
    {
        playerInventory = other.GetComponentInParent<PlayerKeyInventory>();

        if (playerInventory == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player != null)
            {
                playerInventory = player.GetComponent<PlayerKeyInventory>();
            }
        }
    }

    private void OnDisable()
    {
        if (hud != null)
        {
            hud.HidePrompt();
        }
    }

    private void OnDestroy()
    {
        if (hud != null)
        {
            hud.HidePrompt();
        }
    }
}