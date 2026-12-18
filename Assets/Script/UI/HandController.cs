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
        handContainer = this.transform; 
        turnManager = FindAnyObjectByType<TurnManager>();

        if (turnManager != null)
        {
            // Escuchamos cuando el TurnManager actualice la mano
            turnManager.OnHandUpdated.AddListener(UpdateHandUI);
        }
        else
        {
            Debug.LogError("No se encontró el TurnManager para el HandController");
        }
    }

    private void UpdateHandUI(int playerId)
    {
        // Solo dibujamos las cartas si es nuestro turno (Jugador 1)
        if (playerId != 1 || GameManager.Instance == null || GameManager.Instance.Player1 == null) return;

        var player = GameManager.Instance.Player1;

        // Limpiamos los placeholders visuales (solo la primera vez)
        if (handContainer.childCount > 0 && handContainer.GetChild(0).GetComponent<CardView>() == null)
        {
            foreach (Transform child in handContainer)
            {
                Destroy(child.gameObject);
            }
        }

        // Instanciamos solo las cartas nuevas (para no borrar y recrear todo cada vez)
        // Para simplificar en esta fase, borramos todo y recreamos:
        foreach (Transform child in handContainer) { Destroy(child.gameObject); }

        foreach (var cardData in player.Hand)
        {
            GameObject newCardGO = Instantiate(cardPrefab, handContainer);
            CardView view = newCardGO.GetComponent<CardView>();
            
            if (view != null)
            {
                view.Setup(cardData);
            }
        }
    }

    private void OnDestroy()
    {
        if (turnManager != null)
            turnManager.OnHandUpdated.RemoveListener(UpdateHandUI);
    }
}