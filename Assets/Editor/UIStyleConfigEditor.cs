using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
using System.Reflection;

public static class UIStyleConfigEditor
{
    private const string ConfigPath = "Assets/UI/Config/UIStyleConfig.asset";
    private const string ArtRoot = "Assets/Art/UI/";

    [MenuItem("Tools/UI/Refresh Style Config")]
    public static void RefreshStyleConfig()
    {
        if (!Directory.Exists("Assets/UI/Config")) Directory.CreateDirectory("Assets/UI/Config");

        var config = AssetDatabase.LoadAssetAtPath<UIStyleConfig>(ConfigPath);
        if (config == null)
        {
            config = ScriptableObject.CreateInstance<UIStyleConfig>();
            AssetDatabase.CreateAsset(config, ConfigPath);
            AssetDatabase.SaveAssets();
            Debug.Log("[UIStyleConfigEditor] UIStyleConfig creado en " + ConfigPath);
        }

        var map = new Dictionary<string, string>
        {
            { "buttonPrimaryNormal", "ui_global_button_primary_normal" },
            { "buttonPrimaryHover", "ui_global_button_primary_hover" },
            { "buttonPrimaryPressed", "ui_global_button_primary_pressed" },
            { "buttonPrimaryDisabled", "ui_global_button_primary_disabled" },
            { "buttonSecondaryNormal", "ui_global_button_secondary_normal" },
            { "buttonSecondaryHover", "ui_global_button_secondary_hover" },
            { "buttonSecondaryPressed", "ui_global_button_secondary_pressed" },
            { "buttonSecondaryDisabled", "ui_global_button_secondary_disabled" },

            { "framePanel", "ui_global_frame_panel" },
            { "frameHeader", "ui_global_frame_header" },
            { "frameButtonOrnament", "ui_global_frame_button" },
            { "checkboxOn", "ui_global_checkbox_on" },
            { "checkboxOff", "ui_global_checkbox_off" },

            { "barBg", "ui_global_bar_bg" },
            { "barFill", "ui_global_bar_fill" },
            { "sliderBg", "ui_global_slider_bg" },
            { "sliderFill", "ui_global_slider_fill" },
            { "sliderHandle", "ui_global_slider_handle" },

            { "iconMana", "ui_global_icon_mana" },
            { "iconCore", "ui_global_icon_core" },
            { "iconDeck", "ui_global_icon_deck" },
            { "iconGraveyard", "ui_global_icon_graveyard" },
            { "iconPause", "ui_board_pause_btn" },
            { "iconAttack", "ui_card_icon_attack" },
            { "iconHealth", "ui_card_icon_health" },
            { "iconCost", "ui_card_icon_cost" },

            { "bgMenu", "ui_menu_bg" },
            { "bgFactionSelection", "ui_faction_bg" },
            { "bgDeckBuilder", "ui_deckbuilder_bg" },
            { "bgMulligan", "ui_mulligan_bg" },
            { "bgBoard", "ui_board_bg" },
            { "bgResult", "ui_result_bg" },
            { "bgPause", "ui_pause_bg" },
            { "bgSettings", "ui_settings_bg" },

            { "bgArenaRed", "bg_arena_red" },
            { "bgArenaWhite", "bg_arena_white" },
            { "bgArenaBlue", "bg_arena_blue" },
            { "bgArenaGreen", "bg_arena_green" },

            { "factionCardRed", "ui_faction_card_red" },
            { "factionCardWhite", "ui_faction_card_white" },
            { "factionCardBlue", "ui_faction_card_blue" },
            { "factionCardGreen", "ui_faction_card_green" },
            { "factionCardSelectedGlow", "ui_faction_card_selected_glow" },

            { "factionArtRed", "ui_faction_art_red" },
            { "factionArtWhite", "ui_faction_art_white" },
            { "factionArtBlue", "ui_faction_art_blue" },
            { "factionArtGreen", "ui_faction_art_green" },

            { "factionIconRed", "ui_faction_icon_red" },
            { "factionIconWhite", "ui_faction_icon_white" },
            { "factionIconBlue", "ui_faction_icon_blue" },
            { "factionIconGreen", "ui_faction_icon_green" },

            { "cardCostBg", "ui_card_cost_bg" },

            { "cardFrameBase", "card_frame_base" },
            { "cardFrameUnit", "ui_card_frame_unit" },
            { "cardFrameSpell", "ui_card_frame_spell" },
            { "cardFrameArtifact", "ui_card_frame_artifact" },
            { "cardFrameEquipment", "ui_card_frame_equipment" },
            { "cardFramePassive", "ui_card_frame_passive" },

            { "cardBackRed", "card_back_red" },
            { "cardBackWhite", "card_back_white" },
            { "cardBackBlue", "card_back_blue" },
            { "cardBackGreen", "card_back_green" },

            { "portraitPlayer", "ui_portrait_player" },
            { "portraitRival", "ui_portrait_rival" },

            { "coreRingBase", "ui_board_core_ring_bg" },
            { "coreRingMask", "ui_board_core_ring_fill" },

            { "mulliganCardFrame", "ui_mulligan_card_frame" },
            { "mulliganCardGlowChange", "ui_mulligan_card_glow_change" },
            { "mulliganBtnKeep", "ui_mulligan_btn_keep" },
            { "mulliganBtnChange", "ui_mulligan_btn_change" },
            { "cardBg", "ui_card_bg" },
        };

        var type = typeof(UIStyleConfig);
        int updated = 0;
        var missing = new List<string>();

        foreach (var kvp in map)
        {
            var field = type.GetField(kvp.Key, BindingFlags.Public | BindingFlags.Instance);
            if (field == null) { missing.Add(kvp.Key + " (campo no existe)"); continue; }

            string path = FindSpritePath(kvp.Value);
            if (path != null)
            {
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (sprite != null) { field.SetValue(config, sprite); updated++; }
                else missing.Add(kvp.Value + " (no es Sprite)");
            }
            else missing.Add(kvp.Value + " (archivo no encontrado)");
        }

        EditorUtility.SetDirty(config);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"[UIStyleConfigEditor] Style config actualizado: {updated} sprites asignados, {missing.Count} faltantes.");
        foreach (var m in missing) Debug.LogWarning("[UIStyleConfigEditor] FALTA: " + m);
    }

    private static string FindSpritePath(string baseName)
    {
        if (!Directory.Exists(ArtRoot)) return null;
        var guids = AssetDatabase.FindAssets(baseName + " t:Sprite", new[] { ArtRoot });
        if (guids == null || guids.Length == 0) return null;
        return AssetDatabase.GUIDToAssetPath(guids[0]);
    }
}

[CustomEditor(typeof(UIStyleConfig))]
public class UIStyleConfigInspector : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.Space();
        if (GUILayout.Button("Refresh Style (Assets/Art/UI)", GUILayout.Height(30)))
            UIStyleConfigEditor.RefreshStyleConfig();
    }
}