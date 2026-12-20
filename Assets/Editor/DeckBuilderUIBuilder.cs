using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;

public class DeckBuilderUIBuilder : EditorWindow
{
    [MenuItem("Tools/KAI/Build DeckBuilder UI")]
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

        // 2. Crear el panel principal
        var panel = CreateUIObject("DeckBuilderPanel", canvas.transform);
        Stretch(panel);
        var panelImage = panel.AddComponent<Image>();
        panelImage.color = new Color(0.05f, 0.05f, 0.08f, 0.95f);

        // 3. Título
        var title = CreateText("TitleText", panel.transform, "CONSTRUIR MAZO", 48, TextAnchor.MiddleCenter);
        var titleRT = title.GetComponent<RectTransform>();
        titleRT.anchorMin = new Vector2(0, 1);
        titleRT.anchorMax = new Vector2(1, 1);
        titleRT.pivot = new Vector2(0.5f, 1);
        titleRT.sizeDelta = new Vector2(0, 80);
        titleRT.anchoredPosition = new Vector2(0, -20);

        // 4. FactionText
        var factionText = CreateText("FactionText", panel.transform, "Hijos de la Ceniza", 32, TextAnchor.MiddleLeft);
        var factionRT = factionText.GetComponent<RectTransform>();
        factionRT.anchorMin = new Vector2(0, 1);
        factionRT.anchorMax = new Vector2(0, 1);
        factionRT.pivot = new Vector2(0, 1);
        factionRT.sizeDelta = new Vector2(400, 50);
        factionRT.anchoredPosition = new Vector2(40, -120);

        // 5. CollectionGrid (con ScrollView)
        var scrollCollection = CreateScrollView("CollectionScroll", panel.transform, new Vector2(0, 0), new Vector2(0.6f, 1), new Vector2(40, -200), new Vector2(-20, 120));
        var collectionGrid = CreateGrid("CollectionGrid", scrollCollection, new Vector2(180, 240), new Vector2(20, 20));

        // 6. DeckList (con ScrollView)
        var scrollDeck = CreateScrollView("DeckScroll", panel.transform, new Vector2(0.6f, 0), new Vector2(1, 1), new Vector2(20, -200), new Vector2(-40, 120));
        var deckList = CreateVerticalList("DeckList", scrollDeck, new Vector2(100, 50), new Vector2(10, 10));

        // 7. DeckCountText
        var deckCount = CreateText("DeckCountText", panel.transform, "0/40", 36, TextAnchor.MiddleCenter);
        var deckCountRT = deckCount.GetComponent<RectTransform>();
        deckCountRT.anchorMin = new Vector2(0.6f, 1);
        deckCountRT.anchorMax = new Vector2(1, 1);
        deckCountRT.pivot = new Vector2(0.5f, 1);
        deckCountRT.sizeDelta = new Vector2(0, 50);
        deckCountRT.anchoredPosition = new Vector2(0, -120);

        // 8. Botones inferiores
        var saveBtn = CreateButton("SaveButton", panel.transform, "GUARDAR MAZO", new Color(0.2f, 0.5f, 0.2f, 1f));
        SetRect(saveBtn, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(300, 60), new Vector2(40, 40));

        var playBtn = CreateButton("PlayButton", panel.transform, "JUGAR", new Color(0.8f, 0.3f, 0.2f, 1f));
        SetRect(playBtn, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(300, 60), new Vector2(360, 40));

        var backBtn = CreateButton("BackButton", panel.transform, "VOLVER", new Color(0.3f, 0.3f, 0.35f, 1f));
        SetRect(backBtn, new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0), new Vector2(200, 60), new Vector2(-40, 40));

        // 9. Añadir DeckBuilderUI y asignar referencias
        var deckBuilder = panel.AddComponent<DeckBuilderUI>();
        var so = new SerializedObject(deckBuilder);
        so.FindProperty("collectionGrid").objectReferenceValue = collectionGrid;
        so.FindProperty("deckList").objectReferenceValue = deckList;
        so.FindProperty("deckCountText").objectReferenceValue = deckCount.GetComponent<Text>();
        so.FindProperty("factionText").objectReferenceValue = factionText.GetComponent<Text>();
        so.FindProperty("saveButton").objectReferenceValue = saveBtn.GetComponent<Button>();
        so.FindProperty("playButton").objectReferenceValue = playBtn.GetComponent<Button>();
        so.FindProperty("backButton").objectReferenceValue = backBtn.GetComponent<Button>();
        so.ApplyModifiedProperties();

        Selection.activeGameObject = panel;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[KAI] DeckBuilderPanel creado. Asigna el cardButtonPrefab en el DeckBuilderUI (Inspector).");
    }

    // ---------------- Helpers ----------------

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
        colors.highlightedColor = new Color(1.1f, 1.1f, 1.1f, 1f);
        colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
        btn.colors = colors;

        var txt = CreateText("Label", go.transform, label, 24, TextAnchor.MiddleCenter);
        Stretch(txt.gameObject);
        txt.fontStyle = FontStyle.Bold;

        return go;
    }

    private static Transform CreateScrollView(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        var scrollGO = CreateUIObject(name, parent);
        var rt = scrollGO.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;

        var scroll = scrollGO.AddComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.vertical = true;

        // Viewport
        var viewport = CreateUIObject("Viewport", scrollGO.transform);
        Stretch(viewport);
        var vpImage = viewport.AddComponent<Image>();
        vpImage.color = new Color(0, 0, 0, 0.2f);
        var vpMask = viewport.AddComponent<Mask>();
        vpMask.showMaskGraphic = false;

        // Content
        var content = CreateUIObject("Content", viewport.transform);
        var contentRT = content.GetComponent<RectTransform>();
        contentRT.anchorMin = new Vector2(0, 1);
        contentRT.anchorMax = new Vector2(1, 1);
        contentRT.pivot = new Vector2(0.5f, 1);
        contentRT.sizeDelta = new Vector2(0, 0);

        scroll.viewport = viewport.GetComponent<RectTransform>();
        scroll.content = contentRT;

        // Devolvemos el Content para que Grid/VerticalLayout lo use
        return content.transform;
    }

    private static Transform CreateGrid(string name, Transform parent, Vector2 cellSize, Vector2 spacing)
    {
        var go = CreateUIObject(name, parent);
        var grid = go.AddComponent<GridLayoutGroup>();
        grid.cellSize = cellSize;
        grid.spacing = spacing;
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 5;
        return go.transform;
    }

    private static Transform CreateVerticalList(string name, Transform parent, Vector2 cellSize, Vector2 spacing)
    {
        var go = CreateUIObject(name, parent);
        var vlg = go.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = spacing.y;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        // Añadir ContentSizeFitter para que el scroll funcione
        var fitter = go.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        return go.transform;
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