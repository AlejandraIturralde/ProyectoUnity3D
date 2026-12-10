using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class DistributeTrackObstacles
{
    static DistributeTrackObstacles() { EditorApplication.delayCall += Apply; }

    [MenuItem("Practica/Repartir obstaculos y activar rocas")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        Scene scene = SceneManager.GetSceneByPath("Assets/Scenes/Prototype 1.unity");
        if (!scene.IsValid() || !scene.isLoaded) return;
        InstallFallingObstacles.Install();
        var roads = new List<Collider>();
        var occupied = new List<Vector3>();
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == "Obstaculos por todos los tramos") return;
            foreach (Collider c in root.GetComponentsInChildren<Collider>())
            {
                if (!c.enabled || c.isTrigger || !c.gameObject.activeInHierarchy) continue;
                string label = c.name.ToLowerInvariant();
                if (c.attachedRigidbody == null && (label.Contains("road") || label.Contains("carretera") || label.Contains("recta") || label.Contains("curva"))) roads.Add(c);
                else if (c.attachedRigidbody != null) occupied.Add(c.bounds.center);
            }
        }
        if (roads.Count == 0) { Debug.LogWarning("No hay carreteras activas en Prototype 1."); return; }
        string[] names = { "Prop_Cone_01", "Crate_01", "Prop_Spool_02", "SM_Rock_Boulder_01" };
        var prefabs = new GameObject[names.Length];
        for (int i = 0; i < names.Length; i++)
        {
            prefabs[i] = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Course Library/Obstacles/" + names[i] + ".prefab");
            if (prefabs[i] == null) return;
        }
        Physics.SyncTransforms();
        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Repartir obstaculos por los tramos");
        GameObject container = new GameObject("Obstaculos por todos los tramos");
        SceneManager.MoveGameObjectToScene(container, scene);
        Undo.RegisterCreatedObjectUndo(container, "Crear grupo");
        int total = 0;
        foreach (Collider road in roads)
        {
            MeshFilter mesh = road.GetComponent<MeshFilter>();
            Bounds local;
            BoxCollider box = road as BoxCollider;
            if (box != null) local = new Bounds(box.center, box.size);
            else if (mesh != null && mesh.sharedMesh != null) local = mesh.sharedMesh.bounds;
            else continue;
            Transform t = road.transform;
            float sizeX = t.TransformVector(Vector3.right * local.size.x).magnitude;
            float sizeZ = t.TransformVector(Vector3.forward * local.size.z).magnitude;
            bool alongX = sizeX >= sizeZ;
            float length = Mathf.Max(sizeX, sizeZ);
            float width = Mathf.Min(sizeX, sizeZ);
            int count = Mathf.Clamp(Mathf.FloorToInt(length / 16f), 2, 18);
            for (int i = 0; i < count; i++)
            {
                // Distribucion escalonada en ambos lados y el centro, lejos de los extremos.
                float along = -0.4f + 0.8f * (i + 0.5f) / count;
                float across = (i % 3 - 1) * 0.23f;
                Vector3 localPoint = local.center + new Vector3(
                    local.size.x * (alongX ? along : across), 0,
                    local.size.z * (alongX ? across : along));
                Vector3 point = t.TransformPoint(localPoint);
                RaycastHit hit;
                if (!road.Raycast(new Ray(new Vector3(point.x, road.bounds.max.y + 10, point.z), Vector3.down), out hit, road.bounds.size.y + 20)) continue;
                point = hit.point;
                bool clear = true;
                foreach (Vector3 other in occupied)
                    if (Vector2.Distance(new Vector2(point.x, point.z), new Vector2(other.x, other.z)) < 5f) { clear = false; break; }
                if (!clear || width < 4f) continue;
                int type = total % prefabs.Length;
                GameObject item = (GameObject)PrefabUtility.InstantiatePrefab(prefabs[type], scene);
                Undo.RegisterCreatedObjectUndo(item, "Colocar obstaculo");
                item.transform.SetParent(container.transform);
                item.transform.SetPositionAndRotation(point + Vector3.up * 0.1f, Quaternion.Euler(0, total * 37 % 360, 0));
                Rigidbody body = item.GetComponent<Rigidbody>();
                if (body == null) body = Undo.AddComponent<Rigidbody>(item);
                body.mass = type == 0 ? 10 : 30;
                body.isKinematic = false;
                body.useGravity = true;
                occupied.Add(point);
                total++;
            }
        }
        if (total == 0) Undo.DestroyObjectImmediate(container);
        Undo.CollapseUndoOperations(group);
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("Se agregaron " + total + " obstaculos variados por las carreteras de Prototype 1 y se configuraron las rocas del cielo. Guarda con Ctrl+S.");
    }
}
