using UnityEngine;

public class LockedDoor : MonoBehaviour
{
    [Header("Door")]
    public Transform doorToOpen;
    public float openAngle = 90f;
    public float openSpeed = 3f;

    [Header("Key")]
    public string requiredKeyName = "WardenKey";

    [Header("UI")]
    public GameObject handUI;

    [Header("Interaction")]
    public KeyCode interactKey = KeyCode.E;
    public string interactButtonName = "Interact";

    private bool inReach;
    private bool isOpen;
    private PlayerKeyInventory playerInventory;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    void Start()
    {
        if (handUI != null)
            handUI.SetActive(false);

        if (doorToOpen == null)
            doorToOpen = transform;

        closedRotation = doorToOpen.rotation;
        openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
    }

    void Update()
    {
        if (inReach && !isOpen && PressedInteract())
        {
            TryOpenDoor();
        }

        if (isOpen)
        {
            doorToOpen.rotation = Quaternion.Lerp(
                doorToOpen.rotation,
                openRotation,
                Time.deltaTime * openSpeed
            );
        }
    }

    bool PressedInteract()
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
            // This prevents errors if "Interact" is not set up in Input Manager.
        }

        return false;
    }

    void TryOpenDoor()
    {
        if (playerInventory == null)
        {
            FindPlayerInventory();
        }

        if (playerInventory == null)
        {
            Debug.LogWarning("No PlayerKeyInventory found on Player.");
            return;
        }

        if (playerInventory.HasKey(requiredKeyName))
        {
            Debug.Log("Door opened with key: " + requiredKeyName);
            isOpen = true;

            if (handUI != null)
                handUI.SetActive(false);
        }
        else
        {
            Debug.Log("Door is locked. You need: " + requiredKeyName);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Reach") || other.CompareTag("Player"))
        {
            inReach = true;

            if (handUI != null)
                handUI.SetActive(true);

            playerInventory = other.GetComponentInParent<PlayerKeyInventory>();

            if (playerInventory == null)
            {
                FindPlayerInventory();
            }

            Debug.Log("Door in reach. Press E to interact.");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Reach") || other.CompareTag("Player"))
        {
            inReach = false;

            if (handUI != null)
                handUI.SetActive(false);

            playerInventory = null;
        }
    }

    void FindPlayerInventory()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            playerInventory = player.GetComponent<PlayerKeyInventory>();
        }
    }
}