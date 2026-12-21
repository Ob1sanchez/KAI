using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [Header("Referencias UI")]
    public Text turnText;           
    public Text coreText; 
    public Text turnTimerText;          
    public Button endTurnButton;    

    private TurnManager turnManager;

    private void Start()
    {
        Debug.Log("[UIController] Start ejecutado");

        if (endTurnButton != null)
        {
            endTurnButton.onClick.RemoveAllListeners();
            endTurnButton.onClick.AddListener(() =>
            {
                Debug.Log("[UIController] FIN DE TURNO pulsado");
                var tm = FindAnyObjectByType<TurnManager>();
                if (tm != null) tm.EndTurn();
                else Debug.LogWarning("[UIController] TurnManager no encontrado.");
            });
        }

        turnManager = FindAnyObjectByType<TurnManager>();
        if (turnManager == null)
        {
            Debug.LogWarning("[UIController] TurnManager no encontrado. Reintentando en 0.1s...");
            Invoke(nameof(ReintentarConexion), 0.1f);
            return;
        }

        ConectarEventos();
    }

    private void ReintentarConexion()
    {
        turnManager = FindAnyObjectByType<TurnManager>();
        if (turnManager != null)
        {
            Debug.Log("[UIController] Reconexión exitosa.");
            ConectarEventos();
        }
    }

    private void ConectarEventos()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnCoreEnergyChanged += UpdateCoreUI;
            GameManager.Instance.OnTurnStarted += UpdateTurnUI;
            GameManager.Instance.OnGameOver += HandleGameOver;
        }
        else
        {
            Debug.LogError("[UIController] GameManager.Instance es null.");
        }

        if (turnManager != null)
        {
            turnManager.OnPhaseChanged.AddListener(UpdatePhaseUI);
            if (endTurnButton != null)
                endTurnButton.onClick.AddListener(() => turnManager.EndTurn());
        }
        else
        {
            Debug.LogError("[UIController] No se encontró TurnManager.");
        }

        // Forzar estado inicial de la UI
        UpdateCoreUI(0);
        UpdateTurnUI(1);
        UpdatePhaseUI(GamePhase.Action); // Forzamos Action para habilitar el botón si es turno del jugador
    }

    private void UpdateCoreUI(int energy)
    {
        if (coreText != null)
            coreText.text = $"{energy}/{GameManager.MaxCoreEnergy}";
    }

    private void UpdateTurnUI(int activePlayer)
        {
            if (turnText != null)
            {
                bool isPlayerTurn = (activePlayer == 1);
                string phase = (turnManager != null && turnManager.CurrentPhase == GamePhase.Action) ? " — Fase de Acción" : "";
                turnText.text = (isPlayerTurn ? "TU TURNO" : "TURNO DEL RIVAL") + phase;
                turnText.color = isPlayerTurn ? new Color(1f, 0.95f, 0.6f) : new Color(1f, 0.4f, 0.4f);
            }
        }

    private void UpdatePhaseUI(GamePhase phase)
    {
        if (endTurnButton != null && turnManager != null)
        {
            bool isPlayerTurn = turnManager.ActivePlayerID == 1;
            bool isActionPhase = phase == GamePhase.Action;
            bool gameActive = !GameManager.Instance.IsGameOver;

            endTurnButton.interactable = isPlayerTurn && isActionPhase && gameActive;
        }
    }

    private void HandleGameOver(int winner)
    {
        if (endTurnButton != null) endTurnButton.interactable = false;
        if (turnText != null)
        {
            if (winner == 1) { turnText.text = "¡VICTORIA!"; turnText.color = new Color(0.6f, 1f, 0.6f); }
            else if (winner == 2) { turnText.text = "DERROTA"; turnText.color = new Color(1f, 0.4f, 0.4f); }
            else { turnText.text = "EMPATE"; turnText.color = Color.gray; }
        }
        Debug.Log($"[UIController] Fin del juego. Ganador: {winner}");
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnCoreEnergyChanged -= UpdateCoreUI;
            GameManager.Instance.OnTurnStarted -= UpdateTurnUI;
            GameManager.Instance.OnGameOver -= HandleGameOver;
        }
        if (turnManager != null)
        {
            turnManager.OnPhaseChanged.RemoveListener(UpdatePhaseUI);
        }
    }
}