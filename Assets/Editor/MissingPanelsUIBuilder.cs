using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;

public class MissingPanelsUIBuilder : EditorWindow
{
    [MenuItem("Tools/KAI/Build Missing Panels")]
    public static void BuildMissingPanels()
    {
        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("[MissingPanelsUIBuilder] No se encontró un Canvas en la escena. Crea uno primero.");
            return;
        }

        Transform canvasRoot = canvas.transform;

        // --- 1. PanelMenuPrincipal (maqueta KAI: LA GRIETA) ---
        CreateMenuPrincipal(canvasRoot);

        // --- 2. PanelResultado (Victoria / Derrota) ---
        CreatePanelResultado(canvasRoot);

        // --- 3. PanelPausa ---
        CreatePanelPausa(canvasRoot);

        // --- 4. PanelAjustes ---
        CreatePanelAjustes(canvasRoot);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Selection.activeGameObject = canvas.gameObject;
        Debug.Log("[MissingPanelsUIBuilder] 4 paneles creados: PanelMenuPrincipal, PanelResultado, PanelPausa, PanelAjustes.");
    }

    // ---------------- PANEL MENÚ PRINCIPAL ----------------
    private static void CreateMenuPrincipal(Transform parent)
    {
        var panel = CreatePanel("PanelMenuPrincipal", parent, new Color(0.08f, 0.06f, 0.05f, 1f));
        Stretch(panel);

        // Título
        var title = CreateText("TitleText", panel.transform, "KAI: LA GRIETA", 80, TextAnchor.MiddleCenter);
        SetRect(title, new Vector2(0.5f, 0.75f), new Vector2(0.5f, 0.75f), new Vector2(0.5f, 0.5f), new Vector2(900, 120), Vector2.zero);
        title.GetComponent<Text>().color = new Color(1f, 0.9f, 0.6f);

        // Botones (columna izquierda, como la maqueta)
        string[] labels = { "JUGAR", "MAZOS", "COLECCIÓN", "AJUSTES", "SALIR" };
        string[] names = { "PlayButton", "DecksButton", "CollectionButton", "SettingsButton", "QuitButton" };

        for (int i = 0; i < labels.Length; i++)
        {
            var btn = CreateButton(names[i], panel.transform, labels[i], new Color(0.25f, 0.2f, 0.15f, 0.95f));
            var rt = btn.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.15f, 0.55f - i * 0.1f);
            rt.anchorMax = new Vector2(0.15f, 0.55f - i * 0.1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(320, 70);
            rt.anchoredPosition = Vector2.zero;
        }

        // Núcleo decorativo central
        var core = CreatePanel("CoreDecor", panel.transform, new Color(0.3f, 0.6f, 0.9f, 0.6f));
        var coreRT = core.GetComponent<RectTransform>();
        coreRT.anchorMin = new Vector2(0.55f, 0.5f);
        coreRT.anchorMax = new Vector2(0.55f, 0.5f);
        coreRT.pivot = new Vector2(0.5f, 0.5f);
        coreRT.sizeDelta = new Vector2(300, 300);
        coreRT.anchoredPosition = Vector2.zero;
    }

    // ---------------- PANEL RESULTADO ----------------
    private static void CreatePanelResultado(Transform parent)
    {
        var panel = CreatePanel("PanelResultado", parent, new Color(0.05f, 0.05f, 0.07f, 0.95f));
        Stretch(panel);

        // Título Victoria/Derrota
        var title = CreateText("ResultTitle", panel.transform, "VICTORIA", 90, TextAnchor.MiddleCenter);
        SetRect(title, new Vector2(0.5f, 0.75f), new Vector2(0.5f, 0.75f), new Vector2(0.5f, 0.5f), new Vector2(800, 130), Vector2.zero);
        title.GetComponent<Text>().color = new Color(1f, 0.85f, 0.4f);

        // Subtítulo
        var sub = CreateText("ResultSubText", panel.transform, "PARTIDA COMPLETADA", 32, TextAnchor.MiddleCenter);
        SetRect(sub, new Vector2(0.5f, 0.62f), new Vector2(0.5f, 0.62f), new Vector2(0.5f, 0.5f), new Vector2(600, 60), Vector2.zero);

        // Botones
        var rematch = CreateButton("RematchButton", panel.transform, "REVANCHA", new Color(0.3f, 0.25f, 0.15f, 0.95f));
        SetRect(rematch, new Vector2(0.3f, 0.25f), new Vector2(0.3f, 0.25f), new Vector2(0.5f, 0.5f), new Vector2(260, 70), Vector2.zero);

        var continuar = CreateButton("ContinueButton", panel.transform, "CONTINUAR", new Color(0.45f, 0.35f, 0.15f, 0.95f));
        SetRect(continuar, new Vector2(0.5f, 0.25f), new Vector2(0.5f, 0.25f), new Vector2(0.5f, 0.5f), new Vector2(260, 70), Vector2.zero);

        var menu = CreateButton("MainMenuButton", panel.transform, "MENÚ PRINCIPAL", new Color(0.25f, 0.25f, 0.3f, 0.95f));
        SetRect(menu, new Vector2(0.7f, 0.25f), new Vector2(0.7f, 0.25f), new Vector2(0.5f, 0.5f), new Vector2(260, 70), Vector2.zero);
    }

    // ---------------- PANEL PAUSA ----------------
    private static void CreatePanelPausa(Transform parent)
    {
        var panel = CreatePanel("PanelPausa", parent, new Color(0.05f, 0.05f, 0.07f, 0.85f));
        Stretch(panel);

        var title = CreateText("PauseTitle", panel.transform, "PAUSA", 80, TextAnchor.MiddleCenter);
        SetRect(title, new Vector2(0.5f, 0.75f), new Vector2(0.5f, 0.75f), new Vector2(0.5f, 0.5f), new Vector2(600, 120), Vector2.zero);
        title.GetComponent<Text>().color = new Color(1f, 0.85f, 0.4f);

        string[] labels = { "CONTINUAR", "REINICIAR", "AJUSTES", "MENÚ PRINCIPAL" };
        string[] names = { "ContinueButton", "RestartButton", "SettingsButton", "MainMenuButton" };

        for (int i = 0; i < labels.Length; i++)
        {
            var btn = CreateButton(names[i], panel.transform, labels[i], new Color(0.25f, 0.2f, 0.15f, 0.95f));
            var rt = btn.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.55f - i * 0.1f);
            rt.anchorMax = new Vector2(0.5f, 0.55f - i * 0.1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(360, 70);
            rt.anchoredPosition = Vector2.zero;
        }
    }

    // ---------------- PANEL AJUSTES ----------------
    private static void CreatePanelAjustes(Transform parent)
    {
        var panel = CreatePanel("PanelAjustes", parent, new Color(0.05f, 0.05f, 0.07f, 0.95f));
        Stretch(panel);

        var title = CreateText("SettingsTitle", panel.transform, "AJUSTES", 80, TextAnchor.MiddleCenter);
        SetRect(title, new Vector2(0.5f, 0.82f), new Vector2(0.5f, 0.82f), new Vector2(0.5f, 0.5f), new Vector2(600, 120), Vector2.zero);
        title.GetComponent<Text>().color = new Color(1f, 0.85f, 0.4f);

        // Sección Audio
        var audioLabel = CreateText("AudioLabel", panel.transform, "AUDIO", 36, TextAnchor.MiddleLeft);
        SetRect(audioLabel, new Vector2(0.2f, 0.65f), new Vector2(0.2f, 0.65f), new Vector2(0f, 0.5f), new Vector2(200, 40), Vector2.zero);

        var volLabel = CreateText("VolumeLabel", panel.transform, "Volumen", 28, TextAnchor.MiddleLeft);
        SetRect(volLabel, new Vector2(0.2f, 0.58f), new Vector2(0.2f, 0.58f), new Vector2(0f, 0.5f), new Vector2(200, 40), Vector2.zero);

        var volSlider = CreateSlider("VolumeSlider", panel.transform, new Vector2(0.2f, 0.58f), new Vector2(0.2f, 0.58f), new Vector2(300, 30));

        var fxLabel = CreateText("EffectsLabel", panel.transform, "Efectos", 28, TextAnchor.MiddleLeft);
        SetRect(fxLabel, new Vector2(0.55f, 0.58f), new Vector2(0.55f, 0.58f), new Vector2(0f, 0.5f), new Vector2(200, 40), Vector2.zero);

        var fxSlider = CreateSlider("EffectsSlider", panel.transform, new Vector2(0.55f, 0.58f), new Vector2(0.55f, 0.58f), new Vector2(300, 30));

        // Sección Gráficos
        var gfxLabel = CreateText("GraphicsLabel", panel.transform, "GRÁFICOS", 36, TextAnchor.MiddleLeft);
        SetRect(gfxLabel, new Vector2(0.2f, 0.45f), new Vector2(0.2f, 0.45f), new Vector2(0f, 0.5f), new Vector2(250, 40), Vector2.zero);

        var qualityBtn = CreateButton("QualityButton", panel.transform, "ALTA", new Color(0.2f, 0.2f, 0.25f, 0.95f));
        SetRect(qualityBtn, new Vector2(0.7f, 0.45f), new Vector2(0.7f, 0.45f), new Vector2(0.5f, 0.5f), new Vector2(240, 50), Vector2.zero);

        // Sección Idioma
        var langLabel = CreateText("LanguageLabel", panel.transform, "IDIOMA", 36, TextAnchor.MiddleLeft);
        SetRect(langLabel, new Vector2(0.2f, 0.32f), new Vector2(0.2f, 0.32f), new Vector2(0f, 0.5f), new Vector2(200, 40), Vector2.zero);

        var langBtn = CreateButton("LanguageButton", panel.transform, "ESPAÑOL", new Color(0.2f, 0.2f, 0.25f, 0.95f));
        SetRect(langBtn, new Vector2(0.7f, 0.32f), new Vector2(0.7f, 0.32f), new Vector2(0.5f, 0.5f), new Vector2(240, 50), Vector2.zero);

        // Botones inferiores
        var backBtn = CreateButton("BackButton", panel.transform, "VOLVER", new Color(0.25f, 0.25f, 0.3f, 0.95f));
        SetRect(backBtn, new Vector2(0.35f, 0.1f), new Vector2(0.35f, 0.1f), new Vector2(0.5f, 0.5f), new Vector2(260, 60), Vector2.zero);

        var applyBtn = CreateButton("ApplyButton", panel.transform, "APLICAR", new Color(0.45f, 0.35f, 0.15f, 0.95f));
        SetRect(applyBtn, new Vector2(0.65f, 0.1f), new Vector2(0.65f, 0.1f), new Vector2(0.5f, 0.5f), new Vector2(260, 60), Vector2.zero);
    }

    // ---------------- HELPERS ----------------

    private static GameObject CreatePanel(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = color;
        go.AddComponent<CanvasGroup>();
        return go;
    }

    private static GameObject CreateText(string name, Transform parent, string content, int fontSize, TextAnchor alignment)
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
        txt.raycastTarget = false;
        return go;
    }

    private static GameObject CreateButton(string name, Transform parent, string label, Color bgColor)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = bgColor;
        var btn = go.AddComponent<Button>();
        var colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.1f, 1.1f, 1.1f, 1f);
        colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
        btn.colors = colors;

        var txt = CreateText("Label", go.transform, label, 26, TextAnchor.MiddleCenter);
        Stretch(txt);
        txt.GetComponent<Text>().fontStyle = FontStyle.Bold;

        return go;
    }

    private static GameObject CreateSlider(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size;
        rt.anchoredPosition = Vector2.zero;

        var slider = go.AddComponent<Slider>();
        // Background
        var bg = CreatePanel("Background", go.transform, new Color(0.15f, 0.15f, 0.2f, 1f));
        Stretch(bg);
        // Fill Area
        var fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(go.transform, false);
        Stretch(fillArea);
        var fill = CreatePanel("Fill", fillArea.transform, new Color(0.8f, 0.6f, 0.2f, 1f));
        Stretch(fill);
        // Handle
        var handle = CreatePanel("Handle", go.transform, Color.white);
        var handleRT = handle.GetComponent<RectTransform>();
        handleRT.sizeDelta = new Vector2(30, 30);

        // Asignar referencias al Slider
        var so = new SerializedObject(slider);
        so.FindProperty("m_FillRect").objectReferenceValue = fill.GetComponent<RectTransform>();
        so.FindProperty("m_HandleRect").objectReferenceValue = handleRT;
        so.ApplyModifiedProperties();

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