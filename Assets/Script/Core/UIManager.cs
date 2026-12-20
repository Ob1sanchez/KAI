using UnityEngine;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Paneles registrados")]
    public List<GameObject> panels = new List<GameObject>();

    [Header("Panel inicial")]
    public string initialPanel = "FactionSelectionPanel";

    private Dictionary<string, CanvasGroup> panelCache = new Dictionary<string, CanvasGroup>();
    private string currentPanelName = "";

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;

        foreach (var panel in panels)
        {
            if (panel == null) continue;
            CanvasGroup cg = panel.GetComponent<CanvasGroup>();
            if (cg == null) cg = panel.AddComponent<CanvasGroup>();
            panelCache[panel.name] = cg;
            cg.alpha = 0f;
            cg.interactable = false;
            cg.blocksRaycasts = false;
        }
    }

    private void Start()
    {
        if (!string.IsNullOrEmpty(initialPanel) && panelCache.ContainsKey(initialPanel))
            ShowPanel(initialPanel);
             // Forzar el panel inicial al frente
        if (panelCache.ContainsKey(initialPanel))
        {
            Transform t = panelCache[initialPanel].transform;
            t.SetAsLastSibling();
        }
    }

    public void ShowPanel(string panelName)
    {
        if (!panelCache.ContainsKey(panelName)) return;

    foreach (var kvp in panelCache)
    {
        bool isTarget = kvp.Key == panelName;
        kvp.Value.alpha = isTarget ? 1f : 0f;
        kvp.Value.interactable = isTarget;
        kvp.Value.blocksRaycasts = isTarget;
    }

    // Forzar el panel al frente
    panelCache[panelName].transform.SetAsLastSibling();
    currentPanelName = panelName;
    Debug.Log($"[UIManager] Mostrando panel: {panelName}");
    }

    public void HideAllPanels()
    {
        foreach (var kvp in panelCache)
        {
            kvp.Value.alpha = 0f;
            kvp.Value.interactable = false;
            kvp.Value.blocksRaycasts = false;
        }
        currentPanelName = "";
    }

    public string GetCurrentPanel() => currentPanelName;
}