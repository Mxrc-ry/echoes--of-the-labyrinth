using UnityEngine;

public class UseChest : MonoBehaviour
{
    private GameObject OB;

    public GameObject handUI;
    public GameObject objToActivate;

    private bool inReach;
    private bool isOpen = false;

    void Start()
    {
        OB = this.gameObject;

        if (handUI != null)
        {
            handUI.SetActive(false);
        }

        if (objToActivate != null)
        {
            objToActivate.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (isOpen)
            return;

        if (other.CompareTag("Reach"))
        {
            inReach = true;

            if (handUI != null)
            {
                handUI.SetActive(true);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Reach"))
        {
            inReach = false;

            if (handUI != null)
            {
                handUI.SetActive(false);
            }

            InteractionPrompt prompt = GetComponent<InteractionPrompt>();

            if (prompt != null)
            {
                prompt.HidePrompt();
            }
        }
    }

    void Update()
    {
        if (isOpen)
            return;

        if (inReach && Input.GetButtonDown("Interact"))
        {
            isOpen = true;

            if (handUI != null)
            {
                handUI.SetActive(false);
            }

            InteractionPrompt prompt = GetComponent<InteractionPrompt>();

            if (prompt != null)
            {
                prompt.HidePrompt();
                prompt.enabled = false;
            }

            if (objToActivate != null)
            {
                objToActivate.SetActive(true);
            }

            // Objective changes after getting the weapon
            if (ObjectiveManager.Instance != null)
            {
                ObjectiveManager.Instance.WeaponFound();
            }

            Animator animator = OB.GetComponent<Animator>();

            if (animator != null)
            {
                animator.SetBool("open", true);
            }

            BoxCollider boxCollider = OB.GetComponent<BoxCollider>();

            if (boxCollider != null)
            {
                boxCollider.enabled = false;
            }
        }
    }
}