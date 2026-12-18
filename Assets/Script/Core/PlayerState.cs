using System.Collections.Generic;
using UnityEngine;

public class PlayerState
{
    public int PlayerID { get; private set; }
    public int Health { get; set; } = 30;
    public int MaxMana { get; set; } = 1;
    public int CurrentMana { get; set; } = 1;
    
    // --- NUEVO: Límite de unidad por jugador ---
    public bool HasPlayedUnitThisTurn { get; set; } = false;

    public List<CardData> Deck { get; private set; } = new List<CardData>();
    public List<CardInstance> Hand { get; private set; } = new List<CardInstance>();
    public List<CardInstance> Board { get; private set; } = new List<CardInstance>();

    public PlayerState(int id) { PlayerID = id; }

    public void RefillMana()
    {
        if (MaxMana < 10) MaxMana++;
        CurrentMana = MaxMana;
    }
    public bool HasGuardUnitOnBoard()
    {
        return Board.Exists(c => c.Data.hasGuard && c.CurrentHealth > 0);
    }
}