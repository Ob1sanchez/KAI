using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [Header("Referencias UI")]
    public Text turnText;           
    public Text coreText;           
    public Button endTurnButton;    

    private TurnManager turnManager;

    private void Start()
    {
        turnManager = FindAnyObjectByType<TurnManager>();
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnCoreEnergyChanged += UpdateCoreUI;
            GameManager.Instance.OnTurnStarted += UpdateTurnUI;
            GameManager.Instance.OnGameOver += HandleGameOver;
        }
        else
        {
            Debug.LogError("[UIController] GameManager.Instance es null en Start.");
        }
        
        if (turnManager != null)
        {
            turnManager.OnPhaseChanged.AddListener(UpdatePhaseUI);
            
            if (endTurnButton != null)
                endTurnButton.onClick.AddListener(() => turnManager.EndTurn());
        }
        else
        {
            Debug.LogError("[UIController] No se encontró TurnManager en la escena.");
        }

        UpdateCoreUI(0);
        UpdateTurnUI(1);
        UpdatePhaseUI(GamePhase.Start);
    }

    private void UpdateCoreUI(int energy)
    {
        if (coreText != null)
        {
            // CORREGIDO: GameManager.MaxCoreEnergy (sin .Instance)
            coreText.text = $"EL NÚCLEO\n{energy}/{GameManager.MaxCoreEnergy}";
        }
    }

    private void UpdateTurnUI(int activePlayer)
    {
        if (turnText != null)
        {
            bool isPlayerTurn = (activePlayer == 1);
            turnText.text = isPlayerTurn ? "TU TURNO" : "TURNO DEL RIVAL";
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
        if (endTurnButton != null) 
            endTurnButton.interactable = false;

        if (turnText != null)
        {
            if (winner == 1) 
            {
                turnText.text = "¡VICTORIA!";
                turnText.color = new Color(0.6f, 1f, 0.6f);
            }
            else if (winner == 2) 
            {
                turnText.text = "DERROTA";
                turnText.color = new Color(1f, 0.4f, 0.4f);
            }
            else 
            {
                turnText.text = "EMPATE";
                turnText.color = Color.gray;
            }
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