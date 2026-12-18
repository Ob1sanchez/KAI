using UnityEngine;
using UnityEngine.UI;

public class PlayerStatsUI : MonoBehaviour
{
    [Header("Identidad")]
    public Text playerNameText;
    public Text factionText;

    [Header("Vida")]
    public Text healthText;
    public Image healthBarFill; // Opcional: barra de vida (Image Type = Filled Horizontal)

    [Header("Maná")]
    public Text manaText;
    public Image[] manaCrystals = new Image[10]; // Array de 10 cristales
    public Color manaFullColor = new Color(0.3f, 0.7f, 1f);
    public Color manaEmptyColor = new Color(0.2f, 0.2f, 0.2f, 0.5f);

    [Header("Mazo y Cementerio")]
    public Text deckCountText;
    public Text graveyardCountText;

    [Header("Configuración")]
    public int playerId = 1; // <-- Aparece en el Inspector como "Player Id"

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnManaChanged += UpdateManaUI;
            GameManager.Instance.OnTurnStarted += UpdateHealthUI;
            UpdateStats();
        }
    }

    public void Setup(int id, string playerName, string faction)
    {
        playerId = id;
        if (playerNameText != null) playerNameText.text = playerName;
        if (factionText != null) factionText.text = faction;
        UpdateStats();
    }

    public void UpdateStats()
    {
        if (GameManager.Instance == null) return;
        UpdateHealthUI(playerId);
        UpdateManaUI(playerId);
        UpdateDeckAndGraveyard();
    }

    private void UpdateHealthUI(int id)
    {
        if (id != playerId) return;
        var player = GameManager.Instance.GetPlayer(playerId);
        if (player == null) return;

        if (healthText != null)
            healthText.text = $"{player.Health} / 30";

        if (healthBarFill != null)
            healthBarFill.fillAmount = Mathf.Clamp01((float)player.Health / 30f);
    }

    private void UpdateManaUI(int id)
    {
        if (id != playerId) return;
        var player = GameManager.Instance.GetPlayer(playerId);
        if (player == null) return;

        if (manaText != null)
            manaText.text = $"{player.CurrentMana} / {player.MaxMana}";

        for (int i = 0; i < manaCrystals.Length; i++)
        {
            if (manaCrystals[i] == null) continue;
            manaCrystals[i].color = (i < player.CurrentMana) ? manaFullColor : manaEmptyColor;
        }
    }

    private void UpdateDeckAndGraveyard()
    {
        var player = GameManager.Instance.GetPlayer(playerId);
        if (player == null) return;

        if (deckCountText != null)
            deckCountText.text = player.Deck.Count.ToString();

        // Cementerio aún no está implementado; mostramos 0
        if (graveyardCountText != null)
            graveyardCountText.text = "0";
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnManaChanged -= UpdateManaUI;
            GameManager.Instance.OnTurnStarted -= UpdateHealthUI;
        }
    }
}