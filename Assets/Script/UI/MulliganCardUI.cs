using UnityEngine;
using UnityEngine.UI;

public class MulliganCardUI : MonoBehaviour
{
    [Header("Referencias")]
    public CardView cardView;
    public Button toggleButton;
    public Text toggleLabel;
    public Image toggleBackground;

    [Header("Sprites del botón (MANTENER / CAMBIAR)")]
    public Sprite keepSprite;     // ui_mulligan_btn_keep
    public Sprite changeSprite;   // ui_mulligan_btn_change

    [Header("Colores fallback (si no hay sprites)")]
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

        IsMarkedForChange = false;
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
        {
            // 1) Sprites del prefab
            Sprite sprite = IsMarkedForChange ? changeSprite : keepSprite;

            // 2) Si no hay sprite en el prefab, intenta desde UIStyleConfig
            if (sprite == null)
            {
                var config = UIStyleApplier.Config;
                if (config != null)
                    sprite = IsMarkedForChange ? config.mulliganBtnChange : config.mulliganBtnKeep;
            }

            if (sprite != null)
            {
                toggleBackground.sprite = sprite;
                toggleBackground.color = Color.white;
            }
            else
            {
                // 3) Fallback: color plano
                toggleBackground.sprite = null;
                toggleBackground.color = IsMarkedForChange ? changeColor : keepColor;
            }
        }
    }
}