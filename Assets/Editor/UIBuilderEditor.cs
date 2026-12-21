// Assets/Editor/UIBuilderEditor.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;

public class UIBuilderEditor : EditorWindow
{
    [MenuItem("Tools/Build TCG UI")]
    public static void BuildTCGUI()
    {
        // --- 1. EventSystem ---
        if (Object.FindAnyObjectByType<EventSystem>() == null)
        {
            var esGO = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            Undo.RegisterCreatedObjectUndo(esGO, "Create EventSystem");
        }

        // --- 2. Canvas ---
        var canvasGO = new GameObject("KAI_Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Undo.RegisterCreatedObjectUndo(canvasGO, "Create Canvas");

        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        var root = CreateUIObject("Root", canvasGO.transform);
        Stretch(root);

        // --- FONDO ---
        var background = CreatePanel("Background", root.transform, new Color(0.08f, 0.08f, 0.1f, 1f));
        Stretch(background);

        // --- ZONA RIVAL (Top) ---
        var rivalZone = CreateUIObject("RivalZone", root.transform);
        var rivalRT = rivalZone.GetComponent<RectTransform>();
        rivalRT.anchorMin = new Vector2(0, 1);
        rivalRT.anchorMax = new Vector2(1, 1);
        rivalRT.pivot = new Vector2(0.5f, 1);
        rivalRT.sizeDelta = new Vector2(0, 320);
        rivalRT.anchoredPosition = Vector2.zero;

        var rivalPortrait = CreatePanel("RivalPortrait", rivalZone.transform, new Color(1f, 0.3f, 0.3f, 0.35f));
        var rivalPortraitRT = rivalPortrait.GetComponent<RectTransform>();
        rivalPortraitRT.anchorMin = new Vector2(0, 0);
        rivalPortraitRT.anchorMax = new Vector2(0, 1);
        rivalPortraitRT.pivot = new Vector2(0, 0.5f);
        rivalPortraitRT.sizeDelta = new Vector2(360, -40);
        rivalPortraitRT.anchoredPosition = new Vector2(20, 0);

        var rivalHand = CreateUIObject("RivalHand", rivalZone.transform);
        var rivalHandRT = rivalHand.GetComponent<RectTransform>();
        rivalHandRT.anchorMin = new Vector2(0.5f, 0.5f);
        rivalHandRT.anchorMax = new Vector2(0.5f, 0.5f);
        rivalHandRT.pivot = new Vector2(0.5f, 0.5f);
        rivalHandRT.sizeDelta = new Vector2(1100, 120);
        rivalHandRT.anchoredPosition = new Vector2(0, 140);
        var rivalHandHLG = rivalHand.AddComponent<HorizontalLayoutGroup>();
        rivalHandHLG.spacing = 20;
        rivalHandHLG.childAlignment = TextAnchor.MiddleCenter;
        rivalHandHLG.childForceExpandWidth = false;
        rivalHandHLG.childForceExpandHeight = true;
        rivalHandHLG.childControlWidth = true;
        rivalHandHLG.childControlHeight = true;
        rivalHand.AddComponent<RivalHandController>();

        var rivalBoard = CreateUIObject("RivalBoard", rivalZone.transform);
        var rivalBoardRT = rivalBoard.GetComponent<RectTransform>();
        rivalBoardRT.anchorMin = new Vector2(0.5f, 0.5f);
        rivalBoardRT.anchorMax = new Vector2(0.5f, 0.5f);
        rivalBoardRT.pivot = new Vector2(0.5f, 0.5f);
        rivalBoardRT.sizeDelta = new Vector2(1100, 220);
        rivalBoardRT.anchoredPosition = new Vector2(0, -20);
        var rivalBoardHLG = rivalBoard.AddComponent<HorizontalLayoutGroup>();
        rivalBoardHLG.spacing = 20;
        rivalBoardHLG.childAlignment = TextAnchor.MiddleCenter;
        rivalBoardHLG.childForceExpandWidth = false;
        rivalBoardHLG.childForceExpandHeight = true;
        rivalBoardHLG.childControlWidth = true;
        rivalBoardHLG.childControlHeight = true;

        var rivalUnitContainers = new Transform[5];
        for (int i = 0; i < 5; i++)
        {
            var slot = CreatePanel($"RivalSlot_{i}", rivalBoard.transform, new Color(1f, 0.5f, 0.5f, 0.25f));
            var le = slot.AddComponent<LayoutElement>();
            le.flexibleWidth = 1;
            le.minWidth = 150;
            var slotUI = slot.AddComponent<BoardSlotUI>();
            slotUI.slotIndex = i;
            slotUI.isPlayerBoard = false;
            var container = CreateUIObject("UnitContainer", slot.transform);
            Stretch(container);
            slotUI.unitContainer = container.transform;
            rivalUnitContainers[i] = container.transform;
        }

        // --- ZONA JUGADOR (Bottom) ---
        var playerZone = CreateUIObject("PlayerZone", root.transform);
        var playerRT = playerZone.GetComponent<RectTransform>();
        playerRT.anchorMin = new Vector2(0, 0);
        playerRT.anchorMax = new Vector2(1, 0);
        playerRT.pivot = new Vector2(0.5f, 0);
        playerRT.sizeDelta = new Vector2(0, 480);
        playerRT.anchoredPosition = Vector2.zero;

        var playerPortrait = CreatePanel("PlayerPortrait", playerZone.transform, new Color(0.3f, 0.5f, 1f, 0.35f));
        var playerPortraitRT = playerPortrait.GetComponent<RectTransform>();
        playerPortraitRT.anchorMin = new Vector2(0, 0);
        playerPortraitRT.anchorMax = new Vector2(0, 1);
        playerPortraitRT.pivot = new Vector2(0, 0.5f);
        playerPortraitRT.sizeDelta = new Vector2(360, -40);
        playerPortraitRT.anchoredPosition = new Vector2(20, 0);

        var playerBoard = CreateUIObject("PlayerBoard", playerZone.transform);
        var playerBoardRT = playerBoard.GetComponent<RectTransform>();
        playerBoardRT.anchorMin = new Vector2(0.5f, 1);
        playerBoardRT.anchorMax = new Vector2(0.5f, 1);
        playerBoardRT.pivot = new Vector2(0.5f, 1);
        playerBoardRT.sizeDelta = new Vector2(1100, 220);
        playerBoardRT.anchoredPosition = new Vector2(0, -10);
        var playerBoardHLG = playerBoard.AddComponent<HorizontalLayoutGroup>();
        playerBoardHLG.spacing = 20;
        playerBoardHLG.childAlignment = TextAnchor.MiddleCenter;
        playerBoardHLG.childForceExpandWidth = false;
        playerBoardHLG.childForceExpandHeight = true;
        playerBoardHLG.childControlWidth = true;
        playerBoardHLG.childControlHeight = true;

        for (int i = 0; i < 5; i++)
        {
            var slot = CreatePanel($"PlayerBoardSlot_{i}", playerBoard.transform, new Color(0.5f, 0.7f, 1f, 0.25f));
            var le = slot.AddComponent<LayoutElement>();
            le.flexibleWidth = 1;
            le.minWidth = 150;
            var slotUI = slot.AddComponent<BoardSlotUI>();
            slotUI.slotIndex = i;
            slotUI.isPlayerBoard = true;
            var container = CreateUIObject("UnitContainer", slot.transform);
            Stretch(container);
            slotUI.unitContainer = container.transform;
        }

        var playerHand = CreateUIObject("PlayerHand", playerZone.transform);
        var playerHandRT = playerHand.GetComponent<RectTransform>();
        playerHandRT.anchorMin = new Vector2(0.5f, 0);
        playerHandRT.anchorMax = new Vector2(0.5f, 0);
        playerHandRT.pivot = new Vector2(0.5f, 0);
        playerHandRT.sizeDelta = new Vector2(1300, 230);
        playerHandRT.anchoredPosition = new Vector2(0, 10);
        playerHand.AddComponent<HandFanLayout>();
        playerHand.AddComponent<HandController>();

        // --- ZONA CENTRAL ---
        var centerZone = CreateUIObject("CenterZone", root.transform);
        var centerRT = centerZone.GetComponent<RectTransform>();
        centerRT.anchorMin = new Vector2(0, 0);
        centerRT.anchorMax = new Vector2(1, 1);
        centerRT.offsetMin = new Vector2(0, 480);
        centerRT.offsetMax = new Vector2(0, -320);

        var coreContainer = CreateUIObject("CoreContainer", centerZone.transform);
        var coreContainerRT = coreContainer.GetComponent<RectTransform>();
        coreContainerRT.anchorMin = new Vector2(0.5f, 0.5f);
        coreContainerRT.anchorMax = new Vector2(0.5f, 0.5f);
        coreContainerRT.pivot = new Vector2(0.5f, 0.5f);
        coreContainerRT.sizeDelta = new Vector2(300, 300);
        coreContainerRT.anchoredPosition = Vector2.zero;

        var coreFillGO = CreateUIObject("CoreFill", coreContainer.transform);
        var coreFillRT = coreFillGO.GetComponent<RectTransform>();
        coreFillRT.anchorMin = new Vector2(0.5f, 0.5f);
        coreFillRT.anchorMax = new Vector2(0.5f, 0.5f);
        coreFillRT.pivot = new Vector2(0.5f, 0.5f);
        coreFillRT.sizeDelta = new Vector2(160, 160);
        var coreFillImage = coreFillGO.AddComponent<Image>();
        coreFillImage.color = new Color(0.3f, 0.7f, 1f, 1f);
        coreFillImage.type = Image.Type.Filled;
        coreFillImage.fillMethod = Image.FillMethod.Radial360;
        coreFillImage.fillOrigin = (int)Image.Origin360.Top;
        coreFillImage.fillAmount = 0f;

        var coreHoleGO = CreateUIObject("CoreHole", coreContainer.transform);
        var coreHoleRT = coreHoleGO.GetComponent<RectTransform>();
        coreHoleRT.anchorMin = new Vector2(0.5f, 0.5f);
        coreHoleRT.anchorMax = new Vector2(0.5f, 0.5f);
        coreHoleRT.pivot = new Vector2(0.5f, 0.5f);
        coreHoleRT.sizeDelta = new Vector2(90, 90);
        var coreHoleImage = coreHoleGO.AddComponent<Image>();
        coreHoleImage.color = new Color(0.08f, 0.08f, 0.1f, 1f);

        var coreTextGO = CreateText("CoreText", coreContainer.transform, "0/20", 42, TextAnchor.MiddleCenter);
        var coreTextRT = coreTextGO.GetComponent<RectTransform>();
        coreTextRT.anchorMin = new Vector2(0.5f, 0.5f);
        coreTextRT.anchorMax = new Vector2(0.5f, 0.5f);
        coreTextRT.pivot = new Vector2(0.5f, 0.5f);
        coreTextRT.sizeDelta = new Vector2(150, 80);
        coreTextRT.anchoredPosition = Vector2.zero;

        var nucleoGO = CreateText("Nucleo", coreContainer.transform, "EL NÚCLEO", 32, TextAnchor.MiddleCenter);
        var nucleoRT = nucleoGO.GetComponent<RectTransform>();
        nucleoRT.anchorMin = new Vector2(0.5f, 0.5f);
        nucleoRT.anchorMax = new Vector2(0.5f, 0.5f);
        nucleoRT.pivot = new Vector2(0.5f, 0.5f);
        nucleoRT.sizeDelta = new Vector2(250, 50);
        nucleoRT.anchoredPosition = new Vector2(0, -110);

        var coreRadialUI = coreContainer.AddComponent<CoreRadialUI>();
        var so = new SerializedObject(coreRadialUI);
        so.FindProperty("fillImage").objectReferenceValue = coreFillImage;
        so.FindProperty("coreText").objectReferenceValue = coreTextGO.GetComponent<Text>();
        so.ApplyModifiedProperties();

        var turnText = CreateText("TurnText", centerZone.transform, "TU TURNO", 36, TextAnchor.MiddleCenter);
        var turnRT = turnText.GetComponent<RectTransform>();
        turnRT.anchorMin = new Vector2(0.5f, 0.5f);
        turnRT.anchorMax = new Vector2(0.5f, 0.5f);
        turnRT.pivot = new Vector2(0.5f, 0.5f);
        turnRT.sizeDelta = new Vector2(300, 70);
        turnRT.anchoredPosition = new Vector2(-420, 0);
        turnText.GetComponent<Text>().color = new Color(1f, 0.95f, 0.6f, 1f);

        var endTurnBtn = CreateButton("EndTurnButton", centerZone.transform, "FIN DE TURNO", new Color(0.85f, 0.25f, 0.25f, 1f));
        var endTurnRT = endTurnBtn.GetComponent<RectTransform>();
        endTurnRT.anchorMin = new Vector2(0.5f, 0.5f);
        endTurnRT.anchorMax = new Vector2(0.5f, 0.5f);
        endTurnRT.pivot = new Vector2(0.5f, 0.5f);
        endTurnRT.sizeDelta = new Vector2(340, 110);
        endTurnRT.anchoredPosition = new Vector2(420, 0);

        // --- TURN TIMER TEXT (debajo de FIN DE TURNO) ---
        var turnTimerGO = CreateText("TurnTimerText", centerZone.transform, "0:00", 24, TextAnchor.MiddleCenter);
        var turnTimerRT = turnTimerGO.GetComponent<RectTransform>();
        turnTimerRT.anchorMin = new Vector2(0.5f, 0.5f);
        turnTimerRT.anchorMax = new Vector2(0.5f, 0.5f);
        turnTimerRT.pivot = new Vector2(0.5f, 0.5f);
        turnTimerRT.sizeDelta = new Vector2(200, 40);
        turnTimerRT.anchoredPosition = new Vector2(420, -80);
        var turnTimerTextComp = turnTimerGO.GetComponent<Text>();
        turnTimerTextComp.color = new Color(0.9f, 0.9f, 0.9f, 1f);

        var turnTimerUI = turnTimerGO.AddComponent<TurnTimerUI>();
        turnTimerUI.timerText = turnTimerTextComp;

        // --- Esquinas ---
        var surrenderBtn = CreateButton("SurrenderButton", root.transform, "RENDIRSE", new Color(0.4f, 0.4f, 0.45f, 0.9f));
        var surrenderRT = surrenderBtn.GetComponent<RectTransform>();
        surrenderRT.anchorMin = new Vector2(0, 1);
        surrenderRT.anchorMax = new Vector2(0, 1);
        surrenderRT.pivot = new Vector2(0, 1);
        surrenderRT.sizeDelta = new Vector2(160, 50);
        surrenderRT.anchoredPosition = new Vector2(20, -20);

        var settingsBtn = CreateButton("SettingsButton", root.transform, "AJUSTES", new Color(0.4f, 0.4f, 0.45f, 0.9f));
        var settingsRT = settingsBtn.GetComponent<RectTransform>();
        settingsRT.anchorMin = new Vector2(1, 1);
        settingsRT.anchorMax = new Vector2(1, 1);
        settingsRT.pivot = new Vector2(1, 1);
        settingsRT.sizeDelta = new Vector2(160, 50);
        settingsRT.anchoredPosition = new Vector2(-20, -20);

        // --- ActionLogPanel ---
        var logPanel = CreatePanel("ActionLogPanel", canvasGO.transform, new Color(0, 0, 0, 0.85f));
        var logPanelRT = logPanel.GetComponent<RectTransform>();
        logPanelRT.anchorMin = new Vector2(1, 0);
        logPanelRT.anchorMax = new Vector2(1, 0);
        logPanelRT.pivot = new Vector2(1, 0);
        logPanelRT.sizeDelta = new Vector2(350, 220);
        logPanelRT.anchoredPosition = new Vector2(-20, 20);

        var toggleBtn = CreateButton("ToggleButton", logPanel.transform, "Historial ▲", new Color(0.2f, 0.2f, 0.25f, 0.9f));
        var toggleRT = toggleBtn.GetComponent<RectTransform>();
        toggleRT.anchorMin = new Vector2(0, 1);
        toggleRT.anchorMax = new Vector2(1, 1);
        toggleRT.pivot = new Vector2(0.5f, 1);
        toggleRT.sizeDelta = new Vector2(0, 40);
        toggleRT.anchoredPosition = Vector2.zero;

        var logTextGO = CreateText("LogText", logPanel.transform, "", 16, TextAnchor.UpperLeft);
        var logTextRT = logTextGO.GetComponent<RectTransform>();
        logTextRT.anchorMin = new Vector2(0, 0);
        logTextRT.anchorMax = new Vector2(1, 1);
        logTextRT.offsetMin = new Vector2(10, 10);
        logTextRT.offsetMax = new Vector2(-10, -50);
        var logTextComp = logTextGO.GetComponent<Text>();
        logTextComp.horizontalOverflow = HorizontalWrapMode.Wrap;
        logTextComp.verticalOverflow = VerticalWrapMode.Truncate;

        var logUI = logPanel.AddComponent<ActionLogUI>();
        var soLog = new SerializedObject(logUI);
        soLog.FindProperty("logText").objectReferenceValue = logTextComp;
        soLog.FindProperty("toggleButton").objectReferenceValue = toggleBtn.GetComponent<Button>();
        soLog.FindProperty("panelRect").objectReferenceValue = logPanelRT;
        soLog.ApplyModifiedProperties();

        // --- Manager ---
        var managerGO = new GameObject("Manager");
        Undo.RegisterCreatedObjectUndo(managerGO, "Create Manager");
        managerGO.AddComponent<GameManager>();
        managerGO.AddComponent<TurnManager>();
        managerGO.AddComponent<CombatManager>();
        managerGO.AddComponent<ActionLog>();
        var bot = managerGO.AddComponent<DummyBot>();
        bot.rivalUnitPrefab = null;
        bot.rivalSlots = rivalUnitContainers;

        // --- UIController en el Canvas ---
        var uiController = canvasGO.AddComponent<UIController>();
        var soUI = new SerializedObject(uiController);
        soUI.FindProperty("turnText").objectReferenceValue = turnText.GetComponent<Text>();
        soUI.FindProperty("coreText").objectReferenceValue = coreTextGO.GetComponent<Text>();
        soUI.FindProperty("endTurnButton").objectReferenceValue = endTurnBtn.GetComponent<Button>();
        // Si UIController tiene campo turnTimerText, lo asignamos; si no, no pasa nada.
        var timerProp = soUI.FindProperty("turnTimerText");
        if (timerProp != null) timerProp.objectReferenceValue = turnTimerTextComp;
        soUI.ApplyModifiedProperties();

        Selection.activeGameObject = canvasGO;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[KAI] Escena reconstruida con UI completa v2.0. Asigna los Prefabs (Card_Prefab, Unidad) en HandController y DummyBot.");

        BuilderStyleUtility.ApplyStyle(canvasGO);
    }

    private static GameObject CreateUIObject(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private static GameObject CreatePanel(string name, Transform parent, Color color)
    {
        var go = CreateUIObject(name, parent);
        var img = go.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return go;
    }

    private static GameObject CreateText(string name, Transform parent, string content, int fontSize, TextAnchor alignment)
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
        return go;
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
        var txt = CreateText("Label", go.transform, label, 28, TextAnchor.MiddleCenter);
        Stretch(txt);
        txt.GetComponent<Text>().fontStyle = FontStyle.Bold;
        return go;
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