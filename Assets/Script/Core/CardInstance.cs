using System.Collections.Generic;
using UnityEngine;

public class CardInstance
{
    public CardData Data { get; private set; }
    public int CurrentHealth { get; private set; }
    public int CurrentAttack { get; private set; }
    public bool IsTapped { get; set; }

    // --- NUEVO: Buffs/debuffs temporales ---
    private int tempAtkBonus = 0;
    private int tempHealthBonus = 0;

    // --- NUEVO: Artefacto equipado ---
    public CardInstance EquippedArtifact { get; private set; }

    // --- NUEVO: Modificadores permanentes ---
    private int permanentAtkBonus = 0;
    private int permanentHealthBonus = 0;

    public CardInstance(CardData data)
    {
        Data = data;
        CurrentHealth = data.health;
        CurrentAttack = data.attack;
        IsTapped = false;
    }

    public void TakeDamage(int amount)
    {
        CurrentHealth -= amount;
        if (CurrentHealth < 0) CurrentHealth = 0;
    }

    public void Heal(int amount)
    {
        int max = Data.health + permanentHealthBonus;
        CurrentHealth = Mathf.Min(CurrentHealth + amount, max);
    }

    // --- NUEVO: Buffs temporales ---
    public void AddTempAtk(int amount) => tempAtkBonus += amount;
    public void AddTempHealth(int amount) => tempHealthBonus += amount;

    public void ClearTempBuffs()
    {
        tempAtkBonus = 0;
        tempHealthBonus = 0;
    }

    // --- NUEVO: Buffs permanentes ---
    public void AddPermanentAtk(int amount)
    {
        permanentAtkBonus += amount;
        CurrentAttack += amount;
    }

    public void AddPermanentHealth(int amount)
    {
        permanentHealthBonus += amount;
        CurrentHealth += amount;
    }

    public int GetAttack() => CurrentAttack + tempAtkBonus;
    public int GetMaxHealth() => Data.health + permanentHealthBonus + tempHealthBonus;

    // --- NUEVO: Equipar artefacto ---
    public void EquipArtifact(CardInstance artifact)
    {
        if (EquippedArtifact != null) UnequipArtifact();
        EquippedArtifact = artifact;
        AddPermanentAtk(artifact.Data.bonusAtk);
        AddPermanentHealth(artifact.Data.bonusHealth);
        if (artifact.Data.preventsDefend) { /* marcar que no puede defender */ }
    }

    public void UnequipArtifact()
    {
        if (EquippedArtifact == null) return;
        AddPermanentAtk(-EquippedArtifact.Data.bonusAtk);
        AddPermanentHealth(-EquippedArtifact.Data.bonusHealth);
        EquippedArtifact = null;
    }
}