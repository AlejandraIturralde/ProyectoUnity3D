using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class InstallRoadBoundaryAndStart
{

    [MenuItem("Practica/Limitar carretera y agregar obstaculos al inicio")]
    public static void Install()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        Scene scene = SceneManager.GetSceneByPath("Assets/Scenes/Prototype 1.unity");
        if (!scene.IsValid() || !scene.isLoaded) return;
        PlayerController player = null;
        bool installed = false;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == "Obstaculos de salida") installed = true;
            if (player == null) player = root.GetComponentInChildren<PlayerController>();
        }
        if (player == null) return;
        if (player.GetComponent<RoadBoundary>() == null) Undo.AddComponent<RoadBoundary>(player.gameObject);
        if (installed) { EditorSceneManager.MarkSceneDirty(scene); return; }
        string[] files = { "Prop_Cone_01", "Crate_01", "Prop_Cone_01", "Prop_Spool_02" };
        GameObject[] prefabs = new GameObject[files.Length];
        for (int i = 0; i < files.Length; i++)
        {
            prefabs[i] = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Course Library/Obstacles/" + files[i] + ".prefab");
            if (prefabs[i] == null) return;
        }
        Physics.SyncTransforms();
        GameObject container = new GameObject("Obstaculos de salida");
        SceneManager.MoveGameObjectToScene(container, scene);
        Undo.RegisterCreatedObjectUndo(container, "Crear obstaculos de salida");
        int placed = 0;
        for (int i = 0; i < files.Length; i++)
        {
            Vector3 target = player.transform.position + player.transform.forward * (10 + i * 7)
                + player.transform.right * (i % 2 == 0 ? -2f : 2f);
            RaycastHit[] hits = Physics.RaycastAll(target + Vector3.up * 20, Vector3.down, 40);
            bool found = false;
            float highest = float.NegativeInfinity;
            foreach (RaycastHit hit in hits)
            {
                string label = hit.collider.name.ToLowerInvariant();
                if (hit.collider.gameObject.scene != scene || hit.collider.isTrigger || hit.rigidbody != null) continue;
                if (!label.Contains("road") && !label.Contains("recta") && !label.Contains("carretera") && !label.Contains("curva")) continue;
                if (hit.point.y > highest) { highest = hit.point.y; found = true; }
            }
            if (!found) continue;
            target.y = highest + 0.1f;
            // Evita superponerlos con los obstaculos que ya existen.
            bool occupied = false;
            foreach (Collider c in Physics.OverlapSphere(target + Vector3.up, 2f))
                if (c.attachedRigidbody != null) { occupied = true; break; }
            if (occupied) continue;
            GameObject item = (GameObject)PrefabUtility.InstantiatePrefab(prefabs[i], scene);
            Undo.RegisterCreatedObjectUndo(item, "Crear obstaculo inicial");
            item.transform.SetParent(container.transform);
            item.transform.SetPositionAndRotation(target, Quaternion.identity);
            Rigidbody body = item.GetComponent<Rigidbody>();
            if (body == null) body = Undo.AddComponent<Rigidbody>(item);
            body.mass = i % 2 == 0 ? 10 : 25;
            body.useGravity = true;
            body.isKinematic = false;
            placed++;
        }
        if (placed == 0) Undo.DestroyObjectImmediate(container);
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("Limite de carretera instalado y " + placed + " obstaculos de salida agregados. Guarda con Ctrl+S.");
    }
}
