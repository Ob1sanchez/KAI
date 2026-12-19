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

    // --- Eventos de Mulligan ---
    public event Action OnMulliganPhaseStarted;
    public event Action OnMulliganCompleted;
    public event Action OnMulliganSelectionChanged; // <-- NUEVO

    [Header("Configuración del Núcleo")]
    public int CoreEnergy = 0;
    public const int MaxCoreEnergy = 20;
    public bool IsGameOver { get; private set; } = false;

    // --- Estado de Mulligan ---
    public bool IsMulliganPhase { get; private set; } = false;
    private List<CardInstance> mulliganCards = new List<CardInstance>();

    // --- Facción seleccionada ---
    public Faction SelectedFaction { get; private set; } = Faction.Red_Ash;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    private void Start()
    {
        Debug.Log("[GameManager] Start ejecutado. Instance = " + (Instance != null));
        // No arrancamos nada hasta que el jugador elija facción.
    }

    // --- NUEVO: Llamado desde DeckBuilderUI / selección de facción ---
    public void StartNewGameWithFaction(Faction faction)
    {
        Debug.Log($"[GameManager] StartNewGameWithFaction({faction})");

        SelectedFaction = faction;
        Player1 = new PlayerState(1);
        Player2 = new PlayerState(2);

        CardLibrary library = ScriptableObject.CreateInstance<CardLibrary>();
        List<CardData> factionCards = library.CreateRedAshCards(); // Por ahora solo Red_Ash

        // Mazo de 40 cartas para cada jugador
        for (int i = 0; i < 40; i++)
        {
            Player1.Deck.Add(factionCards[UnityEngine.Random.Range(0, factionCards.Count)]);
            Player2.Deck.Add(factionCards[UnityEngine.Random.Range(0, factionCards.Count)]);
        }

        // Mano inicial de 5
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

    // --- Mulligan ---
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

        OnMulliganSelectionChanged?.Invoke(); // <-- NUEVO: avisar a la UI
    }

    public int GetMulliganSelectedCount() => mulliganCards.Count; // <-- NUEVO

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
        }
        else if (card.Data.cardType == CardType.Spell)
        {
            if (card.Data.isSpellDamage)
            {
                var rival = GetPlayer(playerId == 1 ? 2 : 1);
                if (rival.Board.Count > 0)
                    rival.Board[0].TakeDamage(card.Data.spellDamage);
                else
                    rival.Health -= card.Data.spellDamage;
            }
            if (card.Data.isSpellHeal) player.Health += card.Data.spellHeal;
            if (card.Data.isSpellRamp)
            {
                player.MaxMana += 1;
                player.CurrentMana += 1;
                OnManaChanged?.Invoke(playerId);
            }
        }

        OnBoardUpdated?.Invoke();
        return true;
    }

    public void AddCoreEnergy(int amount)
    {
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
    }
}