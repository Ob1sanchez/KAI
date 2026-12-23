using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using System.IO;

public class MulliganCardPrefabBuilder : EditorWindow
{
    [MenuItem("Tools/KAI/Build Mulligan Card Prefab")]
    public static void BuildMulliganCardPrefab()
    {
        // 1. Copiar Card_Prefab como base
        string cardPrefabPath = "Assets/Prefabs/Card_Prefab_id.prefab";
        string outputPath = "Assets/Prefabs/MulliganCardPrefab.prefab";

        if (!File.Exists(cardPrefabPath))
        {
            Debug.LogError("[MulliganCardPrefabBuilder] No existe Card_Prefab.prefab en Assets/Prefabs.");
            return;
        }

        if (!File.Exists(outputPath))
            AssetDatabase.CopyAsset(cardPrefabPath, outputPath);

        AssetDatabase.Refresh();

        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(outputPath);
        if (prefab == null)
        {
            Debug.LogError("[MulliganCardPrefabBuilder] No se pudo cargar MulliganCardPrefab.");
            return;
        }

        // 2. Abrir prefab en modo Prefab
        var prefabRoot = PrefabUtility.LoadPrefabContents(outputPath);
        var rootRT = prefabRoot.GetComponent<RectTransform>();
        if (rootRT == null) rootRT = prefabRoot.AddComponent<RectTransform>();

        // 3. Añadir MulliganCardUI
        var mulliganUI = prefabRoot.GetComponent<MulliganCardUI>();
        if (mulliganUI == null) mulliganUI = prefabRoot.AddComponent<MulliganCardUI>();

        // 4. Crear ToggleButton debajo de la carta
        var toggleGO = new GameObject("ToggleButton", typeof(RectTransform));
        toggleGO.transform.SetParent(prefabRoot.transform, false);
        var toggleRT = toggleGO.GetComponent<RectTransform>();
        toggleRT.anchorMin = new Vector2(0.5f, 0);
        toggleRT.anchorMax = new Vector2(0.5f, 0);
        toggleRT.pivot = new Vector2(0.5f, 0);
        toggleRT.sizeDelta = new Vector2(200, 44);
        toggleRT.anchoredPosition = new Vector2(0, 6);

        var toggleImg = toggleGO.AddComponent<Image>();
        toggleImg.color = new Color(0.15f, 0.4f, 0.2f, 1f);

        var toggleBtn = toggleGO.AddComponent<Button>();

        var toggleLabel = new GameObject("Label", typeof(RectTransform));
        toggleLabel.transform.SetParent(toggleGO.transform, false);
        var labelRT = toggleLabel.GetComponent<RectTransform>();
        labelRT.anchorMin = Vector2.zero;
        labelRT.anchorMax = Vector2.one;
        labelRT.offsetMin = Vector2.zero;
        labelRT.offsetMax = Vector2.zero;

        var txt = toggleLabel.AddComponent<Text>();
        txt.text = "MANTENER";
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = 18;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;
        txt.fontStyle = FontStyle.Bold;
        txt.raycastTarget = false;

        // 5. Asignar referencias
        var cardView = prefabRoot.GetComponent<CardView>();
        mulliganUI.cardView = cardView;
        mulliganUI.toggleButton = toggleBtn;
        mulliganUI.toggleLabel = txt;
        mulliganUI.toggleBackground = toggleImg;

        // 6. Aplicar estilo del UIStyleConfig si existe
        var config = BuilderStyleUtility.GetConfig();
        if (config != null)
        {
            if (config.mulliganBtnKeep != null)
            {
                toggleImg.sprite = config.mulliganBtnKeep;
                toggleImg.color = Color.white;
            }
            if (config.mulliganCardFrame != null)
            {
                var frame = prefabRoot.transform.Find("FrameImage")?.GetComponent<Image>();
                if (frame != null)
                {
                    frame.sprite = config.mulliganCardFrame;
                    frame.color = Color.white;
                }
            }
        }

        // 7. Guardar prefab
        PrefabUtility.SaveAsPrefabAsset(prefabRoot, outputPath);
        PrefabUtility.UnloadPrefabContents(prefabRoot);

        AssetDatabase.Refresh();
        Debug.Log($"[KAI] MulliganCardPrefab creado/actualizado en {outputPath}.");
    }
}