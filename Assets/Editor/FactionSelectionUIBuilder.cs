using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;

public class FactionSelectionUIBuilder : EditorWindow
{
    [MenuItem("Tools/KAI/Build Faction Selection UI (Maqueta)")]
    public static void BuildFactionSelectionUI()
    {
        // 1. Canvas
        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            var canvasGO = new GameObject("KAI_Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = canvasGO.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasGO.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
        }

        // 2. Panel principal (fondo oscuro)
        var panel = CreateUIObject("FactionSelectionPanel", canvas.transform);
        Stretch(panel);
        var panelImage = panel.AddComponent<Image>();
        panelImage.color = new Color(0.04f, 0.04f, 0.06f, 0.97f);

        // 3. Cabecera: Título con marco
        var titleFrame = CreateUIObject("TitleFrame", panel.transform);
        SetRect(titleFrame, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(760, 80), new Vector2(0, -25));
        var titleFrameImg = titleFrame.AddComponent<Image>();
        titleFrameImg.color = new Color(0.12f, 0.1f, 0.08f, 1f);

        var title = CreateText("TitleText", titleFrame.transform, "SELECCIÓN DE FACCIÓN", 44, TextAnchor.MiddleCenter);
        Stretch(title.gameObject);
        title.fontStyle = FontStyle.Bold;
        title.color = new Color(0.95f, 0.85f, 0.6f, 1f);

        var subtitle = CreateText("SubtitleText", panel.transform, "ELIGE TU CAMINO EN LA GRIETA", 22, TextAnchor.MiddleCenter);
        SetRect(subtitle.gameObject, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(600, 30), new Vector2(0, -115));
        subtitle.color = new Color(0.85f, 0.85f, 0.85f, 1f);

        // 4. Tarjetas 2x2
        var redCard = CreateFactionCard(
            panel.transform, "RedButton", "HIJOS DE LA CENIZA",
            "Poder del fuego, sacrificio y ceniza ancestral.",
            new Vector2(0.25f, 0.72f), new Vector2(560, 230),
            new Color(0.35f, 0.1f, 0.05f, 1f), new Color(0.9f, 0.45f, 0.15f, 1f));

        var whiteCard = CreateFactionCard(
            panel.transform, "WhiteButton", "ORDEN DEL BORDE",
            "Defensa inquebrantable, honor y disciplina militar.",
            new Vector2(0.75f, 0.72f), new Vector2(560, 230),
            new Color(0.25f, 0.22f, 0.1f, 1f), new Color(0.9f, 0.8f, 0.45f, 1f));

        var blueCard = CreateFactionCard(
            panel.transform, "BlueButton", "CÓNCLAVE ETÉREO",
            "Secretos astrales, espectros y flujo espiritual.",
            new Vector2(0.25f, 0.42f), new Vector2(560, 230),
            new Color(0.05f, 0.15f, 0.3f, 1f), new Color(0.3f, 0.75f, 0.95f, 1f));

        var greenCard = CreateFactionCard(
            panel.transform, "GreenButton", "TEJEDORES DEL FLUJO",
            "Manipulación de energía, corrientes y flujo arcano.",
            new Vector2(0.75f, 0.42f), new Vector2(560, 230),
            new Color(0.05f, 0.25f, 0.2f, 1f), new Color(0.3f, 0.9f, 0.8f, 1f));

        // 5. Botón confirmar (centro inferior)
        var confirmFrame = CreateUIObject("ConfirmFrame", panel.transform);
        SetRect(confirmFrame, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(420, 70), new Vector2(0, 25));
        var confirmBg = confirmFrame.AddComponent<Image>();
        confirmBg.color = new Color(0.2f, 0.15f, 0.05f, 1f);

        var confirmBtn = CreateButton("ConfirmButton", confirmFrame.transform, "CONFIRMAR FACCIÓN", new Color(0.85f, 0.6f, 0.15f, 0.3f));
        Stretch(confirmBtn);
        SetLabelColor(confirmBtn, new Color(0.95f, 0.85f, 0.5f, 1f), 26);

        // 6. Botones inferiores
        var backBtn = CreateButton("BackButton", panel.transform, "VOLVER", new Color(0.2f, 0.15f, 0.1f, 1f));
        SetRect(backBtn, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(190, 55), new Vector2(30, 30));
        SetLabelColor(backBtn, new Color(0.95f, 0.85f, 0.6f, 1f));

        var createDeckBtn = CreateButton("CreateDeckButton", panel.transform, "CREAR MAZO", new Color(0.15f, 0.15f, 0.2f, 1f));
        SetRect(createDeckBtn, new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0), new Vector2(190, 55), new Vector2(-230, 30));
        SetLabelColor(createDeckBtn, new Color(0.9f, 0.9f, 0.9f, 1f));

