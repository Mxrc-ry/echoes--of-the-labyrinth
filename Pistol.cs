using System.Collections;
using UnityEngine;

public class Pistol : MonoBehaviour
{
    [Header("Ammo")]
    public int maxAmmoInMag = 10;
    public int maxAmmoInStorage = 30;
    public int currentAmmoInMag;
    public int currentAmmoInStorage;

    [Header("Shooting")]
    public int damage = 10;
    public float shootCooldown = 0.5f;
    public float reloadCooldown = 1.2f;
    public float shootRange = 100f;
    public Camera shootCamera;
    public LayerMask hitLayers = ~0;

    [Header("Pickup Fix")]
    public float pickupShootDelay = 0.2f;

    [Header("Gunshot Noise")]
    public bool gunshotAttractsEnemies = true;
    public float gunshotNoiseRadius = 20f;

    [Header("Debug")]
    public bool showDebugRay = true;
    public bool spawnDebugHitSphere = true;
    public float debugHitSphereSize = 0.1f;

    [Header("Effects")]
    public ParticleSystem impactEffect;
    public ParticleSystem muzzleFlash;
    public GameObject muzzleFlashLight;

    [Header("Audio")]
    public AudioSource shootSound;
    public AudioClip shootAudioClip;

    [Header("Cartridge")]
    public Transform cartridgeEjectionPoint;
    public GameObject cartridgePrefab;
    public float cartridgeEjectionForce = 5f;

    [Header("Animation")]
    public Animator gun;

    [Header("State")]
    public bool canShoot = true;
    public bool canSwitch = true;

    private bool isReloading = false;
    private bool canShootAfterPickup = false;
    private float nextShootTime = 0f;
    private Coroutine pickupDelayRoutine;

    void OnEnable()
    {
        StartPickupShootDelay();
    }

    void Start()
    {
        currentAmmoInMag = maxAmmoInMag;
        currentAmmoInStorage = maxAmmoInStorage;

        canShoot = true;
        canSwitch = true;

        if (shootCamera == null)
        {
            shootCamera = Camera.main;
        }

        StartPickupShootDelay();
    }

    void Update()
    {
        currentAmmoInMag = Mathf.Clamp(currentAmmoInMag, 0, maxAmmoInMag);
        currentAmmoInStorage = Mathf.Clamp(currentAmmoInStorage, 0, maxAmmoInStorage);

        if (Input.GetButtonDown("Fire1"))
        {
            if (!canShootAfterPickup)
            {
                Debug.Log("Ignored pickup click");
                return;
            }

            Shoot();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            Reload();
        }
    }

    public void OnPickedUp()
    {
        StartPickupShootDelay();
    }

    void StartPickupShootDelay()
    {
        canShootAfterPickup = false;

        canShoot = true;
        canSwitch = true;
        isReloading = false;

        ClearMuzzleFlash();

        if (gun != null)
        {
            gun.SetBool("shoot", false);
            gun.SetBool("reload", false);
            gun.Play("Glock_Idle", 0, 0f);
        }

        if (pickupDelayRoutine != null)
        {
            StopCoroutine(pickupDelayRoutine);
        }

        pickupDelayRoutine = StartCoroutine(EnableShootingAfterPickup());
    }

    IEnumerator EnableShootingAfterPickup()
    {
        yield return new WaitForSeconds(pickupShootDelay);
        canShootAfterPickup = true;
    }

    void ClearMuzzleFlash()
    {
        if (muzzleFlash != null)
        {
            muzzleFlash.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            muzzleFlash.Clear(true);

            ParticleSystem[] particles = muzzleFlash.GetComponentsInChildren<ParticleSystem>();

            foreach (ParticleSystem particle in particles)
            {
                if (particle != null)
                {
                    particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    particle.Clear(true);
                }
            }
        }

        if (muzzleFlashLight != null)
        {
            muzzleFlashLight.SetActive(false);
        }
    }

    void PlayShootAudio()
    {
        if (shootSound == null)
        {
            Debug.LogWarning("Shoot Sound AudioSource is not assigned on the pistol.");
            return;
        }

        if (shootAudioClip != null)
        {
            shootSound.PlayOneShot(shootAudioClip);
        }
        else if (shootSound.clip != null)
        {
            shootSound.PlayOneShot(shootSound.clip);
        }
        else
        {
            Debug.LogWarning("No gunshot AudioClip assigned. Add a clip to Shoot Audio Clip or to the AudioSource.");
        }
    }

