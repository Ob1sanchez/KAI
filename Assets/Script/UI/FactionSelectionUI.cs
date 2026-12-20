using UnityEngine;
using UnityEngine.UI;

public class FactionSelectionUI : MonoBehaviour
{
    [Header("Botones de Facción")]
    public Button redAshButton;
    public Button blueEtherealButton;
    public Button whiteOrderButton;
    public Button greenWeaversButton;

    [Header("Panel de Selección")]
    public GameObject selectionPanel;   // El panel que contiene los botones (para ocultarlo al elegir)

    private void Start()
    {   // Ocultar el MulliganPanel al inicio (se mostrará después de elegir facción)
        GameObject mulliganPanel = GameObject.Find("MulliganPanel");
        if (mulliganPanel != null) mulliganPanel.SetActive(false);
        // Conectar los botones con las facciones
        if (redAshButton != null)
            redAshButton.onClick.AddListener(() => SelectFaction(Faction.Red_Ash));

        if (blueEtherealButton != null)
            blueEtherealButton.onClick.AddListener(() => SelectFaction(Faction.Blue_Ethereal));

        if (whiteOrderButton != null)
            whiteOrderButton.onClick.AddListener(() => SelectFaction(Faction.White_Order));

        if (greenWeaversButton != null)
            greenWeaversButton.onClick.AddListener(() => SelectFaction(Faction.Green_Weavers));

        // Asegurarse de que el panel esté visible al inicio
        if (selectionPanel != null)
            selectionPanel.SetActive(true);
    }

    private void SelectFaction(Faction faction)
    {
        Debug.Log($"[FactionSelectionUI] Facción seleccionada: {faction}");

        // Ocultar el panel de selección
        if (selectionPanel != null)
            selectionPanel.SetActive(false);

        // Iniciar la partida con la facción elegida
        if (GameManager.Instance != null)
            GameManager.Instance.StartNewGameWithFaction(faction);
    }
}