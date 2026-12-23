using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CardView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    [Header("Textos y Fondo")]
    public Text nameText;
    public Text costText;
    public Text descriptionText;
    public Text attackText;
    public Text healthText;
    public Text typeText;
    public Image backgroundImage;

    [Header("Coste")]
    [SerializeField] private Image costBadge;

    [Header("Arte de Carta")]
    [SerializeField] private Image artworkImage; // <-- NUEVO
    [SerializeField] private CardArtDatabase artDatabase;
    [SerializeField] private Image artImage;
    [SerializeField] private Image frameImage;
    [SerializeField] private Image factionTint;
    [SerializeField] private Image factionIcon;

    [Header("Colores de Facción")]
    [SerializeField] private Color colorRojo = new Color(0.6f, 0f, 0f);
    [SerializeField] private Color colorAzul = new Color(0f, 0.2f, 0.6f);
    [SerializeField] private Color colorBlanco = new Color(0.9f, 0.9f, 0.9f);
    [SerializeField] private Color colorVerde = new Color(0f, 0.4f, 0.2f);

    [Header("Marcos por tipo (opcional)")]
    [SerializeField] private Sprite frameUnit;
    [SerializeField] private Sprite frameSpell;
    [SerializeField] private Sprite frameArtifact;
    [SerializeField] private Sprite frameEquipment;
    [SerializeField] private Sprite framePassive;

    [Header("Stats")]
    [SerializeField] private Image attackBadge;
    [SerializeField] private Image healthBadge;
    

    private CardInstance cardInstance;
    private Transform originalParent;
    private CanvasGroup canvasGroup;
    private bool isPlayed = false;
    private bool isSelectedForMulligan = false;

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
        // Asignar arte
        if (artworkImage != null && artDatabase != null)
            {
                Sprite art = artDatabase.GetArt(instance.Data.cardName);
                if (art != null)
                {
                    artworkImage.sprite = art;
                    artworkImage.color = Color.white;
                    artworkImage.preserveAspect = true;
                }
            }

        if (nameText != null) nameText.text = instance.Data.cardName;
        if (costText != null) costText.text = instance.Data.manaCost.ToString();
        if (attackText != null) attackText.text = instance.Data.attack.ToString();
        if (healthText != null) healthText.text = instance.Data.health.ToString();

        if (attackBadge != null)
        {
            var config = UIStyleApplier.Config;
            if (config != null && config.cardAttackBadge != null)
            {
                attackBadge.sprite = config.cardAttackBadge;
                attackBadge.color = Color.white;
            }
        }
        if (healthBadge != null)
        {
            var config = UIStyleApplier.Config;
            if (config != null && config.cardHealthBadge != null)
            {
                healthBadge.sprite = config.cardHealthBadge;
                healthBadge.color = Color.white;
            }
        }

        bool isUnit = instance.Data.cardType == CardType.Unit;
        if (attackBadge != null) attackBadge.gameObject.SetActive(isUnit);
        if (healthBadge != null) healthBadge.gameObject.SetActive(isUnit);

        string desc = !string.IsNullOrEmpty(instance.Data.effectDescription)
            ? instance.Data.effectDescription
            : instance.Data.description;
        if (descriptionText != null) descriptionText.text = desc ?? "";

        if (typeText != null)
        {
            string kw = instance.Data.keyword != Keyword.None ? $" — {instance.Data.keyword}" : "";
            typeText.text = $"{instance.Data.cardType}{kw}";
        }

        // Badge de coste desde UIStyleConfig
        if (costBadge != null)
        {
            var config = UIStyleApplier.Config;
            if (config != null && config.cardCostBg != null)
            {
                costBadge.sprite = config.cardCostBg;
                costBadge.color = Color.white;
            }
            else if (costBadge.sprite != null)
            {
                costBadge.color = Color.white;
            }
        }
        Debug.Log($"[CardView] {instance.Data.cardName} | costBadge={(costBadge != null)} | sprite={(costBadge != null && costBadge.sprite != null ? costBadge.sprite.name : "NULL")} | color={(costBadge != null ? costBadge.color.ToString() : "-")} | config={(UIStyleApplier.Config != null)}");

        // Arte
        if (artImage != null)
        {
            Sprite art = instance.Data.artSprite;
            artImage.sprite = art;
            artImage.color = art != null ? Color.white : new Color(0.2f, 0.2f, 0.25f, 1f);
            artImage.type = Image.Type.Simple;
            artImage.preserveAspect = false;

            // Forzar la franja del arte
            var rt = artImage.rectTransform;
            rt.anchorMin = new Vector2(0.06f, 0.40f);
            rt.anchorMax = new Vector2(0.94f, 0.86f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = Vector2.zero;
        }
        // Marco desde UIStyleConfig o fallback
        if (frameImage != null)
        {
            Sprite frame = null;
            var config = UIStyleApplier.Config;

            if (config != null)
            {
                switch (instance.Data.cardType)
                {
                    case CardType.Unit: frame = config.cardFrameUnit; break;
                    case CardType.Spell: frame = config.cardFrameSpell; break;
                    case CardType.Artifact: frame = config.cardFrameArtifact; break;
                }
            }

            if (frame == null) frame = GetFrameForType(instance.Data.cardType);
            if (frame != null)
            {
                frameImage.sprite = frame;
                frameImage.color = Color.white;
            }
        }

        // Icono de facción desde UIStyleConfig o fallback a color
        if (factionIcon != null)
        {
            Sprite icon = null;
            var config = UIStyleApplier.Config;
            if (config != null) icon = config.GetFactionIcon(instance.Data.faction);

            if (icon != null)
            {
                factionIcon.sprite = icon;
                factionIcon.color = Color.white;
                factionIcon.enabled = true;
            }
            else
            {
                factionIcon.sprite = null;
                factionIcon.color = GetFactionColor(instance.Data.faction);
            }
        }
        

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

    private Sprite GetFrameForType(CardType type)
    {
        switch (type)
        {
            case CardType.Unit: return frameUnit;
            case CardType.Spell: return frameSpell;
            case CardType.Artifact: return frameArtifact;
            default: return frameUnit;
        }
    }

    private Color GetFactionColor(Faction faction)
    {
        switch (faction)
        {
            case Faction.Red_Ash: return colorRojo;
            case Faction.Blue_Ethereal: return colorAzul;
            case Faction.White_Order: return colorBlanco;
            case Faction.Green_Weavers: return colorVerde;
            default: return Color.gray;
        }
    }

    private void ApplyFactionColor(Faction faction)
    {
        Color c = GetFactionColor(faction);
        if (factionTint != null) factionTint.color = new Color(c.r, c.g, c.b, 0.08f);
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

    public void OnPointerClick(PointerEventData eventData)
    {
        if (OnCardClicked != null && cardInstance != null)
        {
            OnCardClicked.Invoke(cardInstance.Data);
            return;
        }

        if (GameManager.Instance == null) return;

        if (GameManager.Instance.IsMulliganPhase)
        {
            if (cardInstance == null) return;

            isSelectedForMulligan = !isSelectedForMulligan;
            GameManager.Instance.ToggleMulliganCard(cardInstance);

            if (frameImage != null)
                frameImage.color = isSelectedForMulligan ? new Color(0.6f, 1f, 0.6f) : Color.white;

            Debug.Log($"[Mulligan] Carta {(isSelectedForMulligan ? "seleccionada" : "deseleccionada")}: {cardInstance.Data.cardName}");
            return;
        }
    }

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