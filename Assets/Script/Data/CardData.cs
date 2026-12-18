using UnityEngine;

public enum CardType { Unit, Spell, Artifact }
public enum Faction { None, Red_Ash, Blue_Ethereal, White_Order, Green_Weavers }
public enum Keyword { None, Guard, Blast } // Blast = Ráfaga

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
    //Efectos
    [Header("Efectos Especiales")]
public bool hasBlast = false;        // Ráfaga: ataca el turno que entra
public bool hasGuard = false;        // Guardia: obliga a atacarla primero
public bool isSpellDamage = false;   // Hechizo de daño directo
public int spellDamage = 0;          // Cantidad de daño del hechizo
public bool isSpellHeal = false;     // Hechizo de curación
public int spellHeal = 0;            // Cantidad de curación
public bool isSpellBuff = false;     // Hechizo de buff de ataque
public int spellBuffAtk = 0;         // Cuánto ATK añade
public bool isSpellRamp = false;     // Aumenta maná máximo
}