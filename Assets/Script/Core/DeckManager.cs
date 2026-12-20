using System.Collections.Generic;
using UnityEngine;

public class DeckManager : MonoBehaviour
{
    public const int DECK_SIZE = 40;
    public const int MAX_COPIES_PER_CARD = 3;

    /// <summary>
    /// Valida si un mazo cumple las reglas del GDD.
    /// Devuelve true si es válido, y un mensaje de error si no.
    /// </summary>
    public static bool ValidateDeck(List<CardData> deck, Faction faction, out string errorMessage)
    {
        errorMessage = "";

        if (deck == null || deck.Count != DECK_SIZE)
        {
            errorMessage = $"El mazo debe tener exactamente {DECK_SIZE} cartas. Actual: {deck?.Count ?? 0}.";
            return false;
        }

        // Contar copias por carta
        Dictionary<CardData, int> counts = new Dictionary<CardData, int>();
        foreach (var card in deck)
        {
            if (card == null)
            {
                errorMessage = "El mazo contiene una carta nula.";
                return false;
            }

            if (!counts.ContainsKey(card))
                counts[card] = 0;
            counts[card]++;

            // Validar facción (facción elegida + neutrales)
            if (card.faction != faction && card.faction != Faction.None)
            {
                errorMessage = $"La carta '{card.cardName}' es de facción {card.faction}, no permitida para {faction}.";
                return false;
            }
        }

        // Validar máximo de copias
        foreach (var kvp in counts)
        {
            if (kvp.Value > MAX_COPIES_PER_CARD)
            {
                errorMessage = $"La carta '{kvp.Key.cardName}' tiene {kvp.Value} copias. Máximo permitido: {MAX_COPIES_PER_CARD}.";
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Cuenta cuántas copias de una carta hay en el mazo.
    /// </summary>
    public static int CountCopies(List<CardData> deck, CardData card)
    {
        int count = 0;
        foreach (var c in deck)
            if (c == card) count++;
        return count;
    }

    /// <summary>
    /// Añade una carta al mazo si cumple las reglas.
    /// </summary>
    public static bool TryAddCard(List<CardData> deck, CardData card, Faction faction)
    {
        if (card == null) return false;
        if (deck.Count >= DECK_SIZE) return false;
        if (card.faction != faction && card.faction != Faction.None) return false;
        if (CountCopies(deck, card) >= MAX_COPIES_PER_CARD) return false;

        deck.Add(card);
        return true;
    }

    /// <summary>
    /// Quita una carta del mazo si existe.
    /// </summary>
    public static bool RemoveCard(List<CardData> deck, CardData card)
    {
        return deck.Remove(card);
    }

    /// <summary>
    /// Genera un mazo aleatorio válido de una facción (para el Bot).
    /// </summary>
    public static List<CardData> GenerateRandomDeck(List<CardData> pool, Faction faction, int size = DECK_SIZE)
    {
        List<CardData> deck = new List<CardData>();
        List<CardData> validCards = pool.FindAll(c => c.faction == faction || c.faction == Faction.None);

        if (validCards.Count == 0) return deck;

        // Primero, intentar añadir hasta 3 copias de cada carta (hasta completar 40)
        while (deck.Count < size)
        {
            // Buscar una carta que aún no tenga el máximo de copias
            CardData candidate = null;
            foreach (var c in validCards)
            {
                if (CountCopies(deck, c) < MAX_COPIES_PER_CARD)
                {
                    candidate = c;
                    break;
                }
            }

            if (candidate == null) break; // Todas las cartas al máximo

            deck.Add(candidate);
        }

        // Barajar
        for (int i = deck.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            CardData temp = deck[i];
            deck[i] = deck[j];
            deck[j] = temp;
        }

        return deck;
    }
}