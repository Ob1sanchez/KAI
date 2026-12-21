using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;

public class CollectionUIBuilder : EditorWindow
{
    [MenuItem("Tools/KAI/Build Collection UI (Maqueta)")]
    public static void BuildCollectionUI()
    {
        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("[CollectionUIBuilder] No hay Canvas en la escena.");
            return;
        }

        var panel = CreateUIObject("PanelColeccion", canvas.transform);
        Stretch(panel);
        var bg = panel.AddComponent<Image>();
        bg.color = new Color(0.05f, 0.05f, 0.08f, 0.97f);

        // Cabecera
        var backTop = CreateButton("BackTopButton", panel.transform, "←", new Color(0.2f, 0.2f, 0.25f, 1f));
        SetRect(backTop, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(60, 50), new Vector2(20, -20));

        var title = CreateText("TitleText", panel.transform, "COLECCIÓN DE CARTAS", 40, TextAnchor.MiddleCenter);
        SetRect(title.gameObject, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(600, 50), new Vector2(0, -25));
        title.color = new Color(0.95f, 0.85f, 0.6f, 1f);
        title.fontStyle = FontStyle.Bold;

        var subtitle = CreateText("SubtitleText", panel.transform, "KAI: LA GRIETA", 20, TextAnchor.MiddleCenter);
        SetRect(subtitle.gameObject, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(400, 30), new Vector2(0, -70));

        var search = CreateInputField("SearchInput", panel.transform, "Buscar carta...");
        SetRect(search.gameObject, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(300, 40), new Vector2(-20, -25));

        string[] filters = { "TODO", "UNIDADES", "HECHIZOS", "RELIQUIAS", "COMÚN", "RARO", "ÉPICO", "LEGENDARIO" };
        for (int i = 0; i < filters.Length; i++)
        {
            var btn = CreateButton($"FilterPill_{i}", panel.transform, filters[i], new Color(0.15f, 0.15f, 0.2f, 1f));
            SetRect(btn, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(130, 36), new Vector2(20 + i * 140, -110));
        }

        var collectionGrid = CreateScrollGrid(
            "CollectionScroll",
            panel.transform,
            new Vector2(0, 0),
            new Vector2(0.75f, 1),
            new Vector2(20, 100),
            new Vector2(-10, -160),
            5,
            new Vector2(180, 240),
            new Vector2(20, 20),
            new Vector4(10, 10, 10, 10),
            "CollectionGrid"
        );

        var pagePrev = CreateButton("PrevPageButton", panel.transform, "<", new Color(0.2f, 0.2f, 0.2f, 1f));
        SetRect(pagePrev, new Vector2(0.375f, 0), new Vector2(0.375f, 0), new Vector2(0.5f, 0), new Vector2(40, 40), new Vector2(-80, 70));
        var pageText = CreateText("PageText", panel.transform, "Página 1 / 4", 20, TextAnchor.MiddleCenter);
        SetRect(pageText.gameObject, new Vector2(0.375f, 0), new Vector2(0.375f, 0), new Vector2(0.5f, 0), new Vector2(140, 40), new Vector2(0, 70));
        var pageNext = CreateButton("NextPageButton", panel.transform, ">", new Color(0.2f, 0.2f, 0.2f, 1f));
        SetRect(pageNext, new Vector2(0.375f, 0), new Vector2(0.375f, 0), new Vector2(0.5f, 0), new Vector2(40, 40), new Vector2(80, 70));

        // Panel derecho Estadísticas
        var statsPanel = CreateUIObject("StatsPanel", panel.transform);
        SetRect(statsPanel, new Vector2(0.75f, 0), new Vector2(1, 1), new Vector2(0.5f, 0.5f), new Vector2(-20, -40), new Vector2(0, 0));
        var statsBg = statsPanel.AddComponent<Image>();
        statsBg.color = new Color(0.08f, 0.08f, 0.12f, 0.9f);

        var statsTitle = CreateText("StatsTitle", statsPanel.transform, "ESTADÍSTICAS", 26, TextAnchor.MiddleCenter);
        SetRect(statsTitle.gameObject, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(300, 40), new Vector2(0, -15));

