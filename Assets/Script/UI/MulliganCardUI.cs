using UnityEngine;
using UnityEngine.UI;

public class MulliganCardUI : MonoBehaviour
{
    [Header("Referencias")]
    public CardView cardView;
    public Button toggleButton;
    public Text toggleLabel;
    public Image toggleBackground;

    [Header("Colores")]
    public Color keepColor = new Color(0.15f, 0.4f, 0.2f, 1f);
    public Color changeColor = new Color(0.55f, 0.15f, 0.1f, 1f);

    public bool IsMarkedForChange { get; private set; } = false;

    private CardInstance cardInstance;

    public void Setup(CardInstance instance)
    {
        cardInstance = instance;
        if (cardView != null && instance != null)
            cardView.Setup(instance);

        if (toggleButton != null)
        {
            toggleButton.onClick.RemoveAllListeners();
            toggleButton.onClick.AddListener(Toggle);
        }

        UpdateVisual();
    }

    public void Toggle()
    {
        IsMarkedForChange = !IsMarkedForChange;

        if (GameManager.Instance != null && cardInstance != null)
            GameManager.Instance.ToggleMulliganCard(cardInstance);

        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (toggleLabel != null)
            toggleLabel.text = IsMarkedForChange ? "CAMBIAR" : "MANTENER";

        if (toggleBackground != null)
            toggleBackground.color = IsMarkedForChange ? changeColor : keepColor;
    }
}