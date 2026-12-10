using UnityEngine;

public class FallingObstacles : MonoBehaviour
{
    public Transform vehicle;
    public GameObject obstaclePrefab;
    [Min(0.5f)] public float interval = 2.5f;
    [Min(1f)] public float height = 15f;
    [Min(2f)] public float distanceAhead = 18f;
    [Min(0f)] public float lateralRange = 3f;
    [Min(1f)] public float lifetime = 15f;
    private float timer;

    private void OnEnable() { timer = interval; }

    private void Update()
    {
        if (vehicle == null || obstaclePrefab == null) return;
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = Mathf.Max(0.5f, interval);

        Vector3 forward = Vector3.ProjectOnPlane(vehicle.forward, Vector3.up).normalized;
        Vector3 right = Vector3.Cross(Vector3.up, forward);
        Vector3 target = vehicle.position + forward * distanceAhead
            + right * Random.Range(-lateralRange, lateralRange);
        // Solo genera sobre una superficie de carretera, incluso al girar.
        RaycastHit[] hits = Physics.RaycastAll(target + Vector3.up * 50f, Vector3.down, 100f);
        bool found = false;
        float surfaceY = float.NegativeInfinity;
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.isTrigger || hit.rigidbody != null) continue;
            string objectName = hit.collider.name.ToLowerInvariant();
            if (!objectName.Contains("road") && !objectName.Contains("recta")
                && !objectName.Contains("carretera") && !objectName.Contains("curva")) continue;
            if (hit.point.y > surfaceY) { surfaceY = hit.point.y; found = true; }
        }
        if (!found) return;
        target.y = surfaceY + height;
        GameObject obstacle = Instantiate(obstaclePrefab, target, Quaternion.Euler(0, Random.Range(0f, 360f), 0));
        obstacle.name = "Roca del cielo";
        Rigidbody body = obstacle.GetComponent<Rigidbody>();
        if (body == null) body = obstacle.AddComponent<Rigidbody>();
        body.mass = 40f;
        body.useGravity = true;
        body.isKinematic = false;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        Destroy(obstacle, Mathf.Max(1f, lifetime));
    }
}