    void Shoot()
    {
        if (!canShootAfterPickup)
        {
            Debug.Log("Cannot shoot: pickup delay");
            return;
        }

        if (!canShoot || isReloading)
        {
            Debug.Log("Cannot shoot: reloading or shooting disabled");
            return;
        }

        if (Time.time < nextShootTime)
        {
            Debug.Log("Cannot shoot: cooldown");
            return;
        }

        if (currentAmmoInMag <= 0)
        {
            Debug.Log("Cannot shoot: no ammo");
            return;
        }

        if (shootCamera == null)
        {
            Debug.LogError("No shoot camera assigned. Drag your Main Camera into the Shoot Camera slot.");
            return;
        }

        currentAmmoInMag--;
        nextShootTime = Time.time + shootCooldown;
        canSwitch = false;

        PlayShootAudio();

        if (muzzleFlash != null)
        {
            muzzleFlash.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            muzzleFlash.Clear(true);
            muzzleFlash.Play(true);
        }

        MakeGunshotNoise();

        if (muzzleFlashLight != null)
        {
            muzzleFlashLight.SetActive(true);
            StartCoroutine(TurnOffMuzzleLight());
        }

        if (gun != null)
        {
            gun.SetBool("shoot", true);
            StartCoroutine(ResetShootAnimation());
        }

        Vector3 origin = shootCamera.transform.position;
        Vector3 direction = shootCamera.transform.forward;

        if (showDebugRay)
        {
            Debug.DrawRay(origin, direction * shootRange, Color.red, 2f);
        }

        RaycastHit hit;

        if (Physics.Raycast(origin, direction, out hit, shootRange, hitLayers, QueryTriggerInteraction.Collide))
        {
            Debug.Log("Gun hit: " + hit.collider.name +
                      " | Tag: " + hit.collider.tag +
                      " | Layer: " + LayerMask.LayerToName(hit.collider.gameObject.layer));

            SpawnImpact(hit);
            DamageEnemy(hit);
        }
        else
        {
            Debug.Log("Gun missed");
        }

        EjectCartridge();

        StartCoroutine(AllowSwitchAfterShoot());
    }

    void MakeGunshotNoise()
    {
        if (!gunshotAttractsEnemies)
            return;

        Vector3 noisePosition = transform.position;

        if (shootCamera != null)
        {
            noisePosition = shootCamera.transform.position;
        }

        EnemyController[] enemies = FindObjectsOfType<EnemyController>();

        foreach (EnemyController enemy in enemies)
        {
            if (enemy == null)
                continue;

            float distance = Vector3.Distance(noisePosition, enemy.transform.position);

            if (distance <= gunshotNoiseRadius)
            {
                enemy.HearNoise(noisePosition);
            }
        }

        Debug.Log("Gunshot noise made.");
    }

    void DamageEnemy(RaycastHit hit)
    {
        EnemyHealth enemyHealth = hit.collider.GetComponent<EnemyHealth>();

        if (enemyHealth == null)
        {
            enemyHealth = hit.collider.GetComponentInParent<EnemyHealth>();
        }

        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage);
            Debug.Log("Enemy damaged!");
        }
        else
        {
            Debug.Log("Hit object does not have EnemyHealth.");
        }
    }

    void SpawnImpact(RaycastHit hit)
    {
        if (impactEffect != null)
        {
            Instantiate(
                impactEffect,
                hit.point,
                Quaternion.LookRotation(hit.normal)
            );
        }

        if (spawnDebugHitSphere)
        {
            GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.name = "Bullet Hit Marker";
            sphere.transform.position = hit.point;
            sphere.transform.localScale = Vector3.one * debugHitSphereSize;

            Collider sphereCollider = sphere.GetComponent<Collider>();

            if (sphereCollider != null)
            {
                Destroy(sphereCollider);
            }

            Destroy(sphere, 2f);
        }
    }

    void EjectCartridge()
    {
        if (cartridgePrefab == null || cartridgeEjectionPoint == null)
            return;

        GameObject cartridge = Instantiate(
            cartridgePrefab,
            cartridgeEjectionPoint.position,
            cartridgeEjectionPoint.rotation
        );

        Rigidbody rb = cartridge.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.AddForce(cartridgeEjectionPoint.right * cartridgeEjectionForce, ForceMode.Impulse);
        }
    }

    void Reload()
    {
        if (!canShootAfterPickup)
        {
            Debug.Log("Cannot reload: pickup delay");
            return;
        }

        if (isReloading)
        {
            Debug.Log("Already reloading");
            return;
        }

        if (currentAmmoInStorage <= 0)
        {
            Debug.Log("No ammo in storage");
            return;
        }

        if (currentAmmoInMag >= maxAmmoInMag)
        {
            Debug.Log("Magazine already full");
            return;
        }

        StartCoroutine(ReloadRoutine());
    }

    IEnumerator ReloadRoutine()
    {
        isReloading = true;
        canShoot = false;
        canSwitch = false;

        if (gun != null)
        {
            gun.SetBool("reload", true);
        }

        yield return new WaitForSeconds(reloadCooldown);

        int bulletsNeeded = maxAmmoInMag - currentAmmoInMag;
        int bulletsToReload = Mathf.Min(bulletsNeeded, currentAmmoInStorage);

        currentAmmoInMag += bulletsToReload;
        currentAmmoInStorage -= bulletsToReload;

        if (gun != null)
        {
            gun.SetBool("reload", false);
        }

        isReloading = false;
        canShoot = true;
        canSwitch = true;

        Debug.Log("Reloaded " + bulletsToReload + " bullets");
    }

    IEnumerator ResetShootAnimation()
    {
        yield return new WaitForSeconds(0.1f);

        if (gun != null)
        {
            gun.SetBool("shoot", false);
        }
    }

    IEnumerator TurnOffMuzzleLight()
    {
        yield return new WaitForSeconds(0.1f);

        if (muzzleFlashLight != null)
        {
            muzzleFlashLight.SetActive(false);
        }
    }

    IEnumerator AllowSwitchAfterShoot()
    {
        yield return new WaitForSeconds(shootCooldown);
        canSwitch = true;
    }
}