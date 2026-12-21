using UnityEngine;
using UnityEditor;
using System.IO;

public class CreateArtFolders : EditorWindow
{
    [MenuItem("Tools/KAI/Create Art Folder Structure")]
    public static void CreateStructure()
    {
        string basePath = "Assets/Art/UI";

        string[] folders =
        {
            "Global",
            "MenuPrincipal",
            "FactionSelection",
            "DeckBuilder",
            "Mulligan",
            "Partida",
            "Resultado",
            "Pausa",
            "Ajustes",
            "Cards",
            "Cards/Frames",
            "Cards/Icons",
            "Cards/Backs",
            "Cards/Art",
            "Cards/Art/Red_Ash",
            "Cards/Art/Blue_Ethereal",
            "Cards/Art/White_Order",
            "Cards/Art/Green_Weavers",
            "FX"
        };

        // Crear la carpeta base si no existe
        if (!AssetDatabase.IsValidFolder(basePath))
        {
            string parent = "Assets/Art";
            if (!AssetDatabase.IsValidFolder(parent))
                AssetDatabase.CreateFolder("Assets", "Art");

            AssetDatabase.CreateFolder(parent, "UI");
        }

        foreach (string folder in folders)
        {
            string fullPath = basePath + "/" + folder;
            if (!AssetDatabase.IsValidFolder(fullPath))
            {
                string[] parts = folder.Split('/');
                string current = basePath;

                foreach (string part in parts)
                {
                    string next = current + "/" + part;
                    if (!AssetDatabase.IsValidFolder(next))
                    {
                        AssetDatabase.CreateFolder(current, part);
                    }
                    current = next;
                }

                Debug.Log($"[CreateArtFolders] Carpeta creada: {fullPath}");
            }
        }

        AssetDatabase.Refresh();
        Debug.Log("[CreateArtFolders] Estructura de carpetas de arte creada correctamente.");
    }
}