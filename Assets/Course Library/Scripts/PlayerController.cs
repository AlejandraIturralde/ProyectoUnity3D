using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 15f;
    public float turnSpeed = 60f;

    private float horizontalInput;
    private float forwardInput;
    private RoadBoundary roadBoundary;

    private void Start() { roadBoundary = GetComponent<RoadBoundary>(); }

    private void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        forwardInput = Input.GetAxis("Vertical");

        Quaternion rotation = transform.rotation * Quaternion.Euler(0, turnSpeed * horizontalInput * Time.deltaTime, 0);
        // Permite girar incluso cuando esta detenido junto al borde.
        transform.rotation = rotation;
        Vector3 movement = transform.forward * speed * forwardInput * Time.deltaTime;
        Rigidbody body = GetComponent<Rigidbody>();
        if (body != null && movement.sqrMagnitude > 0f)
        {
            Physics.SyncTransforms();
            float distance = movement.magnitude;
            foreach (RaycastHit hit in body.SweepTestAll(movement.normalized, distance + 0.1f, QueryTriggerInteraction.Ignore))
                if (hit.collider.name.StartsWith("Barrera")) distance = Mathf.Min(distance, Mathf.Max(0, hit.distance - 0.05f));
            movement = movement.normalized * distance;
        }
        int steps = Mathf.Max(1, Mathf.CeilToInt(movement.magnitude / 0.25f));
        for (int i = 0; i < steps; i++)
        {
            Vector3 next = transform.position + movement / steps;
            transform.position = next;
        }
    }
}
