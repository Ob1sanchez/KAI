using UnityEngine;

public class HandController : MonoBehaviour
{
    [Header("Configuración")]
    public GameObject cardPrefab;
    public RectTransform playerBoardArea;

    private Transform handContainer;
    private TurnManager turnManager;

    private void Start()
    {
        Debug.Log("[HandController] Start ejecutado");
        handContainer = this.transform;
        turnManager = FindAnyObjectByType<TurnManager>();

        if (turnManager != null)
            turnManager.OnHandUpdated.AddListener(UpdateHandUI);
    }

    private void OnEnable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnMulliganPhaseStarted += OnMulliganStarted;
            GameManager.Instance.OnMulliganCompleted += OnMulliganCompleted;
        }
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnMulliganPhaseStarted -= OnMulliganStarted;
            GameManager.Instance.OnMulliganCompleted -= OnMulliganCompleted;
        }
    }

    private void OnMulliganStarted()
    {
        Debug.Log("[HandController] Fase de Mulligan: mostrando mano inicial.");
        UpdateHandUI(1);
    }

    private void OnMulliganCompleted()
    {
        Debug.Log("[HandController] Mulligan completado: actualizando mano final.");
        UpdateHandUI(1);
    }

    public void UpdateHandUI(int playerId)
    {
        if (playerId != 1 || GameManager.Instance == null || GameManager.Instance.Player1 == null) return;
        if (handContainer == null) handContainer = this.transform;

        // --- Validar cardPrefab ---
        if (cardPrefab == null)
        {
            Debug.LogError("[HandController] cardPrefab es NULL. Asígnalo en el Inspector.");
            return;
        }

        var player = GameManager.Instance.Player1;
        Debug.Log($"[HandController] Cartas en mano: {player.Hand.Count}");

        // Limpiar cartas existentes
        foreach (Transform child in handContainer) Destroy(child.gameObject);

        // Instanciar cartas
        foreach (var cardData in player.Hand)
        {
            GameObject newCardGO = Instantiate(cardPrefab, handContainer);
            CardView view = newCardGO.GetComponent<CardView>();
            if (view != null)
            {
                view.Setup(cardData);
                Debug.Log("[HandController] Carta instanciada: " + cardData.Data.cardName);
            }
            else
            {
                Debug.LogError("[HandController] El prefab instanciado NO tiene CardView en la raíz.");
            }
        }
    }
}