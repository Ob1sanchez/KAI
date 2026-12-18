using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "CardLibrary", menuName = "KAI/Card Library")]
public class CardLibrary : ScriptableObject
{
    public List<CardData> allCards = new List<CardData>();

    public List<CardData> GetRandomDeckOfFaction(Faction faction, int size)
    {
        List<CardData> factionCards = allCards.FindAll(c => c.faction == faction || c.faction == Faction.None);
        List<CardData> deck = new List<CardData>();
        
        while (deck.Count < size && factionCards.Count > 0)
        {
            deck.Add(factionCards[Random.Range(0, factionCards.Count)]);
        }
        return deck;
    }

    public List<CardData> CreateTestCards()
    {
        List<CardData> cards = new List<CardData>();

        // 🔴 Los Hijos de la Ceniza (Rojo - Agresión)
        cards.Add(CreateCard("Duelista Implacable", Faction.Red_Ash, CardType.Unit, 1, 3, 2, false, false, 0, 0, 0, "Si ataca sola, gana +1 ATK hasta el final del turno."));
        cards.Add(CreateCard("Carga Brutal", Faction.Red_Ash, CardType.Spell, 2, 0, 0, false, false, 0, 0, 0, "Una unidad aliada gana +2 ATK y ataca de nuevo este turno."));

        // 🔵 El Cónclave Etéreo (Azul - Control)
        cards.Add(CreateCard("Chispa Arcana", Faction.Blue_Ethereal, CardType.Spell, 1, 0, 0, false, false, 2, 0, 0, "2 de daño a una unidad o al Portador rival."));
        cards.Add(CreateCard("Espectro Etéreo", Faction.Blue_Ethereal, CardType.Unit, 2, 2, 4, false, false, 0, 0, 0, "Al entrar al campo, gira (aturde) una unidad enemiga."));

        // ⚪ La Orden del Borde (Blanco - Defensa)
        cards.Add(CreateCard("Defensor del Borde", Faction.White_Order, CardType.Unit, 3, 3, 5, false, true, 0, 0, 0, "Guardia (las unidades enemigas deben atacarlo primero)."));
        cards.Add(CreateCard("Bendición del Bastión", Faction.White_Order, CardType.Spell, 1, 0, 0, false, false, 0, 3, 0, "Una unidad aliada gana +0/+3 hasta el final del turno."));

        // 🟢 Los Tejedores del Flujo (Verde - Rampa)
        cards.Add(CreateCard("Artífice del Cobre", Faction.Green_Weavers, CardType.Unit, 2, 1, 3, false, false, 0, 0, 0, "Al entrar, gana 1 de maná extra este turno."));
        cards.Add(CreateCard("Protocolo de Arranque", Faction.Green_Weavers, CardType.Spell, 1, 0, 0, false, false, 0, 0, 1, "Aumenta tu máximo de maná en 1 permanentemente (hasta un límite de 10)."));

        return cards;
    }

    private CardData CreateCard(string name, Faction faction, CardType type, int cost, int atk, int hp, bool blast, bool guard, int spellDmg, int spellHeal, int spellRamp, string effect)
    {
        CardData card = ScriptableObject.CreateInstance<CardData>();
        card.cardName = name;
        card.faction = faction;
        card.cardType = type;
        card.manaCost = cost;
        card.attack = atk;
        card.health = hp;
        card.hasBlast = blast;
        card.hasGuard = guard;
        card.isSpellDamage = spellDmg > 0;
        card.spellDamage = spellDmg;
        card.isSpellHeal = spellHeal > 0;
        card.spellHeal = spellHeal;
        card.isSpellRamp = spellRamp > 0;
        card.effectDescription = effect;
        return card;
    }
}