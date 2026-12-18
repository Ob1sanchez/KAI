// Assets/Editor/StatsPanelBuilder.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;

public class StatsPanelBuilder : EditorWindow
{
    [MenuItem("Tools/Build Stats Panels")]
    public static void BuildStatsPanels()
    {
        var canvas = GameObject.Find("KAI_Canvas");
        if (canvas == null)
        {
            Debug.LogError("No se encontró KAI_Canvas en la escena.");
            return;
        }

        // Eliminar paneles existentes para evitar duplicados
        GameObject existingPlayerPanel = GameObject.Find("PlayerStatsPanel");
        GameObject existingRivalPanel = GameObject.Find("RivalStatsPanel");
        if (existingPlayerPanel != null) DestroyImmediate(existingPlayerPanel);
        if (existingRivalPanel != null) DestroyImmediate(existingRivalPanel);

        // Crear panel del jugador
        var playerPanel = CreateStatsPanel("PlayerStatsPanel", canvas.transform, 1, "ALIA", "PORTADORA DEL BORDE");
        playerPanel.GetComponent<RectTransform>().anchoredPosition = new Vector2(380, -20);

        // Crear panel del rival
        var rivalPanel = CreateStatsPanel("RivalStatsPanel", canvas.transform, 2, "VRAKOS", "HIJOS DE LA CENIZA");
        rivalPanel.GetComponent<RectTransform>().anchoredPosition = new Vector2(380, -20);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[StatsPanelBuilder] Paneles de estado creados. Asigna los sprites de corazón, cristales, mazo y cementerio.");
    }

