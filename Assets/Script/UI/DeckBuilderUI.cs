using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class DeckBuilderUI : MonoBehaviour
{
    [Header("Referencias UI")]
    public Transform collectionGrid;
    public Transform deckList;
    public Text deckCountText;
    public Text factionText;
    public Button saveButton;
    public Button playButton;
    public Button backButton;
    public GameObject cardButtonPrefab;

    [Header("Panel de Mulligan")]
    public GameObject mulliganPanel;

    [Header("Configuración")]
    public Faction currentFaction = Faction.Red_Ash;

    private CardLibrary library;
    private List<CardData> allCards;
    private List<CardData> currentDeck = new List<CardData>();
    private bool initialized = false;

    private void Start()
    {
        if (saveButton != null) saveButton.onClick.AddListener(SaveDeck);
        if (playButton != null) playButton.onClick.AddListener(PlayGame);
        if (backButton != null) backButton.onClick.AddListener(BackToFactionSelection);
    }

    private void OnEnable()
    {
        if (!initialized)
        {
            library = ScriptableObject.CreateInstance<CardLibrary>();
            allCards = library.CreateCardsForFaction(currentFaction);
            initialized = true;
        }

        LoadFaction(currentFaction);
    }

    public void LoadFaction(Faction faction)
    {
        allCards = library.CreateCardsForFaction(faction);
        currentFaction = faction;
        if (factionText != null) factionText.text = faction.ToString();
        currentDeck.Clear();

        var loaded = DeckStorage.LoadDeckForFaction(library, faction, out Faction savedFaction);
        if (loaded != null && savedFaction == faction)
        {
            currentDeck = SanitizeDeck(loaded);
            Debug.Log($"[DeckBuilderUI] Mazo cargado y sanitizado: {currentDeck.Count} cartas");
        }

        RefreshCollection();
        RefreshDeckList();
    }

    private List<CardData> SanitizeDeck(List<CardData> deck)
    {
        List<CardData> sanitized = new List<CardData>();
        Dictionary<CardData, int> counts = new Dictionary<CardData, int>();

        foreach (var card in deck)
        {
            if (card == null) continue;
            if (card.faction != currentFaction && card.faction != Faction.None) continue;

            if (!counts.ContainsKey(card)) counts[card] = 0;

            if (counts[card] < DeckManager.MAX_COPIES_PER_CARD)
            {
                counts[card]++;
                sanitized.Add(card);
            }
            else
            {
                Debug.LogWarning($"[DeckBuilderUI] Eliminando copia excedente de {card.cardName}");
            }
        }

        return sanitized;
    }

    private void RefreshCollection()
    {
        if (collectionGrid == null) return;

        foreach (Transform child in collectionGrid) Destroy(child.gameObject);

        foreach (var card in allCards)
        {
            if (card.faction != currentFaction && card.faction != Faction.None) continue;

            GameObject btnGO = Instantiate(cardButtonPrefab, collectionGrid);
            CardView view = btnGO.GetComponent<CardView>();
            if (view != null)
            {
                view.Setup(new CardInstance(card));
                view.OnCardClicked += (data) =>
                {
                    Debug.Log($"[DeckBuilderUI] Click en {data.cardName}");
                    TryAddCard(data);
                };
            }
        }
    }

    private void RefreshDeckList()
    {
        if (deckList == null) return;

        foreach (Transform child in deckList) Destroy(child.gameObject);

        foreach (var card in currentDeck)
        {
            GameObject btnGO = Instantiate(cardButtonPrefab, deckList);
            CardView view = btnGO.GetComponent<CardView>();
            if (view != null)
            {
                view.Setup(new CardInstance(card));
                view.OnCardClicked += (data) => TryRemoveCard(data);
            }
        }

        if (deckCountText != null)
            deckCountText.text = $"{currentDeck.Count}/{DeckManager.DECK_SIZE}";
    }

    private void TryAddCard(CardData card)
    {
        if (currentDeck.Count >= DeckManager.DECK_SIZE)
        {
            Debug.Log("[DeckBuilderUI] Mazo lleno (40 cartas).");
            return;
        }

        if (DeckManager.CountCopies(currentDeck, card) >= DeckManager.MAX_COPIES_PER_CARD)
        {
            Debug.Log($"[DeckBuilderUI] Máximo {DeckManager.MAX_COPIES_PER_CARD} copias de {card.cardName}.");
            return;
        }

        currentDeck.Add(card);
        Debug.Log($"[DeckBuilderUI] Carta añadida: {card.cardName} ({currentDeck.Count}/{DeckManager.DECK_SIZE})");
        RefreshDeckList();
    }

    private void TryRemoveCard(CardData card)
    {
        if (currentDeck.Remove(card))
        {
            Debug.Log($"[DeckBuilderUI] Carta quitada: {card.cardName} ({currentDeck.Count}/{DeckManager.DECK_SIZE})");
            RefreshDeckList();
        }
    }

    private void SaveDeck()
    {
        if (!DeckManager.ValidateDeck(currentDeck, currentFaction, out string error))
        {
            Debug.LogError($"[DeckBuilderUI] Mazo inválido: {error}");
            return;
        }

        DeckStorage.SaveDeck(currentFaction, currentDeck);
        Debug.Log("[DeckBuilderUI] Mazo guardado correctamente.");
    }

    private void PlayGame()
        {
            Debug.Log("[DeckBuilderUI] PlayGame() llamado. currentDeck.Count = " + currentDeck.Count);
            if (!DeckManager.ValidateDeck(currentDeck, currentFaction, out string error))
            {
                Debug.LogError($"[DeckBuilderUI] No se puede jugar: {error}");
                return;
            }

            DeckStorage.SaveDeck(currentFaction, currentDeck);

            // Ocultar el DeckBuilderPanel
            gameObject.SetActive(false);

            // Mostrar el MulliganPanel
            if (mulliganPanel != null)
            {
                mulliganPanel.SetActive(true);
                CanvasGroup cg = mulliganPanel.GetComponent<CanvasGroup>();
                if (cg != null) { cg.alpha = 1f; cg.interactable = true; cg.blocksRaycasts = true; }
            }

            // Iniciar la partida
            GameManager.Instance.StartNewGameWithFaction(currentFaction);
        }

    private void BackToFactionSelection()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowPanel("FactionSelectionPanel");
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(0);
        }
    }
}