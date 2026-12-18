using UnityEngine;
using UnityEditor;

public static class CreateCubeEditor
{
    [MenuItem("Tools/Crear Cubo con Rigidbody")]
    [MenuItem("GameObject/3D Object/Cubo con Rigidbody (Origen)", false, 0)]
    public static void SpawnCube()
    {
        // 1. Crear cubo primitivo
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "Cube";

        // 2. Posicionar en el origen (0, 0, 0)
        cube.transform.position = Vector3.zero;

        // 3. Añadir componente Rigidbody
        if (!cube.GetComponent<Rigidbody>())
        {
            cube.AddComponent<Rigidbody>();
        }

        // Registrar en el historial de Deshacer (Undo) de Unity y seleccionarlo
        Undo.RegisterCreatedObjectUndo(cube, "Crear Cubo con Rigidbody");
        Selection.activeGameObject = cube;

        Debug.Log("[CreateCubeEditor] Cubo creado con éxito en (0, 0, 0) con Rigidbody.");
    }

    [InitializeOnLoadMethod]
    private static void AutoSpawnOnLoad()
    {
        EditorApplication.delayCall += () =>
        {
            const string sessionKey = "CubeAlreadySpawned_v1";
            if (!SessionState.GetBool(sessionKey, false))
            {
                SessionState.SetBool(sessionKey, true);
                SpawnCube();
            }
        };
    }
}