        var helpBtn = CreateButton("HelpButton", panel.transform, "AYUDA", new Color(0.15f, 0.15f, 0.2f, 1f));
        SetRect(helpBtn, new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0), new Vector2(150, 55), new Vector2(-30, 30));
        SetLabelColor(helpBtn, new Color(0.9f, 0.9f, 0.9f, 1f));

        // 7. Panel de ayuda (oculto)
        var helpPanel = CreateUIObject("HelpPanel", panel.transform);
        SetRect(helpPanel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(650, 420), Vector2.zero);
        var helpBg = helpPanel.AddComponent<Image>();
        helpBg.color = new Color(0.08f, 0.08f, 0.12f, 0.98f);

        var helpTitle = CreateText("HelpTitle", helpPanel.transform, "AYUDA", 30, TextAnchor.MiddleCenter);
        SetRect(helpTitle.gameObject, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(300, 40), new Vector2(0, -20));

        var helpText = CreateText("HelpText", helpPanel.transform,
            "Elige una facción para tu mazo.\n\nCada facción tiene un estilo de juego diferente:\n\n- Hijos de la Ceniza: agresividad y sacrificio.\n- Orden del Borde: defensa y disciplina.\n- Cónclave Etéreo: control y espectros.\n- Tejedores del Flujo: energía y arcanos.",
            20, TextAnchor.UpperCenter);
        SetRect(helpText.gameObject, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0.5f, 0.5f), new Vector2(-60, -120), new Vector2(0, -10));

        var closeHelpBtn = CreateButton("CloseHelpButton", helpPanel.transform, "CERRAR", new Color(0.4f, 0.2f, 0.2f, 1f));
        SetRect(closeHelpBtn, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(160, 45), new Vector2(0, 20));
        closeHelpBtn.GetComponent<Button>().onClick.AddListener(() => helpPanel.SetActive(false));
        helpPanel.SetActive(false);

        // 8. Componente FactionSelectionUI y asignaciones seguras
        var factionUI = panel.AddComponent<FactionSelectionUI>();
        var so = new SerializedObject(factionUI);

        SetObjectProperty(so, "factionSelectionPanel", panel);
        SetObjectProperty(so, "deckBuilderPanel", GameObject.Find("DeckBuilderPanel"));
        SetObjectProperty(so, "helpPanel", helpPanel);

        SetObjectProperty(so, "redButton", redCard.GetComponent<Button>());
        SetObjectProperty(so, "blueButton", blueCard.GetComponent<Button>());
        SetObjectProperty(so, "whiteButton", whiteCard.GetComponent<Button>());
        SetObjectProperty(so, "greenButton", greenCard.GetComponent<Button>());

        SetObjectProperty(so, "confirmButton", confirmBtn.GetComponent<Button>());
        SetObjectProperty(so, "backButton", backBtn.GetComponent<Button>());
        SetObjectProperty(so, "createDeckButton", createDeckBtn.GetComponent<Button>());
        SetObjectProperty(so, "helpButton", helpBtn.GetComponent<Button>());

        so.ApplyModifiedProperties();

        Selection.activeGameObject = panel;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[KAI] FactionSelectionPanel creado (maqueta). Asigna las imágenes de arte a las tarjetas cuando las tengas.");
    }

    // ============================================================
    // HELPERS
    // ============================================================

    private static GameObject CreateFactionCard(
        Transform parent,
        string name,
        string title,
        string description,
        Vector2 anchor,
        Vector2 size,
        Color bgColor,
        Color accentColor)
    {
        var card = CreateUIObject(name, parent);
        SetRect(card, anchor, anchor, new Vector2(0.5f, 0.5f), size, Vector2.zero);

        var img = card.AddComponent<Image>();
        img.color = bgColor;

        var btn = card.AddComponent<Button>();
        var colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1f);
        colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
        btn.colors = colors;

        // Barra de título
        var headerBg = CreateUIObject("HeaderBg", card.transform);
        SetRect(headerBg, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, 50), Vector2.zero);
        var headerImg = headerBg.AddComponent<Image>();
        headerImg.color = new Color(accentColor.r * 0.35f, accentColor.g * 0.35f, accentColor.b * 0.35f, 0.95f);
        headerImg.raycastTarget = false;

        var titleText = CreateText("CardTitle", headerBg.transform, title, 24, TextAnchor.MiddleCenter);
        Stretch(titleText.gameObject);
        titleText.fontStyle = FontStyle.Bold;
        titleText.color = new Color(accentColor.r, accentColor.g, accentColor.b, 1f);

        // Placeholder para arte
        var artPlaceholder = CreateUIObject("ArtPlaceholder", card.transform);
        SetRect(artPlaceholder, new Vector2(0.05f, 0.12f), new Vector2(0.95f, 0.82f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        var artImg = artPlaceholder.AddComponent<Image>();
        artImg.color = new Color(0, 0, 0, 0.35f);
        artImg.raycastTarget = false;

        // Descripción
        var descText = CreateText("CardDescription", card.transform, description, 16, TextAnchor.MiddleCenter);
        SetRect(descText.gameObject, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), new Vector2(0, 40), new Vector2(0, 5));
        descText.color = new Color(0.95f, 0.95f, 0.95f, 1f);

        return card;
    }

    private static void SetObjectProperty(SerializedObject so, string propertyName, Object value)
    {
        var prop = so.FindProperty(propertyName);
        if (prop != null)
        {
            prop.objectReferenceValue = value;
        }
        else
        {
            Debug.LogWarning($"[FactionSelectionUIBuilder] Propiedad '{propertyName}' no encontrada en FactionSelectionUI.");
        }
    }

    private static void SetLabelColor(GameObject buttonGO, Color color, int fontSize = -1)
    {
        if (buttonGO == null) return;
        var label = buttonGO.transform.Find("Label");
        if (label == null) return;
        var txt = label.GetComponent<Text>();
        if (txt == null) return;
        txt.color = color;
        if (fontSize > 0) txt.fontSize = fontSize;
    }

    private static GameObject CreateUIObject(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private static Text CreateText(string name, Transform parent, string content, int fontSize, TextAnchor alignment)
    {
        var go = CreateUIObject(name, parent);
        var txt = go.AddComponent<Text>();
        txt.text = content;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = fontSize;
        txt.alignment = alignment;
        txt.color = Color.white;
        txt.horizontalOverflow = HorizontalWrapMode.Overflow;
        txt.verticalOverflow = VerticalWrapMode.Overflow;
        txt.raycastTarget = false;
        return txt;
    }

    private static GameObject CreateButton(string name, Transform parent, string label, Color bgColor)
    {
        var go = CreateUIObject(name, parent);
        var img = go.AddComponent<Image>();
        img.color = bgColor;

        var btn = go.AddComponent<Button>();
        var colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1f);
        colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
        btn.colors = colors;

        var txt = CreateText("Label", go.transform, label, 22, TextAnchor.MiddleCenter);
        Stretch(txt.gameObject);
        txt.fontStyle = FontStyle.Bold;

        return go;
    }

    private static void SetRect(GameObject go, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 sizeDelta, Vector2 anchoredPosition)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.sizeDelta = sizeDelta;
        rt.anchoredPosition = anchoredPosition;
    }

    private static void Stretch(GameObject go)
    {
        var rt = go.GetComponent<RectTransform>();
        if (rt == null) rt = go.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}