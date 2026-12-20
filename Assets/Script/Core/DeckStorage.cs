using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class DeckData
{
    public string faction;
    public List<string> cardNames;
}

public static class DeckStorage
{
    private static string FilePath(Faction faction) =>
        Path.Combine(Application.persistentDataPath, $"deck_{faction}.json");

    // --- Guardar mazo de una facción ---
    public static void SaveDeck(Faction faction, List<CardData> deck)
    {
        DeckData data = new DeckData();
        data.faction = faction.ToString();
        data.cardNames = new List<string>();

        foreach (var card in deck)
            data.cardNames.Add(card.cardName);

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(FilePath(faction), json);
        Debug.Log($"[DeckStorage] Mazo guardado en {FilePath(faction)} ({deck.Count} cartas)");
    }

    // --- Cargar mazo de una facción específica ---
    public static List<CardData> LoadDeckForFaction(CardLibrary library, Faction faction, out Faction savedFaction)
    {
        savedFaction = faction;
        string path = FilePath(faction);

        if (!File.Exists(path))
        {
            Debug.Log($"[DeckStorage] No hay mazo guardado para {faction}.");
            return null;
        }

        string json = File.ReadAllText(path);
        DeckData data = JsonUtility.FromJson<DeckData>(json);

        if (data == null || data.cardNames == null) return null;

        if (System.Enum.TryParse(data.faction, out Faction parsed))
            savedFaction = parsed;

        List<CardData> allCards = library.CreateCardsForFaction(faction);
        List<CardData> deck = new List<CardData>();

        foreach (string name in data.cardNames)
        {
            CardData found = allCards.Find(c => c.cardName == name);
            if (found != null) deck.Add(found);
        }

        Debug.Log($"[DeckStorage] Mazo cargado para {faction}: {deck.Count} cartas");
        return deck;
    }

    // --- Compatibilidad: cargar el último mazo guardado (busca cualquier facción) ---
    public static List<CardData> LoadDeck(CardLibrary library, out Faction faction)
    {
        faction = Faction.Red_Ash;

        // Buscar en orden de facciones
        Faction[] allFactions = { Faction.Red_Ash, Faction.Blue_Ethereal, Faction.White_Order, Faction.Green_Weavers };
        foreach (var f in allFactions)
        {
            string path = FilePath(f);
            if (File.Exists(path))
            {
                faction = f;
                return LoadDeckForFaction(library, f, out _);
            }
        }

        Debug.Log("[DeckStorage] No hay ningún mazo guardado.");
        return null;
    }

    // --- Borrar mazo de una facción ---
    public static void DeleteDeck(Faction faction)
    {
        string path = FilePath(faction);
        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log($"[DeckStorage] Mazo de {faction} eliminado.");
        }
    }
}