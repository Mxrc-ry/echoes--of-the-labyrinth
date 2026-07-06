using UnityEngine;

public class WardenSeenByPlayer : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;

    [Header("Detection")]
    public float maxSeeDistance = 30f;

    [Tooltip("Put walls/solid objects here. Do NOT include floor/dirt if you don't want the floor to block vision.")]
    public LayerMask blockingLayers = ~0;

    public bool debugLogs = true;

    private bool hasBeenSeen = false;
    private Renderer[] enemyRenderers;

    private void Start()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        enemyRenderers = GetComponentsInChildren<Renderer>(true);

        if (debugLogs)
        {
            Debug.Log("WardenSeenByPlayer started on: " + gameObject.name);
            Debug.Log("Enemy renderers found: " + enemyRenderers.Length);
        }
    }

    private void Update()
    {
        if (hasBeenSeen)
            return;

        if (playerCamera == null)
            return;

        if (CanPlayerActuallySeeWarden())
        {
            hasBeenSeen = true;

            if (debugLogs)
            {
                Debug.Log("Player can actually see the warden.");
            }

            if (ObjectiveManager.Instance != null)
            {
                ObjectiveManager.Instance.WardenFound();
            }

            enabled = false;
        }
    }

    private bool CanPlayerActuallySeeWarden()
    {
        float distanceToEnemy = Vector3.Distance(playerCamera.transform.position, transform.position);

        if (distanceToEnemy > maxSeeDistance)
            return false;

        Plane[] cameraPlanes = GeometryUtility.CalculateFrustumPlanes(playerCamera);

        foreach (Renderer enemyRenderer in enemyRenderers)
        {
            if (enemyRenderer == null)
                continue;

            if (!GeometryUtility.TestPlanesAABB(cameraPlanes, enemyRenderer.bounds))
                continue;

            Bounds b = enemyRenderer.bounds;

            Vector3[] pointsToCheck =
            {
                b.center,
                new Vector3(b.center.x, b.max.y, b.center.z), // head/top
                new Vector3(b.center.x, b.center.y + b.extents.y * 0.5f, b.center.z), // upper chest
                new Vector3(b.center.x, b.center.y - b.extents.y * 0.25f, b.center.z) // lower body
            };

            foreach (Vector3 point in pointsToCheck)
            {
                if (PointIsVisible(point))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private bool PointIsVisible(Vector3 targetPoint)
    {
        Vector3 viewportPoint = playerCamera.WorldToViewportPoint(targetPoint);

        if (viewportPoint.z <= 0)
            return false;

        if (viewportPoint.x < 0 || viewportPoint.x > 1 || viewportPoint.y < 0 || viewportPoint.y > 1)
            return false;

        Vector3 direction = targetPoint - playerCamera.transform.position;
        float distance = direction.magnitude;

        RaycastHit hit;

        if (Physics.Raycast(
            playerCamera.transform.position,
            direction.normalized,
            out hit,
            distance,
            blockingLayers,
            QueryTriggerInteraction.Ignore))
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform))
            {
                return true;
            }

            EnemyHealth enemyHealth = hit.collider.GetComponentInParent<EnemyHealth>();

            if (enemyHealth != null && enemyHealth.transform == transform)
            {
                return true;
            }

            if (debugLogs)
            {
                Debug.Log("Warden blocked by: " + hit.transform.name);
            }

            return false;
        }

        // Nothing blocked the ray, so the point is visible
        return true;
    }
}