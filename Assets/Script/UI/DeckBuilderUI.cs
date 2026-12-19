using UnityEngine;
using UnityEngine.UI;

public class DeckBuilderUI : MonoBehaviour
{
    [Header("Botones de Facción")]
    public Button redButton;
    public Button blueButton;
    public Button whiteButton;
    public Button greenButton;

    [Header("Texto de Estado")]
    public Text statusText;

    private void Start()
    {
        if (redButton != null) redButton.onClick.AddListener(() => SelectFaction(Faction.Red_Ash));
        if (blueButton != null) blueButton.onClick.AddListener(() => SelectFaction(Faction.Blue_Ethereal));
        if (whiteButton != null) whiteButton.onClick.AddListener(() => SelectFaction(Faction.White_Order));
        if (greenButton != null) greenButton.onClick.AddListener(() => SelectFaction(Faction.Green_Weavers));
    }

    private void SelectFaction(Faction faction)
    {
        if (statusText != null) statusText.text = $"Facción seleccionada: {faction}";
        Debug.Log($"[DeckBuilder] Facción seleccionada: {faction}");

        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartNewGameWithFaction(faction);
        }

        gameObject.SetActive(false);
        
        if (FactionThemeManager.Instance != null)
    FactionThemeManager.Instance.ApplyTheme(faction);
    }
}