    private static GameObject CreateStatsPanel(string name, Transform parent, int playerId, string playerName, string faction)
    {
        var panelGO = new GameObject(name, typeof(RectTransform));
        panelGO.transform.SetParent(parent, false);
        var panelRT = panelGO.GetComponent<RectTransform>();
        panelRT.anchorMin = new Vector2(0, 1);
        panelRT.anchorMax = new Vector2(0, 1);
        panelRT.pivot = new Vector2(0, 1);
        panelRT.sizeDelta = new Vector2(350, 220);

        var panelImg = panelGO.AddComponent<Image>();
        panelImg.color = new Color(0, 0, 0, 0.6f);

        // Vertical Layout Group para organizar filas
        var vlg = panelGO.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(12, 12, 12, 12);
        vlg.spacing = 6;
        vlg.childAlignment = TextAnchor.UpperLeft;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = false;
        vlg.childForceExpandHeight = false;

        // HeaderRow (nombre + facción)
        var headerRow = CreateHorizontalRow("HeaderRow", panelGO.transform, 40);
        var nameText = CreateText("PlayerNameText", headerRow.transform, playerName, 24, TextAnchor.MiddleLeft);
        nameText.color = new Color(1f, 0.9f, 0.4f); // dorado
        var factionText = CreateText("FactionText", headerRow.transform, faction, 14, TextAnchor.MiddleLeft);
        factionText.color = Color.white;

        // HealthRow (corazón + texto de vida)
        var healthRow = CreateHorizontalRow("HealthRow", panelGO.transform, 30);
        var heartGO = CreateImage("HeartIcon", healthRow.transform, new Color(1f, 0.2f, 0.2f), 32, 32);
        var healthText = CreateText("HealthText", healthRow.transform, "30 / 30", 18, TextAnchor.MiddleLeft);
        healthText.color = Color.white;

        // HealthBar (barra horizontal)
        var healthBarGO = new GameObject("HealthBar", typeof(RectTransform));
        healthBarGO.transform.SetParent(panelGO.transform, false);
        var healthBarRT = healthBarGO.GetComponent<RectTransform>();
        healthBarRT.sizeDelta = new Vector2(0, 16);
        var healthBarImg = healthBarGO.AddComponent<Image>();
        healthBarImg.color = new Color(0.8f, 0.2f, 0.2f);
        healthBarImg.type = Image.Type.Filled;
        healthBarImg.fillMethod = Image.FillMethod.Horizontal;
        healthBarImg.fillOrigin = (int)Image.OriginHorizontal.Left;
        healthBarImg.fillAmount = 1f;
        var healthBarLE = healthBarGO.AddComponent<LayoutElement>();
        healthBarLE.preferredHeight = 16;
        healthBarLE.flexibleWidth = 1;

        // ManaRow (texto + cristales)
        var manaRow = CreateHorizontalRow("ManaRow", panelGO.transform, 30);
        var manaText = CreateText("ManaText", manaRow.transform, "1 / 10", 16, TextAnchor.MiddleLeft);
        manaText.color = Color.white;
        var manaCrystalsGO = new GameObject("ManaCrystals", typeof(RectTransform));
        manaCrystalsGO.transform.SetParent(manaRow.transform, false);
        var manaCrystalsHLG = manaCrystalsGO.AddComponent<HorizontalLayoutGroup>();
        manaCrystalsHLG.spacing = 4;
        manaCrystalsHLG.childAlignment = TextAnchor.MiddleLeft;
        manaCrystalsHLG.childControlWidth = true;
        manaCrystalsHLG.childControlHeight = true;
        manaCrystalsHLG.childForceExpandWidth = false;
        manaCrystalsHLG.childForceExpandHeight = false;

        var crystals = new Image[10];
        for (int i = 0; i < 10; i++)
        {
            var crystalGO = new GameObject($"Crystal_{i}", typeof(RectTransform));
            crystalGO.transform.SetParent(manaCrystalsGO.transform, false);
            var crystalImg = crystalGO.AddComponent<Image>();
            crystalImg.color = new Color(0.3f, 0.7f, 1f);
            var crystalLE = crystalGO.AddComponent<LayoutElement>();
            crystalLE.preferredWidth = 20;
            crystalLE.preferredHeight = 20;
            crystals[i] = crystalImg;
        }

        // DeckRow (mazo y cementerio)
        var deckRow = CreateHorizontalRow("DeckRow", panelGO.transform, 30);
        var deckIconGO = CreateImage("DeckIcon", deckRow.transform, new Color(0.5f, 0.5f, 0.5f), 24, 24);
        var deckCountText = CreateText("DeckCountText", deckRow.transform, "26", 16, TextAnchor.MiddleLeft);
        deckCountText.color = Color.white;
        var graveyardIconGO = CreateImage("GraveyardIcon", deckRow.transform, new Color(0.3f, 0.3f, 0.3f), 24, 24);
        var graveyardCountText = CreateText("GraveyardCountText", deckRow.transform, "0", 16, TextAnchor.MiddleLeft);
        graveyardCountText.color = Color.white;

        // Añadir PlayerStatsUI y asignar referencias
        var statsUI = panelGO.AddComponent<PlayerStatsUI>();
        statsUI.playerId = playerId;
        statsUI.playerNameText = nameText;
        statsUI.factionText = factionText;
        statsUI.healthText = healthText;
        statsUI.healthBarFill = healthBarImg;
        statsUI.manaText = manaText;
        statsUI.manaCrystals = crystals;
        statsUI.deckCountText = deckCountText;
        statsUI.graveyardCountText = graveyardCountText;

        return panelGO;
    }

    private static GameObject CreateHorizontalRow(string name, Transform parent, float height)
    {
        var row = new GameObject(name, typeof(RectTransform));
        row.transform.SetParent(parent, false);
        var hlg = row.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 8;
        hlg.childAlignment = TextAnchor.MiddleLeft;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;
        var le = row.AddComponent<LayoutElement>();
        le.preferredHeight = height;
        return row;
    }

    private static Text CreateText(string name, Transform parent, string content, int fontSize, TextAnchor alignment)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var txt = go.AddComponent<Text>();
        txt.text = content;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = fontSize;
        txt.alignment = alignment;
        txt.color = Color.white;
        txt.horizontalOverflow = HorizontalWrapMode.Overflow;
        txt.verticalOverflow = VerticalWrapMode.Overflow;
        var le = go.AddComponent<LayoutElement>();
        le.preferredHeight = fontSize + 6;
        return txt;
    }

    private static GameObject CreateImage(string name, Transform parent, Color color, float width, float height)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = color;
        var le = go.AddComponent<LayoutElement>();
        le.preferredWidth = width;
        le.preferredHeight = height;
        return go;
    }
}