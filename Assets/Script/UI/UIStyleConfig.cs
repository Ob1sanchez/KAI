using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "UIStyleConfig", menuName = "KAI/UI Style Config")]
public class UIStyleConfig : ScriptableObject
{
    [Header("Global — Botones")]
    public Sprite buttonPrimaryNormal;
    public Sprite buttonPrimaryHover;
    public Sprite buttonPrimaryPressed;
    public Sprite buttonPrimaryDisabled;
    public Sprite buttonSecondaryNormal;
    public Sprite buttonSecondaryHover;
    public Sprite buttonSecondaryPressed;
    public Sprite buttonSecondaryDisabled;

    [Header("Global — Marcos y fondos")]
    public Sprite framePanel;
    public Sprite frameHeader;
    public Sprite frameButtonOrnament;
    public Sprite checkboxOn;
    public Sprite checkboxOff;

    [Header("Global — Barras y sliders")]
    public Sprite barBg;
    public Sprite barFill;
    public Sprite sliderBg;
    public Sprite sliderFill;
    public Sprite sliderHandle;

    [Header("Global — Iconos")]
    public Sprite iconMana;
    public Sprite iconCore;
    public Sprite iconDeck;
    public Sprite iconGraveyard;
    public Sprite iconPause;
    public Sprite iconAttack;
    public Sprite iconHealth;
    public Sprite iconCost;

    [Header("Fondos de panel")]
    public Sprite bgMenu;
    public Sprite bgFactionSelection;
    public Sprite bgDeckBuilder;
    public Sprite bgMulligan;
    public Sprite bgBoard;
    public Sprite bgResult;
    public Sprite bgPause;
    public Sprite bgSettings;

    [Header("Facciones — Fondos de arena")]
    public Sprite bgArenaRed;
    public Sprite bgArenaWhite;
    public Sprite bgArenaBlue;
    public Sprite bgArenaGreen;

    [Header("Facciones — Tarjetas de selección")]
    public Sprite factionCardRed;
    public Sprite factionCardWhite;
    public Sprite factionCardBlue;
    public Sprite factionCardGreen;
    public Sprite factionCardSelectedGlow;

    [Header("Facciones — Arte interior")]
    public Sprite factionArtRed;
    public Sprite factionArtWhite;
    public Sprite factionArtBlue;
    public Sprite factionArtGreen;

    [Header("Facciones — Iconos")]
    public Sprite factionIconRed;
    public Sprite factionIconWhite;
    public Sprite factionIconBlue;
    public Sprite factionIconGreen;

    [Header("Cartas — Coste")]
    public Sprite cardCostBg;

    [Header("Cartas — Marcos por tipo")]
    public Sprite cardFrameBase;
    public Sprite cardFrameUnit;
    public Sprite cardFrameSpell;
    public Sprite cardFrameArtifact;
    public Sprite cardFrameEquipment;
    public Sprite cardFramePassive;

    [Header("Cartas — Dorsos por facción")]
    public Sprite cardBackRed;
    public Sprite cardBackWhite;
    public Sprite cardBackBlue;
    public Sprite cardBackGreen;

    [Header("Cartas — Retratos")]
    public Sprite portraitPlayer;
    public Sprite portraitRival;

    [Header("Núcleo — Anillo radial")]
    public Sprite coreRingBase;
    public Sprite coreRingMask;

    [Header("Mulligan")]
    public Sprite mulliganCardFrame;
    public Sprite mulliganCardGlowChange;
    public Sprite mulliganBtnKeep;
    public Sprite mulliganBtnChange;

    [Header("Colores de facción (fallback)")]
    public Color colorRed = new Color(0.6f, 0.1f, 0.05f);
    public Color colorWhite = new Color(0.75f, 0.65f, 0.35f);
    public Color colorBlue = new Color(0.1f, 0.35f, 0.65f);
    public Color colorGreen = new Color(0.1f, 0.55f, 0.45f);

    [Header("Fuente (opcional)")]
    public Font defaultFont;

    [Header("Cartas — Stats")]
    public Sprite cardAttackBadge;
    public Sprite cardHealthBadge;

    [Header("Cartas — Fondo")]
    public Sprite cardBg;

    private Dictionary<string, Sprite> _cache;

    private void BuildCache()
    {
        _cache = new Dictionary<string, Sprite>();
        foreach (var f in typeof(UIStyleConfig).GetFields())
        {
            if (f.FieldType == typeof(Sprite))
                _cache[f.Name] = (Sprite)f.GetValue(this);
        }
    }

    public Sprite GetSprite(string fieldName)
    {
        if (_cache == null) BuildCache();
        return _cache.TryGetValue(fieldName, out var s) ? s : null;
    }

    public Sprite GetFactionCard(Faction f)
    {
        switch (f)
        {
            case Faction.Red_Ash: return factionCardRed;
            case Faction.White_Order: return factionCardWhite;
            case Faction.Blue_Ethereal: return factionCardBlue;
            case Faction.Green_Weavers: return factionCardGreen;
            default: return factionCardRed;
        }
    }

    public Sprite GetFactionBg(Faction f)
    {
        switch (f)
        {
            case Faction.Red_Ash: return bgArenaRed;
            case Faction.White_Order: return bgArenaWhite;
            case Faction.Blue_Ethereal: return bgArenaBlue;
            case Faction.Green_Weavers: return bgArenaGreen;
            default: return bgArenaRed;
        }
    }

    public Sprite GetFactionIcon(Faction f)
    {
        switch (f)
        {
            case Faction.Red_Ash: return factionIconRed;
            case Faction.White_Order: return factionIconWhite;
            case Faction.Blue_Ethereal: return factionIconBlue;
            case Faction.Green_Weavers: return factionIconGreen;
            default: return factionIconRed;
        }
    }

    public Sprite GetFactionArt(Faction f)
    {
        switch (f)
        {
            case Faction.Red_Ash: return factionArtRed;
            case Faction.White_Order: return factionArtWhite;
            case Faction.Blue_Ethereal: return factionArtBlue;
            case Faction.Green_Weavers: return factionArtGreen;
            default: return factionArtRed;
        }
    }

    public Sprite GetCardBack(Faction f)
    {
        switch (f)
        {
            case Faction.Red_Ash: return cardBackRed;
            case Faction.White_Order: return cardBackWhite;
            case Faction.Blue_Ethereal: return cardBackBlue;
            case Faction.Green_Weavers: return cardBackGreen;
            default: return cardBackRed;
        }
    }

    public Color GetFactionColor(Faction f)
    {
        switch (f)
        {
            case Faction.Red_Ash: return colorRed;
            case Faction.White_Order: return colorWhite;
            case Faction.Blue_Ethereal: return colorBlue;
            case Faction.Green_Weavers: return colorGreen;
            default: return colorRed;
        }
    }
}