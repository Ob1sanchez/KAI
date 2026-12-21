using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using System.IO;

public class DeckRowPrefabBuilder : EditorWindow
{
    [MenuItem("Tools/KAI/Build Deck Row Prefab")]
    public static void BuildDeckRowPrefab()
    {
        var root = new GameObject("DeckRow", typeof(RectTransform));
        var rootRT = root.GetComponent<RectTransform>();
        rootRT.sizeDelta = new Vector2(360, 50);

        var bg = root.AddComponent<Image>();
        bg.color = new Color(0.08f, 0.08f, 0.12f, 0.9f);

        var rowUI = root.AddComponent<DeckRowUI>();

        // Icono coste
        var costGO = CreateUIObject("CostIcon", root.transform);
        SetRect(costGO, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(40, 40), new Vector2(6, 0));
        var costImg = costGO.AddComponent<Image>();
        costImg.color = new Color(0.2f, 0.4f, 0.8f, 1f);
        var costText = CreateText("CostText", costGO.transform, "1", 22, TextAnchor.MiddleCenter);
        Stretch(costText.gameObject);

        // Nombre
        var nameText = CreateText("NameText", root.transform, "Nombre", 20, TextAnchor.MiddleLeft);
        SetRect(nameText.gameObject, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0, 0.5f), new Vector2(-140, 40), new Vector2(52, 0));

        // Miniatura de arte
        var artGO = CreateUIObject("ArtImage", root.transform);
        SetRect(artGO, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(60, 40), new Vector2(-60, 0));
        var artImg = artGO.AddComponent<Image>();
        artImg.color = new Color(0.1f, 0.1f, 0.15f, 1f);

        // Copias
        var copiesText = CreateText("CopiesText", root.transform, "x2", 18, TextAnchor.MiddleRight);
        SetRect(copiesText.gameObject, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(50, 40), new Vector2(-6, 0));

        // Botón quitar (toda la fila)
        var btn = root.AddComponent<Button>();
        btn.targetGraphic = bg;

        rowUI.costText = costText;
        rowUI.nameText = nameText;
        rowUI.copiesText = copiesText;
        rowUI.artImage = artImg;
        rowUI.removeButton = btn;

        string dir = "Assets/Prefabs";
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
        string path = $"{dir}/DeckRowPrefab.prefab";
        PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        AssetDatabase.Refresh();
        Debug.Log($"[KAI] DeckRowPrefab creado en {path}.");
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