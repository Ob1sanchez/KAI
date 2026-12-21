using UnityEngine;
using UnityEngine.UI;

public class UIStyleConfigLocator : MonoBehaviour
{
    public static UIStyleConfigLocator Instance { get; private set; }
    public UIStyleConfig Config;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }
}

public static class UIStyleApplier
{
    public static UIStyleConfig Config => UIStyleConfigLocator.Instance != null ? UIStyleConfigLocator.Instance.Config : null;

    public static void ApplyBackground(Image img, string fieldName)
    {
        if (img == null) return;
        var sprite = Config != null ? Config.GetSprite(fieldName) : null;
        if (sprite != null) { img.sprite = sprite; img.color = Color.white; }
        else Debug.LogWarning($"[UIStyleApplier] Sprite faltante: {fieldName}. Fallback color.");
    }

    public static void ApplyButton(Button btn, string normalField, string hoverField = null, string pressedField = null, string disabledField = null)
    {
        if (btn == null) return;
        var img = btn.targetGraphic as Image;
        if (img == null) return;

        var normal = Config?.GetSprite(normalField);
        var hover = hoverField != null ? Config?.GetSprite(hoverField) : normal;
        var pressed = pressedField != null ? Config?.GetSprite(pressedField) : normal;
        var disabled = disabledField != null ? Config?.GetSprite(disabledField) : normal;

        if (normal != null) img.sprite = normal;
        else Debug.LogWarning($"[UIStyleApplier] Botón sin sprite normal: {normalField}");

        var cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = hover != null ? Color.white : new Color(1.1f, 1.1f, 1.1f, 1f);
        cb.pressedColor = pressed != null ? new Color(0.85f, 0.85f, 0.85f, 1f) : new Color(0.8f, 0.8f, 0.8f, 1f);
        cb.disabledColor = disabled != null ? new Color(0.5f, 0.5f, 0.5f, 1f) : new Color(0.4f, 0.4f, 0.4f, 1f);
        btn.colors = cb;

        var ss = btn.spriteState;
        if (hover != null) ss.highlightedSprite = hover;
        if (pressed != null) ss.pressedSprite = pressed;
        if (disabled != null) ss.disabledSprite = disabled;
        btn.spriteState = ss;
    }

    public static void ApplyBar(Image bg, Image fill)
    {
        if (bg != null) ApplyBackground(bg, "barBg");
        if (fill != null) ApplyBackground(fill, "barFill");
    }

    public static void ApplyText(Text txt)
    {
        if (txt == null) return;
        var font = Config != null ? Config.defaultFont : null;
        if (font != null) txt.font = font;
    }
}