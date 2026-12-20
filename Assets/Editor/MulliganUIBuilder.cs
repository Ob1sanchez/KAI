using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;

public class MulliganUIBuilder : EditorWindow
{
    [MenuItem("Tools/KAI/Build Mulligan UI (Maqueta)")]
    public static void BuildMulliganUI()
    {
        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("[MulliganUIBuilder] No hay Canvas en la escena.");
            return;
        }

        // Panel principal
        var panel = CreateUIObject("MulliganPanel", canvas.transform);
        Stretch(panel);
        var bg = panel.AddComponent<Image>();
        bg.color = new Color(0.04f, 0.04f, 0.06f, 0.95f);

        // Título
        var titleFrame = CreateUIObject("TitleFrame", panel.transform);
        SetRect(titleFrame, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(520, 70), new Vector2(0, -30));
        var titleFrameImg = titleFrame.AddComponent<Image>();
        titleFrameImg.color = new Color(0.12f, 0.1f, 0.08f, 1f);

        var title = CreateText("TitleText", titleFrame.transform, "MULLIGAN", 42, TextAnchor.MiddleCenter);
        Stretch(title.gameObject);
        title.fontStyle = FontStyle.Bold;
        title.color = new Color(0.95f, 0.85f, 0.6f, 1f);

        // Subtítulo
        var subtitle = CreateText("SubtitleText", panel.transform, "SELECCIONA LAS CARTAS QUE DESEAS CAMBIAR", 20, TextAnchor.MiddleCenter);
        SetRect(subtitle.gameObject, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(700, 30), new Vector2(0, -110));
        subtitle.color = new Color(0.85f, 0.85f, 0.85f, 1f);

        // Timer
        var timer = CreateText("TimerText", panel.transform, "Tiempo restante: 0:25", 18, TextAnchor.MiddleCenter);
        SetRect(timer.gameObject, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(300, 30), new Vector2(0, -150));
        timer.color = new Color(0.9f, 0.9f, 0.9f, 1f);

        // Contenedor de cartas (HorizontalLayoutGroup)
        var cardsContainer = CreateUIObject("CardsContainer", panel.transform);
        SetRect(cardsContainer, new Vector2(0.5f, 0.55f), new Vector2(0.5f, 0.55f), new Vector2(0.5f, 0.5f), new Vector2(1400, 460), Vector2.zero);
        var hlg = cardsContainer.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 30;
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.childControlWidth = false;
        hlg.childControlHeight = false;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;

        // Texto inferior
        var message = CreateText("MessageText", panel.transform, "Las cartas seleccionadas volverán al mazo", 18, TextAnchor.MiddleCenter);
        SetRect(message.gameObject, new Vector2(0.5f, 0.15f), new Vector2(0.5f, 0.15f), new Vector2(0.5f, 0.5f), new Vector2(600, 30), Vector2.zero);
        message.color = new Color(0.8f, 0.8f, 0.8f, 1f);

        // Botón CONFIRMAR
        var confirmBtn = CreateButton("ConfirmButton", panel.transform, "CONFIRMAR", new Color(0.8f, 0.55f, 0.15f, 1f));
        SetRect(confirmBtn, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(320, 64), new Vector2(0, 40));
        SetLabelColor(confirmBtn, new Color(1f, 0.9f, 0.6f, 1f), 26);

        // Añadir componente MulliganUI y asignar
        var mulliganUI = panel.AddComponent<MulliganUI>();
        var so = new SerializedObject(mulliganUI);

        SetObjectProperty(so, "confirmButton", confirmBtn.GetComponent<Button>());
        SetObjectProperty(so, "messageText", message);
        SetObjectProperty(so, "timerText", timer);
        SetObjectProperty(so, "cardsContainer", cardsContainer.transform);
        // mulliganCardPrefab se asigna manualmente (o lo creamos aparte)

        so.ApplyModifiedProperties();

        Selection.activeGameObject = panel;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[KAI] MulliganPanel creado. Asigna el mulliganCardPrefab en MulliganUI (Inspector).");
    }

    // ---------- Helpers ----------

    private static void SetObjectProperty(SerializedObject so, string propertyName, Object value)
    {
        var prop = so.FindProperty(propertyName);
        if (prop != null) prop.objectReferenceValue = value;
        else Debug.LogWarning($"[MulliganUIBuilder] Propiedad '{propertyName}' no encontrada en MulliganUI.");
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