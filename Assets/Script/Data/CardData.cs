using UnityEngine;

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

    [Header("Presentación")]
    [TextArea(2, 4)] public string description;
    public Sprite artSprite;

    [Header("Arte")]
    public Sprite artwork;

    [Header("Efectos Especiales")]
    public bool hasBlast = false;
    public bool hasGuard = false;
    public bool isFast = false;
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