using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class AddMorePracticeObstacles
{

    [MenuItem("Practica/Agregar mas obstaculos")]
    public static void Add()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        Scene scene = SceneManager.GetSceneByPath("Assets/Scenes/Prototype 1.unity");
        if (!scene.IsValid() || !scene.isLoaded) return;
        var roads = new List<Collider>();
        var occupied = new List<Vector3>();
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == "Obstaculos adicionales") return;
            foreach (Collider collider in root.GetComponentsInChildren<Collider>())
            {
                string label = collider.name.ToLowerInvariant();
                if (collider.enabled && !collider.isTrigger && (label.Contains("road") || label.Contains("recta") || label.Contains("carretera")))
                    roads.Add(collider);
                else if (collider.attachedRigidbody != null) occupied.Add(collider.bounds.center);
            }
        }
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Course Library/Obstacles/Barrel_02.prefab");
        if (prefab == null || roads.Count == 0) { Debug.LogWarning("No se encontraron carreteras activas para colocar barriles."); return; }
        Physics.SyncTransforms();
        var points = new List<Vector3>();
        foreach (Collider road in roads)
        {
            Bounds bounds = road.bounds;
            bool alongZ = bounds.size.z >= bounds.size.x;
            float length = alongZ ? bounds.size.z : bounds.size.x;
            float width = alongZ ? bounds.size.x : bounds.size.z;
            int count = Mathf.Clamp(Mathf.FloorToInt(length / 14f), 1, 12);
            for (int i = 0; i < count; i++)
            {
                float along = Mathf.Lerp(-length * 0.5f, length * 0.5f, (i + 1f) / (count + 1f));
                float across = (i % 2 == 0 ? -1 : 1) * Mathf.Min(3f, width * 0.22f);
                Vector3 point = bounds.center + (alongZ ? new Vector3(across, 0, along) : new Vector3(along, 0, across));
                RaycastHit hit;
                if (!road.Raycast(new Ray(new Vector3(point.x, bounds.max.y + 10, point.z), Vector3.down), out hit, bounds.size.y + 20)) continue;
                point = hit.point + Vector3.up * 0.1f;
                bool clear = true;
                foreach (Vector3 other in occupied)
                    if (Vector2.Distance(new Vector2(point.x, point.z), new Vector2(other.x, other.z)) < 6f) { clear = false; break; }
                if (!clear) continue;
                points.Add(point);
                occupied.Add(point);
            }
        }
        if (points.Count == 0) { Debug.LogWarning("No queda espacio libre suficiente para agregar barriles."); return; }
        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Agregar mas obstaculos");
        GameObject container = new GameObject("Obstaculos adicionales");
        SceneManager.MoveGameObjectToScene(container, scene);
        Undo.RegisterCreatedObjectUndo(container, "Crear grupo");
        foreach (Vector3 point in points)
        {
            GameObject item = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            Undo.RegisterCreatedObjectUndo(item, "Agregar barril");
            item.name = "Barril adicional";
            item.transform.SetParent(container.transform);
            item.transform.position = point;
            item.transform.rotation = Quaternion.identity;
            Rigidbody body = item.GetComponent<Rigidbody>();
            if (body == null) body = Undo.AddComponent<Rigidbody>(item);
            body.mass = 20f;
            body.useGravity = true;
            body.isKinematic = false;
        }
        Undo.CollapseUndoOperations(group);
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("Se agregaron " + points.Count + " barriles adicionales a Prototype 1. Guarda con Ctrl+S.");
    }
}
