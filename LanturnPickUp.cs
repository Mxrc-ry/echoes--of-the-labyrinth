using System.Collections;
using UnityEngine;

public class LanturnPickUp : MonoBehaviour
{
    private GameObject OB;

    public GameObject handUI;
    public GameObject lanturn;

    private bool inReach;
    private bool pickedUp = false;

    void Start()
    {
        OB = this.gameObject;

        if (handUI != null)
        {
            handUI.SetActive(false);
        }

        if (lanturn != null)
        {
            lanturn.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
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
        }
    }

    void Update()
    {
        if (pickedUp)
            return;

        if (inReach && Input.GetButtonDown("Interact"))
        {
            pickedUp = true;

            if (handUI != null)
            {
                handUI.SetActive(false);
            }

            InteractionPrompt prompt = GetComponent<InteractionPrompt>();

            if (prompt != null)
            {
                prompt.HidePrompt();
            }

            if (lanturn != null)
            {
                lanturn.SetActive(true);
            }

            if (ObjectiveManager.Instance != null)
            {
                ObjectiveManager.Instance.LanternFound();
            }

            StartCoroutine(end());
        }
    }

    IEnumerator end()
    {
        yield return new WaitForSeconds(0.01f);
        Destroy(OB);
    }
}