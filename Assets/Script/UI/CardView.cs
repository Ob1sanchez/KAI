using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CardView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    [Header("Textos y Fondo")]
    public Text nameText;
    public Text costText;
    public Image backgroundImage;

    [Header("Arte de Carta")]
    [SerializeField] private Image frameImage;
    [SerializeField] private Image factionTint;
    [SerializeField] private Color colorRojo = new Color(0.6f, 0f, 0f);
    [SerializeField] private Color colorAzul = new Color(0f, 0.2f, 0.6f);
    [SerializeField] private Color colorBlanco = new Color(0.9f, 0.9f, 0.9f);
    [SerializeField] private Color colorVerde = new Color(0f, 0.4f, 0.2f);

    private CardInstance cardInstance;
    private Transform originalParent;
    private CanvasGroup canvasGroup;
    private bool isPlayed = false;
    private bool isSelectedForMulligan = false;

    // --- Callback para DeckBuilder ---
    public System.Action<CardData> OnCardClicked;

    public void Setup(CardInstance instance)
    {
        if (instance == null || instance.Data == null)
        {
            Debug.LogWarning("[CardView] Setup recibió instancia nula.");
            return;
        }

        Debug.Log("[CardView] Setup ejecutado para " + instance.Data.cardName);

        cardInstance = instance;

        if (nameText != null) nameText.text = instance.Data.cardName;
        if (costText != null) costText.text = instance.Data.manaCost.ToString();

        // Asegurar que todos los Image de la carta reciban raycast
        Image[] images = GetComponentsInChildren<Image>(true);
        foreach (var img in images)
        {
            if (img != null) img.raycastTarget = true;
        }

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        canvasGroup.blocksRaycasts = true;
        canvasGroup.interactable = true;

        ApplyFactionColor(instance.Data.faction);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnManaChanged += UpdateVisualState;
            UpdateVisualState(GameManager.Instance.Player1 != null ? GameManager.Instance.Player1.PlayerID : 1);
        }
    }

    private void ApplyFactionColor(Faction faction)
    {
        Color c = Color.white;
        switch (faction)
        {
            case Faction.Red_Ash:       c = colorRojo; break;
            case Faction.Blue_Ethereal: c = colorAzul; break;
            case Faction.White_Order:   c = colorBlanco; break;
            case Faction.Green_Weavers: c = colorVerde; break;
            default:                    c = Color.gray; break;
        }
        if (factionTint != null) factionTint.color = c;
        if (frameImage != null) frameImage.color = c;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnManaChanged -= UpdateVisualState;
    }

    private void UpdateVisualState(int playerId)
    {
        if (playerId != 1 || cardInstance == null) return;
        var player = GameManager.Instance.Player1;
        if (player == null) return;

        bool canAfford = player.CurrentMana >= cardInstance.Data.manaCost;

        if (backgroundImage != null)
            backgroundImage.color = canAfford ? Color.white : new Color(0.4f, 0.4f, 0.4f);
        if (costText != null)
            costText.color = canAfford ? Color.cyan : Color.red;
    }

    // --- CLICK: Mulligan o DeckBuilder ---
    public void OnPointerClick(PointerEventData eventData)
    {
        if (GameManager.Instance == null) return;

        // Caso 1: Fase de Mulligan
        if (GameManager.Instance.IsMulliganPhase)
        {
            if (cardInstance == null) return;

            isSelectedForMulligan = !isSelectedForMulligan;
            GameManager.Instance.ToggleMulliganCard(cardInstance);

            if (frameImage != null)
            {
                frameImage.color = isSelectedForMulligan
                    ? new Color(0.6f, 1f, 0.6f)
                    : Color.white;
            }

            Debug.Log($"[Mulligan] Carta {(isSelectedForMulligan ? "seleccionada" : "deseleccionada")}: {cardInstance.Data.cardName}");
            return;
        }

        // Caso 2: DeckBuilder (callback)
        if (OnCardClicked != null && cardInstance != null)
        {
            OnCardClicked.Invoke(cardInstance.Data);
        }
    }

    // --- DRAG & DROP ---
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (GameManager.Instance == null || GameManager.Instance.Player1 == null) return;
        if (GameManager.Instance.IsMulliganPhase) return;

        Debug.Log("[Carta] OnBeginDrag iniciado.");
        if (cardInstance == null) return;

        if (GameManager.Instance.Player1.CurrentMana < cardInstance.Data.manaCost)
        {
            Debug.Log("[Feedback] Sin maná suficiente");
            return;
        }
        if (cardInstance.Data.cardType == CardType.Unit && GameManager.Instance.Player1.HasPlayedUnitThisTurn)
        {
            Debug.Log("[Feedback] Ya jugaste una unidad este turno");
            return;
        }

        originalParent = transform.parent;
        Vector2 originalSize = GetComponent<RectTransform>().sizeDelta;
        transform.SetParent(transform.root, false);
        GetComponent<RectTransform>().sizeDelta = originalSize;

        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        canvasGroup.blocksRaycasts = false;
        Debug.Log("[Carta] Arrastre preparado.");
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (canvasGroup != null) canvasGroup.blocksRaycasts = true;

        if (!isPlayed)
        {
            Transform handParent = originalParent;
            if (handParent == null)
            {
                GameObject handObj = GameObject.Find("PlayerHand");
                if (handObj != null) handParent = handObj.transform;
            }

            if (handParent != null)
            {
                transform.SetParent(handParent, false);
                GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                GetComponent<RectTransform>().localRotation = Quaternion.identity;
                GetComponent<RectTransform>().localScale = Vector3.one;
            }
        }
    }

    public bool TryPlayToBoard()
    {
        Debug.Log("[Carta] TryPlayToBoard llamado por el Slot.");
        if (cardInstance == null || GameManager.Instance == null) return false;

        bool success = GameManager.Instance.PlayCardToBoard(1, cardInstance);
        Debug.Log($"[Carta] GameManager respondió: {success}");

        if (success) isPlayed = true;
        return success;
    }

    public bool IsSpell()
    {
        return cardInstance != null && cardInstance.Data.cardType == CardType.Spell;
    }
}