using UnityEngine;
using UnityEngine.UI;

public class ActionLogUI : MonoBehaviour
{
    [Header("Referencias")]
    public Text logText;
    public Button toggleButton;
    public RectTransform panelRect;

    [Header("Configuración")]
    public Vector2 expandedSize = new Vector2(350, 220);
    public Vector2 collapsedSize = new Vector2(350, 40);
    public float animationSpeed = 10f;

    private bool isExpanded = true;
    private Vector2 targetSize;

    private void Start()
    {
        if (ActionLog.Instance != null)
        {
            ActionLog.Instance.OnLogUpdated += UpdateLogText;
            UpdateLogText();
        }

        targetSize = expandedSize;
        if (panelRect != null) panelRect.sizeDelta = expandedSize;

        if (toggleButton != null)
            toggleButton.onClick.AddListener(TogglePanel);
    }

    private void OnDestroy()
    {
        if (ActionLog.Instance != null)
            ActionLog.Instance.OnLogUpdated -= UpdateLogText;
    }

    private void Update()
    {
        if (panelRect != null)
        {
            panelRect.sizeDelta = Vector2.Lerp(panelRect.sizeDelta, targetSize, Time.deltaTime * animationSpeed);
        }
    }

    private void UpdateLogText()
    {
        if (logText == null || ActionLog.Instance == null) return;

        var entries = ActionLog.Instance.GetEntries();
        string result = "";
        for (int i = entries.Count - 1; i >= 0; i--) // Más reciente arriba
        {
            result += entries[i] + "\n";
        }
        logText.text = result;
    }

    public void TogglePanel()
    {
        isExpanded = !isExpanded;
        targetSize = isExpanded ? expandedSize : collapsedSize;
    }
}