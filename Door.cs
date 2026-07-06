using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    [Header("UI")]
    public GameObject handUI;
    public GameObject UIText;

    [Header("Fade")]
    public GameObject fadeFX;

    [Header("Scene")]
    public string nextSceneName = "DeathScene";

    [Header("Interaction")]
    public KeyCode interactKey = KeyCode.E;

    private bool inReach = false;
    private bool isLoading = false;

    private void Start()
    {
        if (handUI != null)
            handUI.SetActive(false);

        if (UIText != null)
            UIText.SetActive(false);

        if (fadeFX != null)
            fadeFX.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Reach") || other.CompareTag("Player"))
        {
            inReach = true;

            if (handUI != null)
                handUI.SetActive(true);

            if (UIText != null)
                UIText.SetActive(true);

            Debug.Log("Player is near door. Press E.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Reach") || other.CompareTag("Player"))
        {
            inReach = false;

            if (handUI != null)
                handUI.SetActive(false);

            if (UIText != null)
                UIText.SetActive(false);
        }
    }

    private void Update()
    {
        if (inReach && Input.GetKeyDown(interactKey) && !isLoading)
        {
            isLoading = true;

            if (handUI != null)
                handUI.SetActive(false);

            if (UIText != null)
                UIText.SetActive(false);

            if (fadeFX != null)
                fadeFX.SetActive(true);

            Debug.Log("Loading scene: " + nextSceneName);

            StartCoroutine(LoadSceneAfterDelay());
        }
    }

    private IEnumerator LoadSceneAfterDelay()
    {
        yield return new WaitForSeconds(0.6f);
        SceneManager.LoadScene(nextSceneName);
    }
}