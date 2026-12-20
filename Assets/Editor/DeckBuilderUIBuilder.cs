using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;

public class DeckBuilderUIBuilder : EditorWindow
{
    [MenuItem("Tools/KAI/Build DeckBuilder UI (Full Layout)")]
    public static void BuildDeckBuilderUI()
    {
        // 1. Buscar o crear el Canvas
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

        // 2. PANEL PRINCIPAL
        var panel = CreateUIObject("DeckBuilderPanel", canvas.transform);
        Stretch(panel);
        var panelImage = panel.AddComponent<Image>();
        panelImage.color = new Color(0.05f, 0.05f, 0.08f, 0.95f);

        // 3. SECCIONES
        BuildTopBar(panel.transform);
        BuildLeftColumn(panel.transform, out Transform collectionGrid, out InputField searchInput, out Text factionText);
        BuildRightColumn(panel.transform, out Transform deckList, out Text deckCountText, out Image manaBarFill, out Text[] manaCurveCounts);
        BuildBottomBar(panel.transform, out Button saveBtn, out Button playBtn, out Button backBtn);

        // 4. COMPONENTE DeckBuilderUI Y ASIGNACIÓN DE REFERENCIAS
        var deckBuilder = panel.AddComponent<DeckBuilderUI>();
        var so = new SerializedObject(deckBuilder);
        so.FindProperty("collectionGrid").objectReferenceValue = collectionGrid;
        so.FindProperty("deckList").objectReferenceValue = deckList;
        so.FindProperty("deckCountText").objectReferenceValue = deckCountText;
        so.FindProperty("factionText").objectReferenceValue = factionText;
        so.FindProperty("saveButton").objectReferenceValue = saveBtn;
        so.FindProperty("playButton").objectReferenceValue = playBtn;
        so.FindProperty("backButton").objectReferenceValue = backBtn;
        so.ApplyModifiedProperties();

        Selection.activeGameObject = panel;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[KAI] DeckBuilderPanel completo creado. Asigna el cardButtonPrefab en DeckBuilderUI (Inspector).");
    }

    // ============================================================
    // CONSTRUCCIÓN DE SECCIONES
    // ============================================================

    private static void BuildTopBar(Transform parent)
    {
        var topBar = CreateUIObject("TopBar", parent);
        var rt = topBar.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(1, 1);
        rt.pivot = new Vector2(0.5f, 1);
        rt.sizeDelta = new Vector2(0, 100);
        rt.anchoredPosition = Vector2.zero;

        // Botón Atrás (arriba izquierda)
        var backTopBtn = CreateButton("BackTopButton", topBar.transform, "←", new Color(0.2f, 0.2f, 0.25f, 1f));
        SetRect(backTopBtn, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(80, 60), new Vector2(20, 0));

        // Título
        var title = CreateText("TitleText", topBar.transform, "CONSTRUCCIÓN DE MAZO", 40, TextAnchor.MiddleCenter);
        SetRect(title.gameObject, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(600, 50), new Vector2(0, 15));

        var subtitle = CreateText("SubtitleText", topBar.transform, "KAI: LA GRIETA", 22, TextAnchor.MiddleCenter);
        SetRect(subtitle.gameObject, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(400, 30), new Vector2(0, -25));

        // Contador superior derecha
        var topCount = CreateText("TopDeckCountText", topBar.transform, "40 / 40", 30, TextAnchor.MiddleCenter);
        SetRect(topCount.gameObject, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(150, 50), new Vector2(-160, 0));

        // Botón Ajustes
        var settingsBtn = CreateButton("SettingsButton", topBar.transform, "AJUSTES", new Color(0.15f, 0.15f, 0.2f, 1f));
        SetRect(settingsBtn, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(130, 50), new Vector2(-20, 0));
    }

    private static void BuildLeftColumn(Transform parent, out Transform collectionGrid, out InputField searchInput, out Text factionText)
    {
        var leftCol = CreateUIObject("LeftColumn", parent);
        var rt = leftCol.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, 0);
        rt.anchorMax = new Vector2(0.6f, 1);
        rt.offsetMin = new Vector2(20, 100);
        rt.offsetMax = new Vector2(-10, -100);

        // Cabecera "Mazo: ..."
        var deckNameText = CreateText("DeckNameText", leftCol.transform, "Mazo: Ceniza y Acero", 26, TextAnchor.MiddleLeft);
        SetRect(deckNameText.gameObject, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(400, 40), new Vector2(20, -10));

        // Buscador
        searchInput = CreateInputField("SearchInput", leftCol.transform, "Buscar carta...");
        SetRect(searchInput.gameObject, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(300, 40), new Vector2(-160, -10));

        // 4 Filtros de facción
        string[] icons = { "F1", "F2", "F3", "F4" };
        for (int i = 0; i < 4; i++)
        {
            var filterBtn = CreateButton($"FilterButton_{i}", leftCol.transform, icons[i], new Color(0.15f, 0.15f, 0.2f, 1f));
            SetRect(filterBtn, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(40, 40), new Vector2(-20 - i * 48, -10));
        }

