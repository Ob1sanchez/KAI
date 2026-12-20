using UnityEngine;
using UnityEngine.UI;

public class FactionSelectionUI : MonoBehaviour
{
    [Header("Paneles")]
    public GameObject factionSelectionPanel;
    public GameObject deckBuilderPanel;
    public GameObject helpPanel;

    [Header("Botones de Facción")]
    public Button redButton;
    public Button blueButton;
    public Button whiteButton;
    public Button greenButton;

    [Header("Botones de Acción")]
    public Button confirmButton;
    public Button backButton;
    public Button createDeckButton;
    public Button helpButton;

    private Faction selectedFaction = Faction.Red_Ash;

    private void Start()
    {
        if (redButton != null) redButton.onClick.AddListener(() => SelectFaction(Faction.Red_Ash));
        if (blueButton != null) blueButton.onClick.AddListener(() => SelectFaction(Faction.Blue_Ethereal));
        if (whiteButton != null) whiteButton.onClick.AddListener(() => SelectFaction(Faction.White_Order));
        if (greenButton != null) greenButton.onClick.AddListener(() => SelectFaction(Faction.Green_Weavers));

        if (confirmButton != null) confirmButton.onClick.AddListener(ConfirmFaction);
        if (createDeckButton != null) createDeckButton.onClick.AddListener(OpenDeckBuilder);
        if (helpButton != null) helpButton.onClick.AddListener(ToggleHelp);
        if (backButton != null) backButton.onClick.AddListener(BackToMenu);

        if (helpPanel != null) helpPanel.SetActive(false);
    }

    private void SelectFaction(Faction faction)
    {
        selectedFaction = faction;
        Debug.Log($"[FactionSelectionUI] Facción seleccionada: {faction}");
    }

    private void ConfirmFaction()
    {
        Debug.Log($"[FactionSelectionUI] Confirmando facción: {selectedFaction}");

        // Configurar la facción en el DeckBuilder
        if (deckBuilderPanel != null)
        {
            DeckBuilderUI deckBuilder = deckBuilderPanel.GetComponent<DeckBuilderUI>();
            if (deckBuilder != null)
                deckBuilder.currentFaction = selectedFaction;
        }

        // Navegar al DeckBuilder con UIManager
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowPanel("DeckBuilderPanel");
        }
        else
        {
            // Fallback
            if (factionSelectionPanel != null) factionSelectionPanel.SetActive(false);
            if (deckBuilderPanel != null) deckBuilderPanel.SetActive(true);
        }
    }

    private void OpenDeckBuilder()
    {
        Debug.Log("[FactionSelectionUI] Abriendo DeckBuilder...");

        if (deckBuilderPanel != null)
        {
            DeckBuilderUI deckBuilder = deckBuilderPanel.GetComponent<DeckBuilderUI>();
            if (deckBuilder != null)
                deckBuilder.currentFaction = selectedFaction;
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowPanel("DeckBuilderPanel");
        }
        else
        {
            if (factionSelectionPanel != null) factionSelectionPanel.SetActive(false);
            if (deckBuilderPanel != null) deckBuilderPanel.SetActive(true);
        }
    }

    private void ToggleHelp()
    {
        if (helpPanel != null)
            helpPanel.SetActive(!helpPanel.activeSelf);
    }

    private void BackToMenu()
    {
        Debug.Log("[FactionSelectionUI] Volviendo al menú...");
        if (UIManager.Instance != null)
            UIManager.Instance.ShowPanel("PanelMenuPrincipal");
    }
}