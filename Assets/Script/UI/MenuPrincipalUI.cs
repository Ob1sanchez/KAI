using UnityEngine;
using UnityEngine.UI;

public class MenuPrincipalUI : MonoBehaviour
{
    [Header("Botones del Menú")]
    public Button playButton;
    public Button decksButton;
    public Button collectionButton;
    public Button settingsButton;
    public Button quitButton;

    private void Start()
    {
        if (playButton != null) playButton.onClick.AddListener(OnPlay);
        if (decksButton != null) decksButton.onClick.AddListener(OnDecks);
        if (collectionButton != null) collectionButton.onClick.AddListener(OnCollection);
        if (settingsButton != null) settingsButton.onClick.AddListener(OnSettings);
        if (quitButton != null) quitButton.onClick.AddListener(OnQuit);
    }

    private void OnPlay()
    {
        Debug.Log("[MenuPrincipalUI] JUGAR pulsado");
        UIManager.Instance?.ShowPanel("FactionSelectionPanel");
    }

    private void OnDecks()
    {
        Debug.Log("[MenuPrincipalUI] MAZOS pulsado");
        UIManager.Instance?.ShowPanel("DeckBuilderPanel");
    }

    private void OnCollection()
    {
        Debug.Log("[MenuPrincipalUI] COLECCIÓN pulsado");
        if (UIManager.Instance != null)
            UIManager.Instance.ShowPanel("PanelColeccion");
        else
            Debug.LogWarning("[MenuPrincipalUI] UIManager.Instance es null.");
    }

    private void OnSettings()
    {
        Debug.Log("[MenuPrincipalUI] AJUSTES pulsado");
        UIManager.Instance?.ShowPanel("PanelAjustes");
    }

    private void OnQuit()
    {
        Debug.Log("[MenuPrincipalUI] SALIR pulsado");
        Application.Quit();
    }
}