using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SetupPrototypeObstacles
{

    [MenuItem("Practica/Corregir obstaculos en Prototype 1")]
    public static void Setup()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        Scene scene = SceneManager.GetSceneByPath("Assets/Scenes/Prototype 1.unity");
        if (!scene.IsValid() || !scene.isLoaded) return;
        foreach (GameObject root in scene.GetRootGameObjects())
            if (root.name == "Obstaculos adicionales" && root.transform.Find("Configurado en Prototype 1") != null) return;

        // Conserva el circuito anterior desactivado; recupera las carreteras originales.
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == "Circuito cuadrado")
            {
                Undo.RecordObject(root, "Desactivar circuito generado");
                root.SetActive(false);
                continue;
            }
            if (root.name == "Obstaculos adicionales")
            {
                Undo.RecordObject(root, "Conservar obstaculos anteriores");
                root.name = "Obstaculos anteriores (desactivados)";
                root.SetActive(false);
                continue;
            }
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
            {
                if (child.name != "Road" && !child.name.StartsWith("Road (")) continue;
                Undo.RecordObject(child.gameObject, "Activar carretera de Prototype 1");
                child.gameObject.SetActive(true);
            }
        }
        Physics.SyncTransforms();
        AddMorePracticeObstacles.Add();
        VaryPracticeObstacles.Replace();
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name != "Obstaculos adicionales") continue;
            GameObject marker = new GameObject("Configurado en Prototype 1");
            SceneManager.MoveGameObjectToScene(marker, scene);
            marker.transform.SetParent(root.transform, false);
            Undo.RegisterCreatedObjectUndo(marker, "Marcar configuracion");
        }
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("Obstaculos variados colocados en las carreteras de Prototype 1. Circuito cuadrado desactivado. Guarda con Ctrl+S.");
    }
}
