using UnityEngine;

public enum CardType { Unit, Spell, Artifact }
public enum Faction { None, Red_Ash, Blue_Ethereal, White_Order, Green_Weavers }
public enum Keyword { None, Guard, Blast, Fast } // Fast = Rápido

[CreateAssetMenu(fileName = "NewCard", menuName = "KAI/Card Data")]
public class CardData : ScriptableObject
{
    [Header("Identidad")]
    public string cardName;
    [TextArea] public string flavorText;
    public Faction faction;
    public CardType cardType;
    
    [Header("Coste y Atributos")]
    public int manaCost;
    public int attack;
    public int health;
    
    [Header("Mecánicas")]
    public Keyword keyword;
    [TextArea] public string effectDescription;

    [Header("Efectos Especiales")]
    public bool hasBlast = false;
    public bool hasGuard = false;
    public bool isFast = false;          // <-- NUEVO: Rápido
    public bool isSpellDamage = false;
    public int spellDamage = 0;
    public bool isSpellHeal = false;
    public int spellHeal = 0;
    public bool isSpellBuff = false;
    public int spellBuffAtk = 0;
    public bool isSpellRamp = false;

    [Header("Artefacto")]
    public bool isEquipment = false;
    public bool isPassive = false;
    public int bonusAtk = 0;
    public int bonusHealth = 0;
    public bool preventsDefend = false;
}