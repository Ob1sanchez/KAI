using UnityEngine;
using System;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public PlayerState Player1 { get; private set; }
    public PlayerState Player2 { get; private set; }

    public event Action<int> OnManaChanged;
    public event Action<int> OnTurnStarted;
    public event Action<int> OnCoreEnergyChanged;
    public event Action<int> OnGameOver;
    public event Action OnBoardUpdated;
    public event Action OnMulliganPhaseStarted;
    public event Action OnMulliganCompleted;
    public event Action OnMulliganSelectionChanged;

    [Header("Configuración del Núcleo")]
    public int CoreEnergy = 0;
    public const int MaxCoreEnergy = 10; // GDD: 10
    public bool IsGameOver { get; private set; } = false;

    // --- Estado de Mulligan ---
    public bool IsMulliganPhase { get; private set; } = false;
    private List<CardInstance> mulliganCards = new List<CardInstance>();

    public Faction SelectedFaction { get; private set; } = Faction.Red_Ash;

    // --- NUEVO: Lista de artefactos pasivos activos ---
    public List<CardInstance> ActivePassives { get; private set; } = new List<CardInstance>();

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    private void Start()
    {
        Debug.Log("[GameManager] Start ejecutado. Instance = " + (Instance != null));
    }

    public void StartNewGameWithFaction(Faction faction)
    {
        Debug.Log($"[GameManager] StartNewGameWithFaction({faction})");

        SelectedFaction = faction;
        Player1 = new PlayerState(1);
        Player2 = new PlayerState(2);
        ActivePassives.Clear();
        CoreEnergy = 0;
        OnCoreEnergyChanged?.Invoke(CoreEnergy);

        CardLibrary library = ScriptableObject.CreateInstance<CardLibrary>();
        List<CardData> factionCards = library.CreateCardsForFaction(faction);

        for (int i = 0; i < 40; i++)
        {
            Player1.Deck.Add(factionCards[UnityEngine.Random.Range(0, factionCards.Count)]);
            Player2.Deck.Add(factionCards[UnityEngine.Random.Range(0, factionCards.Count)]);
        }

        for (int i = 0; i < 5; i++)
        {
            DrawCardToHand(Player1);
            DrawCardToHand(Player2);
        }

        Debug.Log($"[GameManager] Manos iniciales: P1={Player1.Hand.Count}, P2={Player2.Hand.Count}");
        StartMulliganPhase();
    }

    private void DrawCardToHand(PlayerState player)
    {
        if (player.Deck.Count > 0)
        {
            var data = player.Deck[0];
            player.Deck.RemoveAt(0);
            player.Hand.Add(new CardInstance(data));
        }
    }

    private void StartMulliganPhase()
    {
        IsMulliganPhase = true;
        mulliganCards.Clear();
        OnMulliganPhaseStarted?.Invoke();
        OnMulliganSelectionChanged?.Invoke();
        Debug.Log("[GameManager] Fase de Mulligan iniciada.");
    }

    public void ToggleMulliganCard(CardInstance card)
    {
        if (!IsMulliganPhase) return;

        if (mulliganCards.Contains(card))
            mulliganCards.Remove(card);
        else if (mulliganCards.Count < 3)
            mulliganCards.Add(card);

        OnMulliganSelectionChanged?.Invoke();
    }

    public int GetMulliganSelectedCount() => mulliganCards.Count;

    public void ConfirmMulligan()
    {
        if (!IsMulliganPhase) return;

        foreach (var card in mulliganCards)
        {
            Player1.Hand.Remove(card);
            Player1.Deck.Add(card.Data);
        }

        for (int i = 0; i < mulliganCards.Count; i++)
            DrawCardToHand(Player1);

        ShuffleDeck(Player1.Deck);

        IsMulliganPhase = false;
        mulliganCards.Clear();
        OnMulliganCompleted?.Invoke();
        OnMulliganSelectionChanged?.Invoke();

        Debug.Log($"[GameManager] Mulligan completado. Mano final: {Player1.Hand.Count} cartas.");

        TurnManager turnManager = FindAnyObjectByType<TurnManager>();
        if (turnManager != null) turnManager.BeginGame();
    }

    private void ShuffleDeck(List<CardData> deck)
    {
        for (int i = deck.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            CardData temp = deck[i];
            deck[i] = deck[j];
            deck[j] = temp;
        }
    }

    public PlayerState GetPlayer(int id) => id == 1 ? Player1 : Player2;

    public void NotifyManaChanged(int playerId) => OnManaChanged?.Invoke(playerId);
    public void NotifyTurnStarted(int playerId) => OnTurnStarted?.Invoke(playerId);

    public void ResetTurnLimits(int playerId)
    {
        var player = GetPlayer(playerId);
        if (player != null) player.HasPlayedUnitThisTurn = false;
    }

    public bool PlayCardToBoard(int playerId, CardInstance card)
    {
        if (IsGameOver || IsMulliganPhase) return false;
        var player = GetPlayer(playerId);
        if (player == null) return false;

        if (player.CurrentMana < card.Data.manaCost) return false;
        if (card.Data.cardType == CardType.Unit && player.HasPlayedUnitThisTurn) return false;

        player.CurrentMana -= card.Data.manaCost;
        OnManaChanged?.Invoke(playerId);
        player.Hand.Remove(card);

        if (card.Data.cardType == CardType.Unit)
        {
            player.Board.Add(card);
            player.HasPlayedUnitThisTurn = true;
            ApplyOnEnterEffect(player, card);
        }
        else if (card.Data.cardType == CardType.Spell)
        {
            ApplySpellEffect(playerId, card);
        }
        else if (card.Data.cardType == CardType.Artifact)
        {
            if (card.Data.isPassive)
            {
                ActivePassives.Add(card);
                ApplyPassiveEffect(player, card);
            }
            else if (card.Data.isEquipment)
            {
                if (player.Board.Count > 0)
                    player.Board[0].EquipArtifact(card);
            }
        }

        OnBoardUpdated?.Invoke();
        return true;
    }

    private void ApplyOnEnterEffect(PlayerState player, CardInstance card)
    {
        if (card.Data.hasBlast)
            Debug.Log($"[OnEnter] {card.Data.cardName} tiene Ráfaga (puede atacar este turno).");
    }

    private void ApplySpellEffect(int playerId, CardInstance card)
    {
        var player = GetPlayer(playerId);
        var rival = GetPlayer(playerId == 1 ? 2 : 1);

        if (card.Data.isSpellDamage)
        {
            if (rival.Board.Count > 0)
                rival.Board[0].TakeDamage(card.Data.spellDamage);
            else
                rival.Health -= card.Data.spellDamage;
            Debug.Log($"[Spell] {card.Data.cardName} hace {card.Data.spellDamage} daño.");
        }

        if (card.Data.isSpellHeal)
        {
            player.Health += card.Data.spellHeal;
            Debug.Log($"[Spell] {card.Data.cardName} cura {card.Data.spellHeal} HP.");
        }

        if (card.Data.isSpellRamp)
        {
            player.MaxMana += 1;
            player.CurrentMana += 1;
            OnManaChanged?.Invoke(playerId);
            Debug.Log($"[Spell] {card.Data.cardName} aumenta maná máximo.");
        }

        if (card.Data.isSpellBuff)
        {
            if (player.Board.Count > 0)
                player.Board[0].AddTempAtk(card.Data.spellBuffAtk);
            Debug.Log($"[Spell] {card.Data.cardName} da +{card.Data.spellBuffAtk} ATK temporal.");
        }
    }

    private void ApplyPassiveEffect(PlayerState player, CardInstance artifact)
    {
        Debug.Log($"[Passive] {artifact.Data.cardName} activado (efecto continuo).");
    }

    public void OnEndTurn(int playerId)
    {
        var player = GetPlayer(playerId);
        if (player == null) return;

        foreach (var unit in player.Board)
            unit.ClearTempBuffs();

        Debug.Log($"[EndOfTurn] Jugador {playerId} limpia buffs temporales.");
    }

    public void OnUnitDestroyed(int playerId, CardInstance unit)
    {
        if (unit.EquippedArtifact != null)
        {
            Debug.Log($"[Artefacto] {unit.EquippedArtifact.Data.cardName} destruido con su unidad.");
            unit.UnequipArtifact();
        }

        AddCoreEnergy(1);
        Debug.Log($"[Núcleo] +1 Energía por muerte de unidad. Total: {CoreEnergy}/{MaxCoreEnergy}");
    }

    public void AddCoreEnergy(int amount)
    {
        Debug.Log($"[Núcleo] AddCoreEnergy({amount}) llamado. Antes={CoreEnergy}, desde:\n{System.Environment.StackTrace}");
        if (IsGameOver) return;
        CoreEnergy = Mathf.Min(CoreEnergy + amount, MaxCoreEnergy);
        OnCoreEnergyChanged?.Invoke(CoreEnergy);
        if (CoreEnergy >= MaxCoreEnergy) EndGameByCore();
    }

    private void EndGameByCore()
    {
        IsGameOver = true;
        int winner = Player1.Health > Player2.Health ? 1 : 2;
        if (Player1.Health == Player2.Health) winner = 0;
        OnGameOver?.Invoke(winner);
        Debug.Log($"[FIN DEL JUEGO] El Núcleo ha estallado. Ganador: Jugador {winner}");

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowPanel("PanelResultado");
            var resultUI = FindAnyObjectByType<PanelResultadoUI>();
            if (resultUI != null) resultUI.SetResult(winner);
        }
        else
        {
            Debug.LogWarning("[GameManager] UIManager.Instance es null.");
        }
    }
}