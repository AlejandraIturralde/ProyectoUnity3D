using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class InstallFallingObstacles
{
    static InstallFallingObstacles() { EditorApplication.delayCall += Install; }

    [MenuItem("Practica/Activar rocas del cielo")]
    public static void Install()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        Scene scene = SceneManager.GetSceneByPath("Assets/Scenes/Prototype 1.unity");
        if (!scene.IsValid() || !scene.isLoaded) return;
        PlayerController player = null;
        FallingObstacles existing = null;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (existing == null) existing = root.GetComponentInChildren<FallingObstacles>(true);
            if (player == null) player = root.GetComponentInChildren<PlayerController>();
        }
        if (player == null) { Debug.LogWarning("Abre la escena con el carrito y usa Practica > Activar barriles del cielo."); return; }
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Course Library/Obstacles/SM_Rock_Boulder_01.prefab");
        if (prefab == null) return;
        if (existing != null)
        {
            if (existing.obstaclePrefab == prefab && existing.vehicle == player.transform) return;
            Undo.RecordObject(existing, "Cambiar barriles por rocas");
            existing.obstaclePrefab = prefab;
            existing.vehicle = player.transform;
            Undo.RecordObject(existing.gameObject, "Renombrar generador");
            existing.gameObject.name = "Generador de rocas del cielo";
            EditorUtility.SetDirty(existing);
            EditorSceneManager.MarkSceneDirty(scene);
            return;
        }
        GameObject generator = new GameObject("Generador de rocas del cielo");
        SceneManager.MoveGameObjectToScene(generator, scene);
        Undo.RegisterCreatedObjectUndo(generator, "Agregar barriles del cielo");
        FallingObstacles component = Undo.AddComponent<FallingObstacles>(generator);
        component.vehicle = player.transform;
        component.obstaclePrefab = prefab;
        EditorUtility.SetDirty(component);
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("Barriles del cielo configurados. Guarda con Ctrl+S y presiona Play.");
    }
}
