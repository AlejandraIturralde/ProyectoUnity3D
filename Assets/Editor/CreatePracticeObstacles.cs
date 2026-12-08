using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class CreatePracticeObstacles
{
    static CreatePracticeObstacles()
    {
        EditorApplication.delayCall += AddObstacles;
    }

    [MenuItem("Practica/Crear 6 obstaculos")]
    public static void AddObstacles()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;

        Scene scene = SceneManager.GetSceneByPath("Assets/Scenes/Prototype 1.unity");
        if (!scene.IsValid() || !scene.isLoaded) return;
        foreach (GameObject root in scene.GetRootGameObjects())
            if (root.name == "Obstacles") return;

        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Course Library/Obstacles/Barrel_02.prefab");
        if (prefab == null) return;

        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Crear obstaculos de la practica");
        GameObject container = new GameObject("Obstacles");
        SceneManager.MoveGameObjectToScene(container, scene);
        Undo.RegisterCreatedObjectUndo(container, "Crear grupo de obstaculos");

        for (int i = 0; i < 6; i++)
        {
            GameObject obstacle = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            Undo.RegisterCreatedObjectUndo(obstacle, "Crear barril");
            obstacle.name = "Barril_" + (i + 1);
            obstacle.transform.SetParent(container.transform);
            obstacle.transform.position = new Vector3(i % 2 == 0 ? -2.5f : 2.5f, 0.1f, 25f + i * 15f);
            obstacle.transform.rotation = Quaternion.identity;
            Rigidbody body = obstacle.GetComponent<Rigidbody>();
            if (body == null) body = Undo.AddComponent<Rigidbody>(obstacle);
            body.mass = 20f;
        }

        Undo.CollapseUndoOperations(group);
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("Se agregaron 6 barriles con Rigidbody a Prototype 1. Guarda la escena con Ctrl+S.");
    }
}
