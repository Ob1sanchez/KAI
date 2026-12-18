using UnityEngine;
using UnityEngine.UI;

public class UIBackgroundTheme : MonoBehaviour
{
    [Header("Fondos")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image playerPortrait;
    [SerializeField] private Image rivalPortrait;

    [Header("Sprites por facción (asignar en Inspector)")]
    public Sprite backgroundRed;
    public Sprite backgroundBlue;
    public Sprite backgroundWhite;
    public Sprite backgroundGreen;

    public void SetFaction(Faction faction)
    {
        if (backgroundImage == null) return;
        switch (faction)
        {
            case Faction.Red_Ash:       backgroundImage.sprite = backgroundRed; break;
            case Faction.Blue_Ethereal: backgroundImage.sprite = backgroundBlue; break;
            case Faction.White_Order:   backgroundImage.sprite = backgroundWhite; break;
            case Faction.Green_Weavers: backgroundImage.sprite = backgroundGreen; break;
        }
    }
}