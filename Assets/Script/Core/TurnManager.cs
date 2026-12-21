using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public enum GamePhase { Start, Draw, Action, Combat, End }

public class TurnManager : MonoBehaviour
{
    public GamePhase CurrentPhase { get; private set; }
    public int ActivePlayerID { get; private set; } = 1;

    public UnityEvent<GamePhase> OnPhaseChanged;
    public UnityEvent OnTurnEnded;
    public UnityEvent<int> OnHandUpdated;

    public static TurnManager InstanceRef { get; private set; }

    private void Awake() => InstanceRef = this;

    public void BeginGame()
    {
        Debug.Log("[TurnManager] BeginGame() llamado");
        StartTurn(ActivePlayerID);
    }

    public void StartTurn(int playerId)
    {
        Debug.Log($"[TurnManager] StartTurn({playerId}). Phase antes={CurrentPhase}");
        if (GameManager.Instance.IsGameOver) return;

        ActivePlayerID = playerId;
        var player = GameManager.Instance.GetPlayer(playerId);
        GameManager.Instance.ResetTurnLimits(playerId);

        ChangePhase(GamePhase.Start);
        player.RefillMana();

        foreach (var card in player.Board) card.IsTapped = false;

        GameManager.Instance.NotifyManaChanged(playerId);
        GameManager.Instance.NotifyTurnStarted(playerId);

        ChangePhase(GamePhase.Draw);
        DrawCard(player);

        ChangePhase(GamePhase.Action);

        if (playerId == 2)
            StartCoroutine(BotTurnRoutine());
    }

    private IEnumerator BotTurnRoutine()
    {
        yield return new WaitForSeconds(2f);

        var bot = GameManager.Instance.Player2;

        if (!bot.HasPlayedUnitThisTurn && bot.Board.Count < 2)
        {
            CardInstance cardToPlay = bot.Hand.Find(c =>
                (c.Data.cardType == CardType.Unit || c.Data.cardType == CardType.Spell) &&
                c.Data.manaCost <= bot.CurrentMana);

            if (cardToPlay != null)
            {
                if (cardToPlay.Data.cardType == CardType.Spell)
                {
                    // --- NUEVO: Hechizo Rápido / normal en turno del bot ---
                    bool played = GameManager.Instance.PlayCardToBoard(2, cardToPlay);
                    if (played) Debug.Log($"[Bot] Lanzó hechizo {cardToPlay.Data.cardName}");
                }
                else
                {
                    Transform emptySlot = null;
                    DummyBot dummyBot = FindAnyObjectByType<DummyBot>();
                    if (dummyBot != null && dummyBot.rivalSlots != null)
                    {
                        foreach (Transform slot in dummyBot.rivalSlots)
                        {
                            if (slot != null && slot.childCount == 0) { emptySlot = slot; break; }
                        }
                    }

                    if (emptySlot != null && GameManager.Instance.PlayCardToBoard(2, cardToPlay))
                    {
                        GameObject newUnit = Instantiate(dummyBot.rivalUnitPrefab, emptySlot);
                        UnitView view = newUnit.GetComponent<UnitView>();
                        if (view != null)
                        {
                            view.Setup(cardToPlay, false);
                            view.OnSummon();
                        }
                        Debug.Log($"[Bot] Ha jugado {cardToPlay.Data.cardName}.");
                    }
                }
            }
        }

        yield return new WaitForSeconds(1f);
        EndTurn();
    }

    private void DrawCard(PlayerState player)
    {
        if (player.Deck.Count > 0)
        {
            var data = player.Deck[0];
            player.Deck.RemoveAt(0);
            player.Hand.Add(new CardInstance(data));
            OnHandUpdated?.Invoke(player.PlayerID);
        }
    }

    public void EndTurn()
    {   
        Debug.Log($"[TurnManager] EndTurn llamado. Phase={CurrentPhase}, ActivePlayer={ActivePlayerID}");
        if (CurrentPhase != GamePhase.Action || GameManager.Instance.IsGameOver) return;

        ChangePhase(GamePhase.End);

        // --- NUEVO: Limpiar buffs temporales del jugador que termina ---
        GameManager.Instance.OnEndTurn(ActivePlayerID);

        // --- NUEVO: Núcleo +1 Energía al final de cada turno ---
        GameManager.Instance.AddCoreEnergy(1);

        int nextPlayer = ActivePlayerID == 1 ? 2 : 1;
        StartTurn(nextPlayer);
    }

    private void ChangePhase(GamePhase newPhase)
    {
        CurrentPhase = newPhase;
        OnPhaseChanged?.Invoke(newPhase);
    }
}