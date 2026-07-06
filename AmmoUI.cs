using UnityEngine;
using TMPro;

public class AmmoUI : MonoBehaviour
{
    public Pistol pistol;
    public TextMeshProUGUI ammoText;

    private void Start()
    {
        if (ammoText != null)
        {
            ammoText.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (pistol == null || ammoText == null)
            return;

        // Hide ammo if the gun is not active yet
        if (!pistol.gameObject.activeInHierarchy)
        {
            ammoText.gameObject.SetActive(false);
            return;
        }

        // Show ammo after gun is picked up / active
        ammoText.gameObject.SetActive(true);

        ammoText.text = pistol.currentAmmoInMag + " / " + pistol.currentAmmoInStorage;
    }
}