        var curveRoot = CreateUIObject("ManaCurve", statsPanel.transform);
        SetRect(curveRoot, new Vector2(0.5f, 0.55f), new Vector2(0.5f, 0.55f), new Vector2(0.5f, 0.5f), new Vector2(300, 100), Vector2.zero);
        var curveBars = new Image[6];
        for (int i = 0; i < 6; i++)
        {
            var bar = CreateUIObject($"ManaBar_{i + 1}", curveRoot.transform);
            SetRect(bar, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0.5f, 0), new Vector2(24, 40), new Vector2(20 + i * 44, 20));
            var barImg = bar.AddComponent<Image>();
            barImg.color = new Color(0.8f, 0.6f, 0.2f);
            curveBars[i] = barImg;

            var lbl = CreateText($"ManaLabel_{i + 1}", curveRoot.transform, (i + 1).ToString() + (i == 5 ? "+" : ""), 14, TextAnchor.MiddleCenter);
            SetRect(lbl.gameObject, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0.5f, 0), new Vector2(30, 20), new Vector2(20 + i * 44, 0));
        }

        var totalText = CreateText("TotalText", statsPanel.transform, "Total: 0 / 360", 22, TextAnchor.MiddleCenter);
        SetRect(totalText.gameObject, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(300, 40), new Vector2(0, 60));

        var addDeckBtn = CreateButton("AddToDeckButton", panel.transform, "AÑADIR AL MAZO", new Color(0.15f, 0.45f, 0.2f, 1f));
        SetRect(addDeckBtn, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(220, 50), new Vector2(20, 20));

        var createDeckBtn = CreateButton("CreateDeckButton", panel.transform, "CREAR MAZO", new Color(0.75f, 0.4f, 0.15f, 1f));
        SetRect(createDeckBtn, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(220, 50), new Vector2(0, 20));

        var backBtn = CreateButton("BackButton", panel.transform, "VOLVER", new Color(0.25f, 0.25f, 0.3f, 1f));
        SetRect(backBtn, new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0), new Vector2(180, 50), new Vector2(-20, 20));

        var collectionUI = panel.AddComponent<CollectionUI>();
        var so = new SerializedObject(collectionUI);
        so.FindProperty("collectionGrid").objectReferenceValue = collectionGrid;
        so.FindProperty("searchInput").objectReferenceValue = search;
        so.FindProperty("pageText").objectReferenceValue = pageText;
        so.FindProperty("prevPageButton").objectReferenceValue = pagePrev.GetComponent<Button>();
        so.FindProperty("nextPageButton").objectReferenceValue = pageNext.GetComponent<Button>();
        so.FindProperty("manaCurveBars").arraySize = 6;
        for (int i = 0; i < 6; i++)
            so.FindProperty("manaCurveBars").GetArrayElementAtIndex(i).objectReferenceValue = curveBars[i];
        so.FindProperty("totalText").objectReferenceValue = totalText;
        so.FindProperty("addToDeckButton").objectReferenceValue = addDeckBtn.GetComponent<Button>();
        so.FindProperty("createDeckButton").objectReferenceValue = createDeckBtn.GetComponent<Button>();
        so.FindProperty("backButton").objectReferenceValue = backBtn.GetComponent<Button>();
        so.ApplyModifiedProperties();

        Selection.activeGameObject = panel;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[KAI] PanelColeccion creado. Asigna cardButtonPrefab en CollectionUI (Inspector).");
        BuilderStyleUtility.ApplyStyle(panel);
    }

    // --- Helpers ---
    private static GameObject CreateUIObject(string name, Transform parent) { var go = new GameObject(name, typeof(RectTransform)); go.transform.SetParent(parent, false); return go; }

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
        colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1f);
        colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
        btn.colors = colors;
        var txt = CreateText("Label", go.transform, label, 22, TextAnchor.MiddleCenter);
        Stretch(txt.gameObject);
        txt.fontStyle = FontStyle.Bold;
        return go;
    }

    private static Transform CreateScrollGrid(string scrollName, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, int columns, Vector2 cellSize, Vector2 spacing, Vector4 padding, string contentName)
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
        grid.padding = new RectOffset(Mathf.RoundToInt(padding.x), Mathf.RoundToInt(padding.y), Mathf.RoundToInt(padding.z), Mathf.RoundToInt(padding.w));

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