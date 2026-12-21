using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using System.IO;

public class MulliganCardPrefabBuilder : EditorWindow
{
    [MenuItem("Tools/KAI/Build Mulligan Card Prefab")]
    public static void BuildMulliganCardPrefab()
    {
        var root = new GameObject("MulliganCard", typeof(RectTransform));
        var rootRT = root.GetComponent<RectTransform>();
        rootRT.sizeDelta = new Vector2(260, 380);

        var cardUI = root.AddComponent<MulliganCardUI>();

        var cardRoot = new GameObject("CardRoot", typeof(RectTransform));
        cardRoot.transform.SetParent(root.transform, false);
        var cardRootRT = cardRoot.GetComponent<RectTransform>();
        cardRootRT.anchorMin = new Vector2(0, 1);
        cardRootRT.anchorMax = new Vector2(1, 1);
        cardRootRT.pivot = new Vector2(0.5f, 1);
        cardRootRT.sizeDelta = new Vector2(0, 320);
        cardRootRT.anchoredPosition = Vector2.zero;

        var cardBg = cardRoot.AddComponent<Image>();
        cardBg.color = new Color(0.1f, 0.1f, 0.15f, 1f);

        var cardView = cardRoot.AddComponent<CardView>();

        var nameText = CreateText("NameText", cardRoot.transform, "Nombre", 20, TextAnchor.MiddleCenter);
        SetRect(nameText.gameObject, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(220, 30), new Vector2(0, 10));

        var costText = CreateText("CostText", cardRoot.transform, "1", 24, TextAnchor.MiddleCenter);
        SetRect(costText.gameObject, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(40, 40), new Vector2(10, -10));

        var frameGO = new GameObject("FrameImage", typeof(RectTransform));
        frameGO.transform.SetParent(cardRoot.transform, false);
        var frameImg = frameGO.AddComponent<Image>();
        frameImg.color = Color.white;
        SetRect(frameGO, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

        var factionTintGO = new GameObject("FactionTint", typeof(RectTransform));
        factionTintGO.transform.SetParent(cardRoot.transform, false);
        var factionTint = factionTintGO.AddComponent<Image>();
        factionTint.color = new Color(1, 1, 1, 0.2f);
        SetRect(factionTintGO, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

        cardView.nameText = nameText;
        cardView.costText = costText;
        cardView.backgroundImage = cardBg;

        var toggleGO = new GameObject("ToggleButton", typeof(RectTransform));
        toggleGO.transform.SetParent(root.transform, false);
        var toggleRT = toggleGO.GetComponent<RectTransform>();
        toggleRT.anchorMin = new Vector2(0.5f, 0);
        toggleRT.anchorMax = new Vector2(0.5f, 0);
        toggleRT.pivot = new Vector2(0.5f, 0);
        toggleRT.sizeDelta = new Vector2(200, 44);
        toggleRT.anchoredPosition = new Vector2(0, 6);

        var toggleImg = toggleGO.AddComponent<Image>();
        toggleImg.color = new Color(0.15f, 0.4f, 0.2f, 1f);

        var toggleBtn = toggleGO.AddComponent<Button>();

        var toggleLabel = CreateText("Label", toggleGO.transform, "MANTENER", 18, TextAnchor.MiddleCenter);
        Stretch(toggleLabel.gameObject);
        toggleLabel.fontStyle = FontStyle.Bold;

        cardUI.cardView = cardView;
        cardUI.toggleButton = toggleBtn;
        cardUI.toggleLabel = toggleLabel;
        cardUI.toggleBackground = toggleImg;

        // Aplicar estilos si existe UIStyleConfig
        var config = BuilderStyleUtility.GetConfig();
        if (config != null)
        {
            if (config.mulliganBtnKeep != null) { toggleImg.sprite = config.mulliganBtnKeep; toggleImg.color = Color.white; }
            if (config.mulliganCardFrame != null) { frameImg.sprite = config.mulliganCardFrame; frameImg.color = Color.white; }
        }

        string dir = "Assets/Prefabs";
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

        string path = $"{dir}/MulliganCardPrefab.prefab";
        PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);

        AssetDatabase.Refresh();
        Debug.Log($"[KAI] Prefab creado en {path}. Asígnalo en MulliganUI.mulliganCardPrefab.");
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
        txt.raycastTarget = false;
        return txt;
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