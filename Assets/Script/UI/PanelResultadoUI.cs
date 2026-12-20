using UnityEngine;
using UnityEngine.UI;

public class PanelResultadoUI : MonoBehaviour
{
    [Header("Botones")]
    public Button rematchButton;
    public Button continueButton;
    public Button mainMenuButton;

    [Header("Textos")]
    public Text resultTitle;
    public Text resultSubText;

    private void Start()
    {
        if (rematchButton != null) rematchButton.onClick.AddListener(OnRematch);
        if (continueButton != null) continueButton.onClick.AddListener(OnContinue);
        if (mainMenuButton != null) mainMenuButton.onClick.AddListener(OnMainMenu);
    }

    public void SetResult(int winner)
    {
        if (resultTitle != null)
        {
            resultTitle.text = winner == 1 ? "VICTORIA" : (winner == 2 ? "DERROTA" : "EMPATE");
            resultTitle.color = winner == 1 ? new Color(1f, 0.85f, 0.4f) : new Color(0.8f, 0.3f, 0.3f);
        }
    }

    private void OnRematch()
    {
        Debug.Log("[PanelResultadoUI] REVANCHA pulsado");
        UIManager.Instance?.ShowPanel("DeckBuilderPanel");
    }

    private void OnContinue()
    {
        Debug.Log("[PanelResultadoUI] CONTINUAR pulsado");
        UIManager.Instance?.ShowPanel("PanelMenuPrincipal");
    }

    private void OnMainMenu()
    {
        Debug.Log("[PanelResultadoUI] MENÚ PRINCIPAL pulsado");
        UIManager.Instance?.ShowPanel("PanelMenuPrincipal");
    }
}