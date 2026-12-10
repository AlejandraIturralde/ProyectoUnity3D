using System.Collections.Generic;
using UnityEngine;

public class RoadBoundary : MonoBehaviour
{
    public float halfWidth = 1f;
    public float halfLength = 1.7f;
    private readonly List<Collider> roads = new List<Collider>();
    private Vector3 safePosition;
    private Quaternion safeRotation;
    private bool hasSafePosition;

    private void Awake()
    {
        foreach (GameObject root in gameObject.scene.GetRootGameObjects())
        foreach (Collider c in root.GetComponentsInChildren<Collider>())
        {
            string label = c.name.ToLowerInvariant();
            if (c.enabled && !c.isTrigger && c.attachedRigidbody == null &&
                (label.Contains("road") || label.Contains("recta") || label.Contains("carretera") || label.Contains("curva"))) roads.Add(c);
        }
        Remember();
    }

    public bool Allows(Vector3 position, Quaternion rotation)
    {
        // Si comienza fuera del tramo, permite entrar antes de activar el limite.
        if (!hasSafePosition) return true;
        return IsOnRoad(position);
    }

    private bool IsOnRoad(Vector3 position)
    {
        if (roads.Count == 0) return true;
        // Comprueba el centro del carrito. Las cuatro esquinas bloqueaban
        // el movimiento en uniones, curvas y posiciones iniciales cercanas al borde.
        foreach (Collider road in roads)
        {
            if (road == null || !road.enabled || !road.gameObject.activeInHierarchy) continue;
            Bounds bounds = road.bounds;
            RaycastHit hit;
            if (road.Raycast(new Ray(new Vector3(position.x, bounds.max.y + 10, position.z), Vector3.down), out hit, bounds.size.y + 20))
                return true;
        }
        return false;
    }

    private void Remember()
    {
        if (!IsOnRoad(transform.position)) return;
        safePosition = transform.position;
        safeRotation = transform.rotation;
        hasSafePosition = true;
    }

    private void LateUpdate()
    {
        if (IsOnRoad(transform.position)) { Remember(); return; }
        if (!hasSafePosition) return;
        transform.SetPositionAndRotation(safePosition, safeRotation);
        Rigidbody body = GetComponent<Rigidbody>();
        if (body != null && !body.isKinematic)
        {
            body.position = safePosition;
            body.rotation = safeRotation;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
    }
}
