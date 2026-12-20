using UnityEngine;
using UnityEngine.UI;

public class PanelAjustesUI : MonoBehaviour
{
    [Header("Botones")]
    public Button backButton;
    public Button applyButton;

    [Header("Sliders")]
    public Slider volumeSlider;
    public Slider effectsSlider;

    [Header("Botones de opciones")]
    public Button qualityButton;
    public Button languageButton;

    private void Start()
    {
        if (backButton != null) backButton.onClick.AddListener(OnBack);
        if (applyButton != null) applyButton.onClick.AddListener(OnApply);
        if (qualityButton != null) qualityButton.onClick.AddListener(OnQuality);
        if (languageButton != null) languageButton.onClick.AddListener(OnLanguage);
    }

    private void OnBack()
    {
        Debug.Log("[PanelAjustesUI] VOLVER pulsado");
        UIManager.Instance?.ShowPanel("PanelMenuPrincipal");
    }

    private void OnApply()
    {
        Debug.Log("[PanelAjustesUI] APLICAR pulsado");
        // Aplicar ajustes (volumen, etc.)
        if (volumeSlider != null) AudioListener.volume = volumeSlider.value;
    }

    private void OnQuality()
    {
        Debug.Log("[PanelAjustesUI] Calidad pulsado");
        // Alternar calidad gráfica
    }

    private void OnLanguage()
    {
        Debug.Log("[PanelAjustesUI] Idioma pulsado");
        // Alternar idioma
    }
}