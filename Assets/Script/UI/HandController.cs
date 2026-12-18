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
        {
            turnManager.OnHandUpdated.AddListener(UpdateHandUI);
        }
        else
        {
            Debug.LogError("[HandController] No se encontró TurnManager.");
        }

        Invoke(nameof(ForzarDibujoInicial), 0.5f);
    }

    private void ForzarDibujoInicial()
    {
        Debug.Log("[HandController] Forzando dibujo inicial de la mano");
        UpdateHandUI(1);
    }

    private void UpdateHandUI(int playerId)
    {
        Debug.Log($"[HandController] UpdateHandUI({playerId}) llamado");

        if (playerId != 1 || GameManager.Instance == null || GameManager.Instance.Player1 == null) return;

        var player = GameManager.Instance.Player1;
        Debug.Log($"[HandController] Cartas en mano: {player.Hand.Count}");

        foreach (Transform child in handContainer) Destroy(child.gameObject);

        foreach (var cardData in player.Hand)
        {
            if (cardPrefab == null)
            {
                Debug.LogError("[HandController] cardPrefab es null!");
                continue;
            }

            GameObject newCardGO = Instantiate(cardPrefab, handContainer);
            CardView view = newCardGO.GetComponent<CardView>();
            if (view != null)
            {
                view.Setup(cardData);
                Debug.Log("[HandController] Carta instanciada: " + cardData.Data.cardName);
            }
            else
            {
                Debug.LogError("[HandController] El prefab instanciado no tiene CardView!");
            }
        }
    }

    private void OnDestroy()
    {
        if (turnManager != null)
            turnManager.OnHandUpdated.RemoveListener(UpdateHandUI);
    }
}