using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

public static class BuilderStyleUtility
{
    private const string ConfigPath = "Assets/UI/Config/UIStyleConfig.asset";
    private const string LocatorName = "UIStyleConfigLocator";

    public static void EnsureLocator()
    {
        var locatorGO = GameObject.Find(LocatorName);
        if (locatorGO == null)
        {
            locatorGO = new GameObject(LocatorName);
            var locator = locatorGO.AddComponent<UIStyleConfigLocator>();
            locator.Config = AssetDatabase.LoadAssetAtPath<UIStyleConfig>(ConfigPath);
            Undo.RegisterCreatedObjectUndo(locatorGO, "Create UIStyleConfigLocator");
        }
        else
        {
            var locator = locatorGO.GetComponent<UIStyleConfigLocator>();
            if (locator != null && locator.Config == null)
                locator.Config = AssetDatabase.LoadAssetAtPath<UIStyleConfig>(ConfigPath);
        }
    }

    public static UIStyleConfig GetConfig()
    {
        EnsureLocator();
        var locator = GameObject.Find(LocatorName)?.GetComponent<UIStyleConfigLocator>();
        return locator != null ? locator.Config : null;
    }

    public static void ApplyStyle(GameObject panel)
    {
        var config = GetConfig();
        if (config == null)
        {
            Debug.LogWarning("[BuilderStyleUtility] UIStyleConfig no asignado. Ejecuta Tools > UI > Refresh Style Config.");
            return;
        }

        foreach (var btn in panel.GetComponentsInChildren<Button>(true))
        {
            string n = btn.name;
            if (n == "SaveButton" || n == "PlayButton" || n == "ConfirmButton" || n == "ApplyButton" || n == "EndTurnButton")
                UIStyleApplier.ApplyButton(btn, "buttonPrimaryNormal", "buttonPrimaryHover", "buttonPrimaryPressed", "buttonPrimaryDisabled");
            else if (n == "BackButton" || n == "CreateDeckButton" || n == "HelpButton" || n == "SettingsButton"
                     || n == "ContinueButton" || n == "RematchButton" || n == "MainMenuButton" || n == "RestartButton"
                     || n == "QuitButton" || n == "DecksButton" || n == "CollectionButton"
                     || n == "PrevPageButton" || n == "NextPageButton")
                UIStyleApplier.ApplyButton(btn, "buttonSecondaryNormal", "buttonSecondaryHover", "buttonSecondaryPressed", "buttonSecondaryDisabled");
        }

        foreach (var img in panel.GetComponentsInChildren<Image>(true))
        {
            string n = img.name;
            if (n == "DeckBuilderPanel" && config.bgDeckBuilder != null) { img.sprite = config.bgDeckBuilder; img.color = Color.white; }
            else if (n == "FactionSelectionPanel" && config.bgFactionSelection != null) { img.sprite = config.bgFactionSelection; img.color = Color.white; }
            else if (n == "MulliganPanel" && config.bgMulligan != null) { img.sprite = config.bgMulligan; img.color = Color.white; }
            else if (n == "PanelMenuPrincipal" && config.bgMenu != null) { img.sprite = config.bgMenu; img.color = Color.white; }
            else if (n == "PanelResultado" && config.bgResult != null) { img.sprite = config.bgResult; img.color = Color.white; }
            else if (n == "PanelPausa" && config.bgPause != null) { img.sprite = config.bgPause; img.color = Color.white; }
            else if (n == "PanelAjustes" && config.bgSettings != null) { img.sprite = config.bgSettings; img.color = Color.white; }
            else if (n == "TitleFrame" && config.frameHeader != null) { img.sprite = config.frameHeader; img.color = Color.white; }
            else if (n == "Background" && config.bgBoard != null) { img.sprite = config.bgBoard; img.color = Color.white; }
        }
    }
}