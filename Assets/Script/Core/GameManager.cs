using UnityEngine;
using System;
using System.Collections.Generic; // <-- CORRIGE: List<>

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

    [Header("Configuración del Núcleo")]
    public int CoreEnergy = 0;
    public const int MaxCoreEnergy = 20; // Temporal para pruebas (bajar a 10 en balance)
    
    public bool IsGameOver { get; private set; } = false;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    private void Start()
    {
        Debug.Log("[GameManager] Start ejecutado. Instance = " + (Instance != null));
        Player1 = new PlayerState(1);
        Player2 = new PlayerState(2);

        // --- NUEVO: Usar la CardLibrary para generar las cartas reales ---
        CardLibrary library = ScriptableObject.CreateInstance<CardLibrary>();
        List<CardData> testCards = library.CreateTestCards();

        // Repartir cartas aleatorias a ambos jugadores (mazo de 5 para pruebas)
        for (int i = 0; i < 5; i++)
        {
            // CORRIGE: Usamos UnityEngine.Random.Range explícitamente
            Player1.Deck.Add(testCards[UnityEngine.Random.Range(0, testCards.Count)]);
            Player2.Deck.Add(testCards[UnityEngine.Random.Range(0, testCards.Count)]);
        }
        // -------------------------------------------------------------

        RivalHandController rivalHand = FindAnyObjectByType<RivalHandController>();
        if (rivalHand != null) rivalHand.UpdateRivalHand(3);

        TurnManager turnManager = FindAnyObjectByType<TurnManager>();
        if (turnManager != null) turnManager.BeginGame();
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
        if (IsGameOver) return false;
        var player = GetPlayer(playerId);
        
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
            // --- EFECTOS DE HECHIZO ---
            if (card.Data.isSpellDamage)
            {
                var rival = GetPlayer(playerId == 1 ? 2 : 1);
                if (rival.Board.Count > 0)
                {
                    rival.Board[0].TakeDamage(card.Data.spellDamage);
                }
                else
                {
                    rival.Health -= card.Data.spellDamage;
                }
                Debug.Log($"[Hechizo] {card.Data.cardName} hace {card.Data.spellDamage} de daño.");
            }

            if (card.Data.isSpellHeal)
            {
                player.Health += card.Data.spellHeal;
                Debug.Log($"[Hechizo] {card.Data.cardName} cura {card.Data.spellHeal} de vida.");
            }

            if (card.Data.isSpellRamp)
            {
                player.MaxMana += 1;
                player.CurrentMana += 1;
                OnManaChanged?.Invoke(playerId);
                Debug.Log($"[Hechizo] {card.Data.cardName} aumenta el maná máximo.");
            }
                    // Añadir al historial
            if (ActionLog.Instance != null)
            {
                string playerName = playerId == 1 ? "Tú" : "El rival";
                ActionLog.Instance.AddEntry($"{playerName} jugó {card.Data.cardName}.");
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