using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

public class AssignArtworksEditor : EditorWindow
{
    [MenuItem("Tools/KAI/Assign Red_Ash Artworks")]
    public static void AssignRedAshArtworks()
    {
        string artFolder = "Assets/Art/UI/Cards/Art/Red_Ash";
        CardArtDatabase db = AssetDatabase.LoadAssetAtPath<CardArtDatabase>("Assets/Data/CardArtDatabase.asset");
        if (db == null)
        {
            Debug.LogError("[AssignArtworks] No se encontró CardArtDatabase.asset en Assets/Data/.");
            return;
        }

        // Generar las 40 cartas de Red_Ash en el mismo orden que la lista
        CardLibrary library = ScriptableObject.CreateInstance<CardLibrary>();
        List<CardData> redCards = library.CreateRedAshCards();

        if (redCards.Count != 40)
        {
            Debug.LogError($"[AssignArtworks] Se esperaban 40 cartas, pero CreateRedAshCards() devolvió {redCards.Count}.");
            return;
        }

        db.entries.Clear();

        int assigned = 0;
        int missing = 0;

        for (int i = 0; i < redCards.Count; i++)
        {
            // Nombre esperado: card_red_001_art.jpeg, card_red_002_art.jpeg, ...
            string indexStr = (i + 1).ToString("D3"); // 001, 002, ...
            string expectedName = $"card_red_{indexStr}_art.jpeg";
            string fullPath = artFolder + "/" + expectedName;

            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(fullPath);
            if (sprite != null)
            {
                db.entries.Add(new CardArtDatabase.Entry
                {
                    cardName = redCards[i].cardName,
                    artwork = sprite
                });
                assigned++;
                Debug.Log($"[AssignArtworks] Asignado arte a '{redCards[i].cardName}' desde {expectedName}");
            }
            else
            {
                missing++;
                Debug.LogWarning($"[AssignArtworks] No se encontró arte para '{redCards[i].cardName}' en {fullPath}");
            }
        }

        EditorUtility.SetDirty(db);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"[AssignArtworks] Proceso completado: {assigned} asignados, {missing} faltantes.");
    }
}