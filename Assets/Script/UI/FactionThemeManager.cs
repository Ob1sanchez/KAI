using UnityEngine;
using UnityEngine.UI;

public class FactionThemeManager : MonoBehaviour
{
    public static FactionThemeManager Instance { get; private set; }

    [Header("Fondos por Facción")]
    public Image backgroundImage;
    public Sprite bgRed;
    public Sprite bgBlue;
    public Sprite bgWhite;
    public Sprite bgGreen;

    [Header("Núcleo")]
    public CoreRadialUI coreRadialUI;
    public Color coreRed = new Color(0.8f, 0.2f, 0.2f);
    public Color coreBlue = new Color(0.3f, 0.7f, 1f);
    public Color coreWhite = new Color(0.9f, 0.9f, 0.9f);
    public Color coreGreen = new Color(0.2f, 0.8f, 0.4f);

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    public void ApplyTheme(Faction faction)
    {
        if (backgroundImage != null)
        {
            switch (faction)
            {
                case Faction.Red_Ash:       backgroundImage.sprite = bgRed; break;
                case Faction.Blue_Ethereal: backgroundImage.sprite = bgBlue; break;
                case Faction.White_Order:   backgroundImage.sprite = bgWhite; break;
                case Faction.Green_Weavers: backgroundImage.sprite = bgGreen; break;
            }
        }

        if (coreRadialUI != null)
        {
            switch (faction)
            {
                case Faction.Red_Ash:       coreRadialUI.colorAnillo = coreRed; break;
                case Faction.Blue_Ethereal: coreRadialUI.colorAnillo = coreBlue; break;
                case Faction.White_Order:   coreRadialUI.colorAnillo = coreWhite; break;
                case Faction.Green_Weavers: coreRadialUI.colorAnillo = coreGreen; break;
            }
            coreRadialUI.SendMessage("UpdateRadial", GameManager.Instance.CoreEnergy, SendMessageOptions.DontRequireReceiver);
        }
    }
}