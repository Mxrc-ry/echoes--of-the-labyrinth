using UnityEngine;
using TMPro;

public class GameHUD : MonoBehaviour
{
    [Header("References")]
    public Pistol pistol;
    public GameObject invKey;

    [Header("UI Text")]
    public TextMeshProUGUI ammoText;
    public TextMeshProUGUI reloadText;
    public TextMeshProUGUI controlsText;
    public TextMeshProUGUI keyText;
    public TextMeshProUGUI promptText;

    [Header("Controls Panel")]
    public GameObject controlsPanel;
    public bool controlsStartHidden = true;

    [Header("Settings")]
    public bool hideAmmoUntilGunPickedUp = true;

    [Header("Reload Fade")]
    public float reloadFadeSpeed = 1.2f;
    public float reloadMinAlpha = 0.15f;
    public float reloadMaxAlpha = 1f;

    [Header("Controls Text")]
    [TextArea]
    public string controlsMessage =
        "CONTROLS\n\n" +
        "WASD: Move\n" +
        "Mouse: Look\n" +
        "Left Click: Shoot\n" +
        "Right Click: Zoom\n" +
        "R: Reload\n" +
        "E: Interact\n" +
        "Left Shift: Run\n" +
        "TAB: Show / Hide Controls";

    private void Start()
    {
        if (controlsText != null)
        {
            controlsText.text = controlsMessage;
        }

        if (promptText != null)
        {
            promptText.gameObject.SetActive(false);
        }

        if (ammoText != null && hideAmmoUntilGunPickedUp)
        {
            ammoText.gameObject.SetActive(false);
        }

        if (reloadText != null)
        {
            reloadText.text = "Press R to Reload";
            SetReloadTextAlpha(0f);
            reloadText.gameObject.SetActive(false);
        }

        if (controlsPanel != null)
        {
            controlsPanel.SetActive(!controlsStartHidden);
        }
        else if (controlsText != null)
        {
            controlsText.gameObject.SetActive(!controlsStartHidden);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleControls();
        }

        UpdateAmmoUI();
        UpdateReloadUI();
        UpdateKeyUI();
    }

    private void UpdateAmmoUI()
    {
        if (ammoText == null)
            return;

        if (pistol == null)
        {
            ammoText.gameObject.SetActive(false);
            return;
        }

        if (hideAmmoUntilGunPickedUp && !pistol.gameObject.activeInHierarchy)
        {
            ammoText.gameObject.SetActive(false);
            return;
        }

        ammoText.gameObject.SetActive(true);
        ammoText.text = pistol.currentAmmoInMag + " / " + pistol.currentAmmoInStorage;
    }

    private void UpdateReloadUI()
    {
        if (reloadText == null)
            return;

        if (pistol == null)
        {
            reloadText.gameObject.SetActive(false);
            return;
        }

        if (hideAmmoUntilGunPickedUp && !pistol.gameObject.activeInHierarchy)
        {
            reloadText.gameObject.SetActive(false);
            return;
        }

        bool needsReload =
            pistol.currentAmmoInMag <= 0 &&
            pistol.currentAmmoInStorage > 0;

        if (!needsReload)
        {
            SetReloadTextAlpha(0f);
            reloadText.gameObject.SetActive(false);
            return;
        }

        reloadText.gameObject.SetActive(true);
        reloadText.text = "Press R to Reload";

        float fadeAmount = Mathf.PingPong(Time.time * reloadFadeSpeed, 1f);
        float alpha = Mathf.Lerp(reloadMinAlpha, reloadMaxAlpha, fadeAmount);

        SetReloadTextAlpha(alpha);
    }

    private void SetReloadTextAlpha(float alpha)
    {
        if (reloadText == null)
            return;

        Color textColor = reloadText.color;
        textColor.a = alpha;
        reloadText.color = textColor;
    }

    private void UpdateKeyUI()
    {
        if (keyText == null)
            return;

        if (invKey != null && invKey.activeInHierarchy)
        {
            keyText.text = "Key: Collected";
        }
        else
        {
            keyText.text = "Key: Not found";
        }
    }

    private void ToggleControls()
    {
        if (controlsPanel != null)
        {
            controlsPanel.SetActive(!controlsPanel.activeSelf);
        }
        else if (controlsText != null)
        {
            controlsText.gameObject.SetActive(!controlsText.gameObject.activeSelf);
        }
    }

    public void ShowPrompt(string message)
    {
        if (promptText == null)
            return;

        promptText.text = message;
        promptText.gameObject.SetActive(true);
    }

    public void HidePrompt()
    {
        if (promptText == null)
            return;

        promptText.gameObject.SetActive(false);
    }
}