        // Texto de facción (oculto, solo lógica)
        factionText = CreateText("FactionText", leftCol.transform, "Hijos de la Ceniza", 18, TextAnchor.MiddleLeft);
        factionText.gameObject.SetActive(false);

        // Scroll de colección
        collectionGrid = CreateScrollGrid(
            "CollectionScroll",
            leftCol.transform,
            new Vector2(0, 0),
            new Vector2(1, 1),
            new Vector2(0, 0),
            new Vector2(0, -60),
            5,
            new Vector2(180, 240),
            new Vector2(20, 20),
            new Vector4(10, 10, 10, 10),
            "CollectionGrid"
        );
    }

    private static void BuildRightColumn(Transform parent, out Transform deckList, out Text deckCountText, out Image manaBarFill, out Text[] manaCurveCounts)
    {
        var rightCol = CreateUIObject("RightColumn", parent);
        var rt = rightCol.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.6f, 0);
        rt.anchorMax = new Vector2(1, 1);
        rt.offsetMin = new Vector2(10, 100);
        rt.offsetMax = new Vector2(-20, -100);

        var rightBg = rightCol.AddComponent<Image>();
        rightBg.color = new Color(0.08f, 0.08f, 0.12f, 0.9f);

        // Cabecera "TU MAZO" + contador
        var headerText = CreateText("DeckHeaderText", rightCol.transform, "TU MAZO", 26, TextAnchor.MiddleLeft);
        SetRect(headerText.gameObject, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(200, 40), new Vector2(20, -15));

        deckCountText = CreateText("DeckCountText", rightCol.transform, "40 / 40", 26, TextAnchor.MiddleRight);
        SetRect(deckCountText.gameObject, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(120, 40), new Vector2(-20, -15));

        // Barra de progreso del mazo
        var manaBarBg = CreateUIObject("ManaBarBg", rightCol.transform);
        SetRect(manaBarBg, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(-40, 20), new Vector2(0, -60));
        var barBgImg = manaBarBg.AddComponent<Image>();
        barBgImg.color = new Color(0.15f, 0.2f, 0.3f, 1f);

        var manaBarFillObj = CreateUIObject("ManaBarFill", manaBarBg.transform);
        Stretch(manaBarFillObj);
        manaBarFill = manaBarFillObj.AddComponent<Image>();
        manaBarFill.color = new Color(0.2f, 0.6f, 0.9f, 1f);
        manaBarFill.type = Image.Type.Filled;
        manaBarFill.fillMethod = Image.FillMethod.Horizontal;
        manaBarFill.fillAmount = 1f;

        // Curva de maná (6 barras)
        var curveRoot = CreateUIObject("ManaCurve", rightCol.transform);
        SetRect(curveRoot, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(200, 60), new Vector2(-20, -60));

        manaCurveCounts = new Text[6];
        for (int i = 0; i < 6; i++)
        {
            var barBg = CreateUIObject($"ManaBar_{i + 1}", curveRoot.transform);
            float x = -10 - i * 32;
            SetRect(barBg, new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0), new Vector2(20, 40), new Vector2(x, 15));
            var bImg = barBg.AddComponent<Image>();
            bImg.color = new Color(0.2f, 0.5f, 0.8f, 0.8f);

            var lbl = CreateText($"ManaLabel_{i + 1}", curveRoot.transform, (i + 1).ToString() + (i == 5 ? "+" : ""), 14, TextAnchor.MiddleCenter);
            SetRect(lbl.gameObject, new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0), new Vector2(30, 20), new Vector2(x, -5));
            manaCurveCounts[i] = lbl;
        }

        // Lista del mazo (Scroll)
        deckList = CreateScrollGrid(
            "DeckScroll",
            rightCol.transform,
            new Vector2(0, 0),
            new Vector2(1, 1),
            new Vector2(10, 40),
            new Vector2(-10, -130),
            1,
            new Vector2(360, 50),
            new Vector2(5, 5),
            new Vector4(5, 5, 5, 5),
            "DeckList"
        );

        // Cambiar a VerticalLayoutGroup para filas a lo ancho
        var grid = deckList.GetComponent<GridLayoutGroup>();
        if (grid != null) Object.DestroyImmediate(grid);
        var vlg = deckList.gameObject.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 4;
        vlg.childControlWidth = true;
        vlg.childControlHeight = false;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;
        vlg.padding = new RectOffset(5, 5, 5, 5);
        deckList.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // Pie de mazo (Facciones)
        var footerText = CreateText("DeckFooterText", rightCol.transform, "Facciones: Hijos de la Ceniza / Orden del Borde", 16, TextAnchor.MiddleLeft);
        SetRect(footerText.gameObject, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 0), new Vector2(-20, 30), new Vector2(10, 10));
    }

    private static void BuildBottomBar(Transform parent, out Button saveBtn, out Button playBtn, out Button backBtn)
    {
        var bottomBar = CreateUIObject("BottomBar", parent);
        var rt = bottomBar.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, 0);
        rt.anchorMax = new Vector2(1, 0);
        rt.pivot = new Vector2(0.5f, 0);
        rt.sizeDelta = new Vector2(0, 80);
        rt.anchoredPosition = Vector2.zero;

        // Guardar Mazo
        var saveGO = CreateButton("SaveButton", bottomBar.transform, "GUARDAR MAZO", new Color(0.15f, 0.45f, 0.2f, 1f));
        SetRect(saveGO, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(240, 50), new Vector2(20, 0));
        saveBtn = saveGO.GetComponent<Button>();

        // Jugar
        var playGO = CreateButton("PlayButton", bottomBar.transform, "JUGAR", new Color(0.75f, 0.25f, 0.15f, 1f));
        SetRect(playGO, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(240, 50), new Vector2(280, 0));
        playBtn = playGO.GetComponent<Button>();

        // Paginador
        var pagePrev = CreateButton("PrevPageButton", bottomBar.transform, "<", new Color(0.2f, 0.2f, 0.2f, 1f));
        SetRect(pagePrev, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(40, 40), new Vector2(-80, 0));

        var pageText = CreateText("PageText", bottomBar.transform, "Página 1 / 4", 20, TextAnchor.MiddleCenter);
        SetRect(pageText.gameObject, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(140, 40), new Vector2(0, 0));

        var pageNext = CreateButton("NextPageButton", bottomBar.transform, ">", new Color(0.2f, 0.2f, 0.2f, 1f));
        SetRect(pageNext, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(40, 40), new Vector2(80, 0));

        // Volver (derecha)
        var backGO = CreateButton("BackButton", bottomBar.transform, "VOLVER", new Color(0.25f, 0.25f, 0.3f, 1f));
        SetRect(backGO, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(200, 50), new Vector2(-20, 0));
        backBtn = backGO.GetComponent<Button>();
    }

    // ============================================================
    // HELPERS
    // ============================================================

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

    private static InputField CreateInputField(string name, Transform parent, string placeholderText)
    {
        var go = CreateUIObject(name, parent);
        var img = go.AddComponent<Image>();
        img.color = new Color(0.1f, 0.1f, 0.15f, 1f);

        var input = go.AddComponent<InputField>();

        var textObj = CreateText("Text", go.transform, "", 20, TextAnchor.MiddleLeft);
        Stretch(textObj.gameObject);
        input.textComponent = textObj;

        var placeholder = CreateText("Placeholder", go.transform, placeholderText, 20, TextAnchor.MiddleLeft);
        Stretch(placeholder.gameObject);
        placeholder.color = new Color(1, 1, 1, 0.4f);
        input.placeholder = placeholder;

        return input;
    }

    private static GameObject CreateButton(string name, Transform parent, string label, Color bgColor)
    {
        var go = CreateUIObject(name, parent);
        var img = go.AddComponent<Image>();
        img.color = bgColor;

        var btn = go.AddComponent<Button>();
        var colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.1f, 1.1f, 1.1f, 1f);
        colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
        btn.colors = colors;

        var txt = CreateText("Label", go.transform, label, 22, TextAnchor.MiddleCenter);
        Stretch(txt.gameObject);
        txt.fontStyle = FontStyle.Bold;

        return go;
    }

    private static Transform CreateScrollGrid(
        string scrollName,
        Transform parent,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 offsetMin,
        Vector2 offsetMax,
        int columns,
        Vector2 cellSize,
        Vector2 spacing,
        Vector4 padding,
        string contentName
    )
    {
        var scrollGO = CreateUIObject(scrollName, parent);
        var rt = scrollGO.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;

        var scroll = scrollGO.AddComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 20f;

        var viewport = CreateUIObject("Viewport", scrollGO.transform);
        Stretch(viewport);
        var vpImage = viewport.AddComponent<Image>();
        vpImage.color = new Color(0, 0, 0, 0.05f);
        vpImage.raycastTarget = false;
        viewport.AddComponent<RectMask2D>();

        var content = CreateUIObject(contentName, viewport.transform);
        var contentRT = content.GetComponent<RectTransform>();
        contentRT.anchorMin = new Vector2(0, 1);
        contentRT.anchorMax = new Vector2(1, 1);
        contentRT.pivot = new Vector2(0.5f, 1);
        contentRT.sizeDelta = new Vector2(0, 0);
        contentRT.anchoredPosition = Vector2.zero;

        var grid = content.AddComponent<GridLayoutGroup>();
        grid.cellSize = cellSize;
        grid.spacing = spacing;
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = columns;
        grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
        grid.startAxis = GridLayoutGroup.Axis.Horizontal;
        grid.childAlignment = TextAnchor.UpperCenter;
        grid.padding = new RectOffset(
            Mathf.RoundToInt(padding.x),
            Mathf.RoundToInt(padding.y),
            Mathf.RoundToInt(padding.z),
            Mathf.RoundToInt(padding.w)
        );

        var fitter = content.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scroll.viewport = viewport.GetComponent<RectTransform>();
        scroll.content = contentRT;

        return content.transform;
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