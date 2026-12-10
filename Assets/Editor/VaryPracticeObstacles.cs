using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class VaryPracticeObstacles
{

    [MenuItem("Practica/Usar conos cajas y carretes")]
    public static void Replace()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        Scene scene = SceneManager.GetSceneByPath("Assets/Scenes/Prototype 1.unity");
        if (!scene.IsValid() || !scene.isLoaded) return;
        GameObject container = null;
        foreach (GameObject root in scene.GetRootGameObjects())
            if (root.name == "Obstaculos adicionales") container = root;
        if (container == null)
        {
            AddMorePracticeObstacles.Add();
            foreach (GameObject root in scene.GetRootGameObjects())
                if (root.name == "Obstaculos adicionales") container = root;
        }
        if (container == null || container.transform.Find("Variedad aplicada") != null) return;
        string[] files = { "Prop_Cone_01", "Crate_01", "Prop_Spool_02" };
        string[] names = { "Cono", "Caja", "Carrete" };
        float[] masses = { 10f, 25f, 40f };
        var prefabs = new GameObject[3];
        for (int i = 0; i < 3; i++)
        {
            prefabs[i] = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Course Library/Obstacles/" + files[i] + ".prefab");
            if (prefabs[i] == null) return;
        }
        var originals = new List<GameObject>();
        foreach (Transform child in container.transform) originals.Add(child.gameObject);
        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Cambiar tipos de obstaculos");
        for (int i = 0; i < originals.Count; i++)
        {
            GameObject original = originals[i];
            int type = i % 3;
            GameObject item = (GameObject)PrefabUtility.InstantiatePrefab(prefabs[type], scene);
            Undo.RegisterCreatedObjectUndo(item, "Crear obstaculo variado");
            item.name = names[type] + " adicional " + (i + 1);
            item.transform.SetParent(container.transform);
            item.transform.SetPositionAndRotation(original.transform.position, original.transform.rotation);
            Rigidbody body = item.GetComponent<Rigidbody>();
            if (body == null) body = Undo.AddComponent<Rigidbody>(item);
            body.mass = masses[type];
            body.useGravity = true;
            body.isKinematic = false;
            Undo.DestroyObjectImmediate(original);
        }
        GameObject marker = new GameObject("Variedad aplicada");
        SceneManager.MoveGameObjectToScene(marker, scene);
        marker.transform.SetParent(container.transform, false);
        Undo.RegisterCreatedObjectUndo(marker, "Marcar cambio aplicado");
        Undo.CollapseUndoOperations(group);
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("Obstaculos adicionales cambiados por conos, cajas y carretes con fisica. Guarda con Ctrl+S.");
    }
}
