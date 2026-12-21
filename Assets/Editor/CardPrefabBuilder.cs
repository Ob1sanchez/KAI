using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using System.IO;

public class CardPrefabBuilder : EditorWindow
{
    [MenuItem("Tools/KAI/Build Card Prefab (Maqueta)")]
    public static void BuildCardPrefab()
    {
        var root = new GameObject("Card_Prefab", typeof(RectTransform));
        var rootRT = root.GetComponent<RectTransform>();
        rootRT.sizeDelta = new Vector2(320, 448);

        var cardView = root.AddComponent<CardView>();

        // Fondo
        var bg = CreateImage("Background", root.transform, new Color(0.08f, 0.08f, 0.12f, 1f));
        Stretch(bg.gameObject);

        // Arte
        var art = CreateImage("ArtImage", root.transform, Color.white);
        SetRect(art.gameObject, new Vector2(0.06f, 0.30f), new Vector2(0.94f, 0.86f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

        // Marco
        var frame = CreateImage("Frame", root.transform, Color.white);
        Stretch(frame.gameObject);

        // Badge de coste
        var costBadge = CreateImage("CostBadge", root.transform, new Color(0.15f, 0.45f, 0.85f, 1f));
        SetRect(costBadge.gameObject, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(56, 56), new Vector2(8, -8));

        var costText = CreateText("CostText", costBadge.transform, "4", 36, TextAnchor.MiddleCenter);
        Stretch(costText.gameObject);
        costText.fontStyle = FontStyle.Bold;
        costText.color = new Color(0.85f, 0.95f, 1f, 1f);

        var outline = costText.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0.04f, 0.16f, 0.3f, 0.9f);
        outline.effectDistance = new Vector2(2, -2);

        var shadow = costText.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0, 0, 0, 0.5f);
        shadow.effectDistance = new Vector2(0, -3);

        var costMana = CreateText("CostManaLabel", costBadge.transform, "MANA", 10, TextAnchor.MiddleCenter);
        SetRect(costMana.gameObject, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(56, 14), new Vector2(0, 2));
        costMana.color = new Color(1, 1, 1, 0.8f);

        // Icono de facción
        var factionIcon = CreateImage("FactionIcon", root.transform, new Color(1f, 0.4f, 0.1f, 1f));
        SetRect(factionIcon.gameObject, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(40, 40), new Vector2(-8, -8));

        // Banner del título
        var titleBanner = CreateImage("TitleBanner", root.transform, new Color(0.35f, 0.28f, 0.18f, 1f));
        SetRect(titleBanner.gameObject, new Vector2(0.05f, 0.60f), new Vector2(0.95f, 0.72f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

        var nameText = CreateText("NameText", titleBanner.transform, "VENGADOR DE LA CENIZA", 18, TextAnchor.MiddleCenter);
        Stretch(nameText.gameObject);
        nameText.fontStyle = FontStyle.Bold;
        nameText.color = new Color(0.95f, 0.85f, 0.6f, 1f);

        // Banda de tipo
        var typeBanner = CreateImage("TypeBanner", root.transform, new Color(0.18f, 0.15f, 0.1f, 0.95f));
        SetRect(typeBanner.gameObject, new Vector2(0.10f, 0.52f), new Vector2(0.90f, 0.59f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

        var typeText = CreateText("TypeText", typeBanner.transform, "UNIDAD — GUERRERO CENIZA", 12, TextAnchor.MiddleCenter);
        Stretch(typeText.gameObject);
        typeText.color = new Color(0.85f, 0.85f, 0.85f, 1f);

        // Fondo de descripción
        var descBg = CreateImage("DescriptionBg", root.transform, new Color(0.05f, 0.05f, 0.08f, 0.85f));
        SetRect(descBg.gameObject, new Vector2(0.08f, 0.18f), new Vector2(0.92f, 0.50f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

        var descText = CreateText("DescriptionText", descBg.transform, "Grito de Guerra: Inflige 3 de daño a un enemigo...", 14, TextAnchor.MiddleCenter);
        Stretch(descText.gameObject);
        descText.horizontalOverflow = HorizontalWrapMode.Wrap;
        descText.verticalOverflow = VerticalWrapMode.Truncate;
        descText.color = new Color(0.95f, 0.95f, 0.95f, 1f);

        // Badge de ataque
        var atkBadge = CreateImage("AttackBadge", root.transform, new Color(0.35f, 0.25f, 0.1f, 1f));
        SetRect(atkBadge.gameObject, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(56, 56), new Vector2(8, 8));

        var atkText = CreateText("AttackText", atkBadge.transform, "4", 30, TextAnchor.MiddleCenter);
        Stretch(atkText.gameObject);
        atkText.fontStyle = FontStyle.Bold;
        atkText.color = new Color(1f, 0.9f, 0.6f, 1f);

        // Badge de vida
        var hpBadge = CreateImage("HealthBadge", root.transform, new Color(0.4f, 0.1f, 0.1f, 1f));
        SetRect(hpBadge.gameObject, new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0), new Vector2(56, 56), new Vector2(-8, 8));

        var hpText = CreateText("HealthText", hpBadge.transform, "5", 30, TextAnchor.MiddleCenter);
        Stretch(hpText.gameObject);
        hpText.fontStyle = FontStyle.Bold;
        hpText.color = new Color(1f, 0.9f, 0.6f, 1f);

        // Footer
        var footer = CreateText("FooterText", root.transform, "KAI: LA GRIETA", 10, TextAnchor.MiddleCenter);
        SetRect(footer.gameObject, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(200, 16), new Vector2(0, 26));
        footer.color = new Color(1, 1, 1, 0.7f);

        // Tinte de facción
        var tint = CreateImage("FactionTint", root.transform, new Color(1, 1, 1, 0.0f));
        Stretch(tint.gameObject);

        // Asignar referencias públicas de CardView
        cardView.nameText = nameText;
        cardView.costText = costText;
        cardView.descriptionText = descText;
        cardView.attackText = atkText;
        cardView.healthText = hpText;
        cardView.typeText = typeText;
        cardView.backgroundImage = bg;

        // Asignar campos privados [SerializeField] vía SerializedObject
        var so = new SerializedObject(cardView);
        so.FindProperty("artImage").objectReferenceValue = art;
        so.FindProperty("frameImage").objectReferenceValue = frame;
        so.FindProperty("factionTint").objectReferenceValue = tint;
        so.FindProperty("factionIcon").objectReferenceValue = factionIcon;
        so.ApplyModifiedProperties();

        // Guardar prefab
        string dir = "Assets/Prefabs";
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
        string path = $"{dir}/Card_Prefab.prefab";
        PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        AssetDatabase.Refresh();
        Debug.Log($"[KAI] Card_Prefab creado en {path}.");
    }

    private static Image CreateImage(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return img;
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