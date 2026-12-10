using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class InstallPhysicalRoadBarriers
{
    static InstallPhysicalRoadBarriers() { EditorApplication.delayCall += Install; }

    [MenuItem("Practica/Poner barreras y liberar recorrido")]
    public static void Install()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        Scene scene = SceneManager.GetSceneByPath("Assets/Scenes/Prototype 1.unity");
        if (!scene.IsValid() || !scene.isLoaded) return;
        // Los tramos del cuadrado estaban repartidos entre SampleScene y Prototype 1.
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene source = SceneManager.GetSceneAt(i);
            if (source == scene || !source.isLoaded) continue;
            foreach (GameObject root in source.GetRootGameObjects())
            {
                if (!root.name.StartsWith("Ground_Road")) continue;
                Undo.MoveGameObjectToScene(root, scene, "Reunir carreteras en Prototype 1");
                EditorSceneManager.MarkSceneDirty(source);
            }
        }
        var roads = new List<Collider>();
        GameObject previous = null;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == "Barreras exteriores") previous = root;
            foreach (RoadBoundary boundary in root.GetComponentsInChildren<RoadBoundary>(true))
            {
                if (!boundary.enabled) continue;
                Undo.RecordObject(boundary, "Quitar limite invisible");
                boundary.enabled = false;
            }
            foreach (PlayerController player in root.GetComponentsInChildren<PlayerController>())
            {
                Rigidbody body = player.GetComponent<Rigidbody>();
                if (body == null) body = Undo.AddComponent<Rigidbody>(player.gameObject);
                Undo.RecordObject(body, "Configurar colisiones del carrito");
                body.mass = 1000;
                body.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
                body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
                if (player.GetComponentInChildren<Collider>() == null) Undo.AddComponent<BoxCollider>(player.gameObject);
            }
            foreach (Collider c in root.GetComponentsInChildren<Collider>())
            {
                string n = c.name.ToLowerInvariant();
                if (c.enabled && !c.isTrigger && c.attachedRigidbody == null &&
                    (n.Contains("ground") || n.Contains("road") || n.Contains("recta") || n.Contains("carretera") || n.Contains("curva"))) roads.Add(c);
            }
        }
        EditorSceneManager.MarkSceneDirty(scene);
        if (roads.Count == 0) return;
        if (previous != null && previous.transform.Find("Estilo rojo blanco Ground v3") != null) return;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return;
        if (!AssetDatabase.IsValidFolder("Assets/Circuito")) AssetDatabase.CreateFolder("Assets", "Circuito");
        const string path = "Assets/Circuito/Barrera.mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader) { color = new Color(1f, 0.65f, 0.05f) };
            AssetDatabase.CreateAsset(material, path);
        }
        Material red = GetMaterial("BarreraRoja", new Color(0.8f, 0.045f, 0.035f), shader);
        Material white = GetMaterial("BarreraBlanca", new Color(0.92f, 0.92f, 0.9f), shader);
        Material cap = GetMaterial("BarreraSuperior", new Color(0.14f, 0.16f, 0.18f), shader);
        if (previous != null) Undo.DestroyObjectImmediate(previous);
        GameObject container = new GameObject("Barreras exteriores");
        SceneManager.MoveGameObjectToScene(container, scene);
        Undo.RegisterCreatedObjectUndo(container, "Crear barreras exteriores");
        Physics.SyncTransforms();
        foreach (Collider road in roads)
        {
            BoxCollider box = road as BoxCollider;
            MeshFilter mesh = road.GetComponent<MeshFilter>();
            Bounds local;
            if (box != null) local = new Bounds(box.center, box.size);
            else if (mesh != null && mesh.sharedMesh != null) local = mesh.sharedMesh.bounds;
            else continue;
            for (int axis = 0; axis < 2; axis++)
            for (int sign = -1; sign <= 1; sign += 2)
            {
                Vector3 a = local.center;
                Vector3 b = local.center;
                if (axis == 0) { a.x = b.x = local.center.x + sign * local.extents.x; a.z = local.min.z; b.z = local.max.z; }
                else { a.z = b.z = local.center.z + sign * local.extents.z; a.x = local.min.x; b.x = local.max.x; }
                a = road.transform.TransformPoint(a);
                b = road.transform.TransformPoint(b);
                Vector3 outward = road.transform.TransformVector(axis == 0 ? Vector3.right * sign : Vector3.forward * sign).normalized;
                Vector3 direction = (b - a).normalized;
                int count = Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(a, b) / 1.5f));
                float length = Vector3.Distance(a, b) / count;
                for (int i = 0; i < count; i++)
                {
                    Vector3 point = Vector3.Lerp(a, b, (i + 0.5f) / count);
                    bool connected = false;
                    foreach (Collider other in roads)
                    {
                        if (other == road) continue;
                        RaycastHit hit;
                        Vector3 probe = point + outward * 0.4f;
                        if (other.Raycast(new Ray(new Vector3(probe.x, other.bounds.max.y + 5, probe.z), Vector3.down), out hit, other.bounds.size.y + 10)) { connected = true; break; }
                    }
                    if (connected) continue;
                    GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    SceneManager.MoveGameObjectToScene(wall, scene);
                    Undo.RegisterCreatedObjectUndo(wall, "Crear barrera");
                    wall.name = "Barrera exterior";
                    wall.transform.SetParent(container.transform);
                    wall.transform.position = point + outward * 0.3f + Vector3.up * 0.55f;
                    wall.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
                    wall.transform.localScale = new Vector3(0.6f, 1.1f, length + 0.02f);
                    wall.GetComponent<Renderer>().sharedMaterial = i % 2 == 0 ? red : white;
                    GameObject top = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    SceneManager.MoveGameObjectToScene(top, scene);
                    Undo.RegisterCreatedObjectUndo(top, "Crear remate de barrera");
                    top.name = "Remate superior";
                    top.transform.SetParent(wall.transform, false);
                    top.transform.localPosition = new Vector3(0, 0.46f, 0);
                    top.transform.localScale = new Vector3(1.05f, 0.08f, 1);
                    top.GetComponent<Renderer>().sharedMaterial = cap;
                    Object.DestroyImmediate(top.GetComponent<Collider>());
                }
            }
        }
        GameObject marker = new GameObject("Estilo rojo blanco Ground v3");
        SceneManager.MoveGameObjectToScene(marker, scene);
        marker.transform.SetParent(container.transform, false);
        Undo.RegisterCreatedObjectUndo(marker, "Marcar estilo aplicado");
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("Recorrido liberado y barreras fisicas creadas en bordes exteriores. Guarda con Ctrl+S.");
    }

    private static Material GetMaterial(string name, Color color, Shader shader)
    {
        string path = "Assets/Circuito/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader) { color = color };
            AssetDatabase.CreateAsset(material, path);
        }
        return material;
    }
}
