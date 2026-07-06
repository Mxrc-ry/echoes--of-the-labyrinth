using System.Collections;
using UnityEngine;
using TMPro;

public class ObjectiveManager : MonoBehaviour
{
    public static ObjectiveManager Instance;

    [Header("UI")]
    public TextMeshProUGUI objectiveText;

    [Header("Objectives")]
    public string findLanternObjective = "Objective: Find a lantern";
    public string findWeaponObjective = "Objective: Find a weapon";
    public string findWardenObjective = "Objective: Find the warden";
    public string eliminateWardenObjective = "Objective: Eliminate the warden";
    public string getOutObjective = "Objective: Get out";
    public string escapedObjective = "Objective Complete: You escaped";

    [Header("Display")]
    public KeyCode reminderKey = KeyCode.O;
    public float showTime = 10f;

    [Header("Effect")]
    public float popScale = 1.15f;
    public float popTime = 0.15f;

    private Vector3 originalScale;
    private string currentObjective;

    private CanvasGroup objectiveCanvasGroup;
    private Coroutine hideCoroutine;
    private Coroutine popCoroutine;

    private bool canFindWarden = false;
    private bool wardenFound = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (objectiveText == null)
        {
            Debug.LogWarning("Objective Text is not assigned in ObjectiveManager.");
            return;
        }

        originalScale = objectiveText.transform.localScale;

        objectiveCanvasGroup = objectiveText.GetComponent<CanvasGroup>();

        if (objectiveCanvasGroup == null)
        {
            objectiveCanvasGroup = objectiveText.gameObject.AddComponent<CanvasGroup>();
        }

        objectiveText.gameObject.SetActive(true);

        SetObjective(findLanternObjective);
    }

    private void Update()
    {
        if (Input.GetKeyDown(reminderKey))
        {
            ShowObjectiveReminder();
        }
    }

    public void SetObjective(string newObjective)
    {
        if (objectiveText == null)
            return;

        currentObjective = newObjective;
        objectiveText.text = currentObjective;

        ShowObjectiveNow();

        if (popCoroutine != null)
        {
            StopCoroutine(popCoroutine);
        }

        popCoroutine = StartCoroutine(ObjectivePopEffect());

        RestartHideTimer();
    }

    private void ShowObjectiveReminder()
    {
        if (objectiveText == null)
            return;

        if (string.IsNullOrEmpty(currentObjective))
        {
            currentObjective = findLanternObjective;
        }

        objectiveText.text = currentObjective;

        ShowObjectiveNow();
        RestartHideTimer();
    }

    private void ShowObjectiveNow()
    {
        if (objectiveText == null)
            return;

        objectiveText.gameObject.SetActive(true);

        if (objectiveCanvasGroup == null)
        {
            objectiveCanvasGroup = objectiveText.GetComponent<CanvasGroup>();

            if (objectiveCanvasGroup == null)
            {
                objectiveCanvasGroup = objectiveText.gameObject.AddComponent<CanvasGroup>();
            }
        }

        objectiveCanvasGroup.alpha = 1f;
        objectiveText.transform.SetAsLastSibling();
    }

    private void HideObjectiveNow()
    {
        if (objectiveCanvasGroup != null)
        {
            objectiveCanvasGroup.alpha = 0f;
        }
    }

    private void RestartHideTimer()
    {
        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
        }

        hideCoroutine = StartCoroutine(HideObjectiveAfterTime());
    }

    private IEnumerator HideObjectiveAfterTime()
    {
        yield return new WaitForSeconds(showTime);

        HideObjectiveNow();
    }

    private IEnumerator ObjectivePopEffect()
    {
        objectiveText.transform.localScale = originalScale * popScale;

        yield return new WaitForSeconds(popTime);

        objectiveText.transform.localScale = originalScale;
    }

    public void LanternFound()
    {
        SetObjective(findWeaponObjective);
    }

    public void WeaponFound()
    {
        canFindWarden = true;
        SetObjective(findWardenObjective);
    }

    public void WardenFound()
    {
        if (!canFindWarden)
            return;

        if (wardenFound)
            return;

        wardenFound = true;
        SetObjective(eliminateWardenObjective);
    }

    public void WardenEliminated()
    {
        SetObjective(getOutObjective);
    }

    public void Escaped()
    {
        SetObjective(escapedObjective);
    }
}