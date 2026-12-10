using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CreateSquareCircuit
{

    [MenuItem("Practica/Crear circuito cuadrado")]
    public static void Create()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        Scene scene = SceneManager.GetSceneByPath("Assets/Scenes/Prototype 1.unity");
        if (!scene.IsValid() || !scene.isLoaded) return;
        foreach (GameObject root in scene.GetRootGameObjects())
            if (root.name == "Circuito cuadrado") return;

        GameObject barrel = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Course Library/Obstacles/Barrel_02.prefab");
        if (barrel == null) { Debug.LogError("No se encontro el prefab Barrel_02."); return; }
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return;
        if (!AssetDatabase.IsValidFolder("Assets/Circuito")) AssetDatabase.CreateFolder("Assets", "Circuito");
        Material asphalt = MaterialFor("Asfalto", new Color(0.15f, 0.17f, 0.19f), shader);
        Material white = MaterialFor("Blanco", Color.white, shader);
        Material red = MaterialFor("Rojo", new Color(0.8f, 0.12f, 0.08f), shader);
        Material grass = MaterialFor("Cesped", new Color(0.28f, 0.4f, 0.18f), shader);

        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Crear circuito cuadrado");
        GameObject circuit = new GameObject("Circuito cuadrado");
        SceneManager.MoveGameObjectToScene(circuit, scene);
        Undo.RegisterCreatedObjectUndo(circuit, "Crear circuito");
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == "Obstacles") Disable(root);
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
                if (child.name == "Road") Disable(child.gameObject);
        }

        // Superficie a Y=0. Los tramos comparten altura y se unen sin huecos.
        Box("Terreno", new Vector3(40, -0.55f, 40), new Vector3(140, 0.5f, 140), grass, circuit.transform, true);
        Box("Recta izquierda", new Vector3(0, -0.2f, 40), new Vector3(16, 0.4f, 96), asphalt, circuit.transform, true);
        Box("Recta derecha", new Vector3(80, -0.2f, 40), new Vector3(16, 0.4f, 96), asphalt, circuit.transform, true);
        Box("Recta superior", new Vector3(40, -0.2f, 80), new Vector3(64, 0.4f, 16), asphalt, circuit.transform, true);
        Box("Recta inferior", new Vector3(40, -0.2f, 0), new Vector3(64, 0.4f, 16), asphalt, circuit.transform, true);
        for (int i = 0; i < 12; i++)
        {
            float p = 11 + i * 5;
            Box("Linea", new Vector3(0, 0.012f, p), new Vector3(0.18f, 0.02f, 2), white, circuit.transform, false);
            Box("Linea", new Vector3(80, 0.012f, p), new Vector3(0.18f, 0.02f, 2), white, circuit.transform, false);
            Box("Linea", new Vector3(p, 0.012f, 0), new Vector3(2, 0.02f, 0.18f), white, circuit.transform, false);
            Box("Linea", new Vector3(p, 0.012f, 80), new Vector3(2, 0.02f, 0.18f), white, circuit.transform, false);
        }
        for (int i = 0; i < 48; i++)
        {
            float p = -7 + i * 2;
            Material color = i % 2 == 0 ? red : white;
            Box("Borde exterior", new Vector3(-8, 0.04f, p), new Vector3(0.6f, 0.08f, 2), color, circuit.transform, false);
            Box("Borde exterior", new Vector3(88, 0.04f, p), new Vector3(0.6f, 0.08f, 2), color, circuit.transform, false);
            Box("Borde exterior", new Vector3(p, 0.04f, -8), new Vector3(2, 0.08f, 0.6f), color, circuit.transform, false);
            Box("Borde exterior", new Vector3(p, 0.04f, 88), new Vector3(2, 0.08f, 0.6f), color, circuit.transform, false);
        }
        for (int i = 0; i < 16; i++)
            Box("Salida", new Vector3(-7.5f + i, 0.025f, 8), new Vector3(1, 0.03f, 1.5f), i % 2 == 0 ? white : asphalt, circuit.transform, false);

        GameObject obstacles = new GameObject("Obstaculos del circuito");
        Undo.RegisterCreatedObjectUndo(obstacles, "Crear obstaculos");
        obstacles.transform.SetParent(circuit.transform, false);
        for (int side = 0; side < 4; side++)
        for (int i = 0; i < 3; i++)
        {
            float along = 22 + i * 18;
            float across = i % 2 == 0 ? -3 : 3;
            Vector3 position = side == 0 ? new Vector3(across, 0.1f, along)
                : side == 1 ? new Vector3(along, 0.1f, 80 + across)
                : side == 2 ? new Vector3(80 + across, 0.1f, along)
                : new Vector3(along, 0.1f, across);
            GameObject item = (GameObject)PrefabUtility.InstantiatePrefab(barrel, scene);
            Undo.RegisterCreatedObjectUndo(item, "Crear barril");
            item.transform.SetParent(obstacles.transform);
            item.transform.position = position;
            item.transform.rotation = Quaternion.identity;
            Rigidbody body = item.GetComponent<Rigidbody>();
            if (body == null) body = Undo.AddComponent<Rigidbody>(item);
            body.mass = 20;
            body.isKinematic = false;
        }
        Undo.CollapseUndoOperations(group);
        EditorSceneManager.MarkSceneDirty(scene);
        Selection.activeGameObject = circuit;
        Debug.Log("Circuito creado con 12 obstaculos. Guarda con Ctrl+S. Inicio recomendado del carrito: (0, 0.2, 3), rotacion (0,0,0).");
    }

    private static void Disable(GameObject item)
    {
        Undo.RecordObject(item, "Desactivar carretera anterior");
        item.SetActive(false);
    }

    private static Material MaterialFor(string name, Color color, Shader shader)
    {
        string path = "Assets/Circuito/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null) return material;
        material = new Material(shader) { color = color };
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static void Box(string name, Vector3 position, Vector3 scale, Material material, Transform parent, bool collider)
    {
        GameObject item = GameObject.CreatePrimitive(PrimitiveType.Cube);
        SceneManager.MoveGameObjectToScene(item, parent.gameObject.scene);
        Undo.RegisterCreatedObjectUndo(item, "Crear tramo del circuito");
        item.name = name;
        item.transform.SetParent(parent, false);
        item.transform.position = position;
        item.transform.localScale = scale;
        item.GetComponent<Renderer>().sharedMaterial = material;
        if (!collider) Object.DestroyImmediate(item.GetComponent<Collider>());
    }
}
