using UnityEngine;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    private Animator animator;
    private bool isDead = false;

    private NavMeshAgent agent;
    private Rigidbody rb;

    [Header("Key Drop")]
    public GameObject keyPrefab;
    public Transform keyDropPoint;
    public bool dropKeyOnDeath = true;
    public float keyGroundOffset = 0.15f;

    [Header("Death Fix")]
    public bool snapToGroundOnDeath = true;
    public float groundRayHeight = 2f;
    public float groundRayDistance = 5f;
    public LayerMask groundLayers = ~0;

    private bool hasDroppedKey = false;

    private void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead)
            return;

        currentHealth -= damageAmount;

        Debug.Log(gameObject.name + " took " + damageAmount + " damage. Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;

        Debug.Log(gameObject.name + " died.");

        if (ObjectiveManager.Instance != null)
        {
            ObjectiveManager.Instance.WardenEliminated();
            Debug.Log("Objective updated: Get out");
        }

        EnemyController controller = GetComponent<EnemyController>();

        if (controller != null)
        {
            controller.enabled = false;
        }

        if (agent != null)
        {
            agent.isStopped = true;
            agent.ResetPath();
            agent.velocity = Vector3.zero;
            agent.enabled = false;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        if (snapToGroundOnDeath)
        {
            SnapToGround();
        }

        if (dropKeyOnDeath)
        {
            DropKey();
        }

        if (animator != null)
        {
            animator.applyRootMotion = false;
            animator.SetBool("Death", true);
        }

        // Do not disable the collider.
        // Keeping it enabled helps stop the enemy root object from clipping.
        Collider enemyCollider = GetComponent<Collider>();

        if (enemyCollider != null)
        {
            enemyCollider.enabled = true;
        }
    }

    private void DropKey()
    {
        if (hasDroppedKey)
            return;

        hasDroppedKey = true;

        if (keyPrefab == null)
        {
            Debug.LogWarning("No key prefab assigned on " + gameObject.name);
            return;
        }

        Vector3 spawnPosition;

        if (keyDropPoint != null)
        {
            spawnPosition = keyDropPoint.position;
        }
        else
        {
            spawnPosition = transform.position;
        }

        Vector3 rayStart = spawnPosition + Vector3.up * groundRayHeight;

        if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, groundRayDistance, groundLayers, QueryTriggerInteraction.Ignore))
        {
            spawnPosition = hit.point + Vector3.up * keyGroundOffset;
        }

        Instantiate(keyPrefab, spawnPosition, Quaternion.identity);

        Debug.Log(gameObject.name + " dropped a key.");
    }

    private void SnapToGround()
    {
        Vector3 rayStart = transform.position + Vector3.up * groundRayHeight;

        RaycastHit hit;

        if (Physics.Raycast(rayStart, Vector3.down, out hit, groundRayDistance, groundLayers, QueryTriggerInteraction.Ignore))
        {
            Vector3 newPosition = transform.position;
            newPosition.y = hit.point.y;
            transform.position = newPosition;
        }
    }
}