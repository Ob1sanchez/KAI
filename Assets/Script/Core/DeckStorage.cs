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
    private static string FilePath => Path.Combine(Application.persistentDataPath, "deck.json");

    public static void SaveDeck(Faction faction, List<CardData> deck)
    {
        DeckData data = new DeckData();
        data.faction = faction.ToString();
        data.cardNames = new List<string>();
        foreach (var card in deck)
            data.cardNames.Add(card.cardName);

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(FilePath, json);
        Debug.Log($"[DeckStorage] Mazo guardado en {FilePath}");
    }

    public static List<CardData> LoadDeck(CardLibrary library, out Faction faction)
    {
        faction = Faction.Red_Ash;
        if (!File.Exists(FilePath))
        {
            Debug.Log("[DeckStorage] No hay mazo guardado.");
            return null;
        }

        string json = File.ReadAllText(FilePath);
        DeckData data = JsonUtility.FromJson<DeckData>(json);

        if (data == null || data.cardNames == null) return null;

        if (System.Enum.TryParse(data.faction, out Faction parsedFaction))
            faction = parsedFaction;

        // Reconstruir el mazo desde los nombres
        List<CardData> allCards = library.CreateRedAshCards(); // Por ahora solo Red_Ash
        List<CardData> deck = new List<CardData>();

        foreach (string name in data.cardNames)
        {
            CardData found = allCards.Find(c => c.cardName == name);
            if (found != null) deck.Add(found);
        }

        Debug.Log($"[DeckStorage] Mazo cargado: {deck.Count} cartas, facción {faction}");
        return deck;
    }

    public static void DeleteDeck()
    {
        if (File.Exists(FilePath))
        {
            File.Delete(FilePath);
            Debug.Log("[DeckStorage] Mazo eliminado.");
        }
    }
}