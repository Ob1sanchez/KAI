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

    // Facción seleccionada actualmente
    private Faction selectedFaction = Faction.Red_Ash;

    private void Start()
    {
        // Conectar botones de facción
        if (redButton != null) redButton.onClick.AddListener(() => SelectFaction(Faction.Red_Ash));
        if (blueButton != null) blueButton.onClick.AddListener(() => SelectFaction(Faction.Blue_Ethereal));
        if (whiteButton != null) whiteButton.onClick.AddListener(() => SelectFaction(Faction.White_Order));
        if (greenButton != null) greenButton.onClick.AddListener(() => SelectFaction(Faction.Green_Weavers));

        // Conectar botones de acción
        if (confirmButton != null) confirmButton.onClick.AddListener(ConfirmFaction);
        if (createDeckButton != null) createDeckButton.onClick.AddListener(OpenDeckBuilder);
        if (helpButton != null) helpButton.onClick.AddListener(ToggleHelp);
        if (backButton != null) backButton.onClick.AddListener(BackToMenu);

        // Ocultar paneles secundarios al inicio
        if (helpPanel != null) helpPanel.SetActive(false);
        if (deckBuilderPanel != null) deckBuilderPanel.SetActive(false);

        // Asegurarse de que el panel de selección esté visible
        if (factionSelectionPanel != null) factionSelectionPanel.SetActive(true);
    }

    private void SelectFaction(Faction faction)
    {
        selectedFaction = faction;
        Debug.Log($"[FactionSelectionUI] Facción seleccionada: {faction}");
    }

    private void ConfirmFaction()
    {
        Debug.Log($"[FactionSelectionUI] Confirmando facción: {selectedFaction}");

        // Ocultar el panel de selección
        if (factionSelectionPanel != null) factionSelectionPanel.SetActive(false);

        // Abrir el DeckBuilder con la facción seleccionada
        if (deckBuilderPanel != null)
        {
            DeckBuilderUI deckBuilder = deckBuilderPanel.GetComponent<DeckBuilderUI>();
            if (deckBuilder != null)
            {
                deckBuilder.currentFaction = selectedFaction;
                deckBuilderPanel.SetActive(true);
            }
            else
            {
                Debug.LogError("[FactionSelectionUI] DeckBuilderPanel no tiene DeckBuilderUI.");
            }
        }
        else
        {
            // Si no hay DeckBuilder, iniciar la partida directamente
            GameManager.Instance.StartNewGameWithFaction(selectedFaction);
        }
    }

    private void OpenDeckBuilder()
    {
        Debug.Log("[FactionSelectionUI] Abriendo DeckBuilder...");

        if (factionSelectionPanel != null) factionSelectionPanel.SetActive(false);

        if (deckBuilderPanel != null)
        {
            DeckBuilderUI deckBuilder = deckBuilderPanel.GetComponent<DeckBuilderUI>();
            if (deckBuilder != null)
            {
                deckBuilder.currentFaction = selectedFaction;
                deckBuilderPanel.SetActive(true);
            }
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
        // Aquí puedes cargar la escena del menú principal
        // UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}