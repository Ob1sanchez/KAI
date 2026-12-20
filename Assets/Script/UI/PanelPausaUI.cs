using UnityEngine;
using UnityEngine.UI;

public class PanelPausaUI : MonoBehaviour
{
    [Header("Botones")]
    public Button continueButton;
    public Button restartButton;
    public Button settingsButton;
    public Button mainMenuButton;

    private void Start()
    {
        if (continueButton != null) continueButton.onClick.AddListener(OnContinue);
        if (restartButton != null) restartButton.onClick.AddListener(OnRestart);
        if (settingsButton != null) settingsButton.onClick.AddListener(OnSettings);
        if (mainMenuButton != null) mainMenuButton.onClick.AddListener(OnMainMenu);
    }

    private void OnContinue()
    {
        Debug.Log("[PanelPausaUI] CONTINUAR pulsado");
        UIManager.Instance?.ShowPanel("KAI_Canvas");
    }

    private void OnRestart()
    {
        Debug.Log("[PanelPausaUI] REINICIAR pulsado");
        // Reiniciar la partida con la misma facción
        if (GameManager.Instance != null)
            GameManager.Instance.StartNewGameWithFaction(GameManager.Instance.SelectedFaction);
    }

    private void OnSettings()
    {
        Debug.Log("[PanelPausaUI] AJUSTES pulsado");
        UIManager.Instance?.ShowPanel("PanelAjustes");
    }

    private void OnMainMenu()
    {
        Debug.Log("[PanelPausaUI] MENÚ PRINCIPAL pulsado");
        UIManager.Instance?.ShowPanel("PanelMenuPrincipal");
    }
}
