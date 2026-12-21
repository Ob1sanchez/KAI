using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

public static class ApplyStyleToSceneEditor
{
    [MenuItem("Tools/UI/Apply Style To Scene")]
    public static void ApplyStyleToScene()
    {
        BuilderStyleUtility.EnsureLocator();
        var config = BuilderStyleUtility.GetConfig();
        if (config == null)
        {
            Debug.LogError("[ApplyStyleToScene] UIStyleConfig no encontrado. Ejecuta Tools > UI > Refresh Style Config.");
            return;
        }

        int applied = 0;

        // Aplicar a cada panel registrado en UIManager (o a todos los objetos bajo KAI_Canvas)
        foreach (var panelName in new[]
        {
            "PanelMenuPrincipal", "FactionSelectionPanel", "DeckBuilderPanel",
            "MulliganPanel", "PanelPartida", "PanelResultado", "PanelPausa", "PanelAjustes"
        })
        {
            var panel = GameObject.Find(panelName);
            if (panel == null) continue;

            BuilderStyleUtility.ApplyStyle(panel);
            applied++;
        }

        // Aplicar a los stats panels también
        foreach (var name in new[] { "PlayerStatsPanel", "RivalStatsPanel" })
        {
            var go = GameObject.Find(name);
            if (go != null) BuilderStyleUtility.ApplyStyle(go);
        }

        // Aplicar a las cartas/prefabs en escena si las hay
       foreach (var img in Object.FindObjectsByType<Image>(FindObjectsInactive.Include))
        {
            if (img == null) continue;
            if (img.name == "CoreFill" && config.coreRingMask != null)
            {
                img.sprite = config.coreRingMask;
                img.color = Color.white;
                img.type = Image.Type.Filled;
                img.fillMethod = Image.FillMethod.Radial360;
                img.fillOrigin = (int)Image.Origin360.Top;
                applied++;
            }
            if (img.name == "ManaBarFill" && config.barFill != null)
            {
                img.sprite = config.barFill;
                img.color = Color.white;
                img.type = Image.Type.Filled;
                img.fillMethod = Image.FillMethod.Horizontal;
                img.fillOrigin = (int)Image.OriginHorizontal.Left;
                applied++;
            }
            if (img.name == "ManaBarBg" && config.barBg != null)
            {
                img.sprite = config.barBg;
                img.color = Color.white;
                applied++;
            }
        }

        EditorUtility.SetDirty(Selection.activeGameObject != null ? Selection.activeGameObject : Object.FindAnyObjectByType<Canvas>().gameObject);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
        Debug.Log($"[ApplyStyleToScene] Estilos aplicados a {applied} paneles/imágenes.");
    }
}