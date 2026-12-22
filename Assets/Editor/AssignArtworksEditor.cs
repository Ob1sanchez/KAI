using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

public class AssignArtworksEditor : EditorWindow
{
    // ================= RED ASH =================
    [MenuItem("Tools/KAI/Assign Red_Ash Artworks")]
    public static void AssignRedAshArtworks()
    {
        AssignArtworksForFaction(
            "Assets/Art/UI/Cards/Art/Red_Ash",
            "card_red_",
            Faction.Red_Ash,
            "Red_Ash"
        );
    }

    // ================= BLUE ETHEREAL =================
    [MenuItem("Tools/KAI/Assign Blue_Ethereal Artworks")]
    public static void AssignBlueEtherealArtworks()
    {
        AssignArtworksForFaction(
            "Assets/Art/UI/Cards/Art/Blue_Ethereal",
            "card_blue_",
            Faction.Blue_Ethereal,
            "Blue_Ethereal"
        );
    }

    // ================= WHITE ORDER =================
    [MenuItem("Tools/KAI/Assign White_Order Artworks")]
    public static void AssignWhiteOrderArtworks()
    {
        AssignArtworksForFaction(
            "Assets/Art/UI/Cards/Art/White_Order",
            "card_white_",
            Faction.White_Order,
            "White_Order"
        );
    }

    // ================= GREEN WEAVERS =================
    [MenuItem("Tools/KAI/Assign Green_Weavers Artworks")]
    public static void AssignGreenWeaversArtworks()
    {
        AssignArtworksForFaction(
            "Assets/Art/UI/Cards/Art/Green_Weavers",
            "card_green_",
            Faction.Green_Weavers,
            "Green_Weavers"
        );
    }

    // ================= CORE =================
    private static void AssignArtworksForFaction(string artFolder, string prefix, Faction faction, string factionName)
    {
        CardArtDatabase db = AssetDatabase.LoadAssetAtPath<CardArtDatabase>("Assets/Data/CardArtDatabase.asset");
        if (db == null)
        {
            Debug.LogError("[AssignArtworks] No se encontró CardArtDatabase.asset en Assets/Data/.");
            return;
        }

        CardLibrary library = ScriptableObject.CreateInstance<CardLibrary>();
        List<CardData> cards = library.CreateCardsForFaction(faction);

        if (cards.Count != 40)
        {
            Debug.LogError($"[AssignArtworks] Se esperaban 40 cartas para {factionName}, pero CreateCardsForFaction devolvió {cards.Count}.");
            return;
        }

        // Eliminar entradas existentes de esta facción (por si re-ejecutas)
        db.entries.RemoveAll(e => e.cardName != null && cards.Exists(c => c.cardName == e.cardName));

        int assigned = 0;
        int missing = 0;

        for (int i = 0; i < cards.Count; i++)
        {
            string indexStr = (i + 1).ToString("D3");
            string expectedName = $"{prefix}{indexStr}_art.jpeg";
            string fullPath = artFolder + "/" + expectedName;

            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(fullPath);
            if (sprite != null)
            {
                db.entries.Add(new CardArtDatabase.Entry
                {
                    cardName = cards[i].cardName,
                    artwork = sprite
                });
                assigned++;
                Debug.Log($"[AssignArtworks] {factionName} - Asignado '{cards[i].cardName}' desde {expectedName}");
            }
            else
            {
                missing++;
                Debug.LogWarning($"[AssignArtworks] {factionName} - No se encontró '{cards[i].cardName}' en {fullPath}");
            }
        }

        EditorUtility.SetDirty(db);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"[AssignArtworks] {factionName} completado: {assigned} asignados, {missing} faltantes. Total en DB: {db.entries.Count}");
    }
}