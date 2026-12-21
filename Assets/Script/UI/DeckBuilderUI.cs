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
    public Image manaBarFill;               // barra de progreso del mazo
    public Button saveButton;
    public Button playButton;
    public Button backButton;
    public GameObject cardButtonPrefab;

    [Header("Curva de maná")]
    public Image[] manaCurveBars;           // 6 barras: coste 1..6+
    public Text[] manaCurveCounts;          // 6 textos opcionales (conteo o etiquetas)
    public float manaCurveMaxHeight = 40f;  // altura máxima de la barra más alta

    [Header("Panel de Mulligan")]
    public GameObject mulliganPanel;

    [Header("Configuración")]
    public Faction currentFaction = Faction.Red_Ash;

    [Header("Paginador")]
    public Button prevPageButton;
    public Button nextPageButton;
    public Text pageText;
    public int cardsPerPage = 15; // 5 columnas x 3 filas
    private int currentPage = 0;

    [Header("Filtros")]
    public InputField searchInput;
    public Button[] factionFilterButtons; // 4 botones: F1..F4 (Red, White, Blue, Green)
    public Faction? filterFaction = null; // null = todas las facciones                                                                                                                             

    private CardLibrary library;
    private List<CardData> allCards;
    private List<CardData> currentDeck = new List<CardData>();
    private bool initialized = false;

    private void Start()
    {
        if (saveButton != null) saveButton.onClick.AddListener(SaveDeck);
        if (playButton != null) playButton.onClick.AddListener(PlayGame);
        if (backButton != null) backButton.onClick.AddListener(BackToFactionSelection);
        if (prevPageButton != null) prevPageButton.onClick.AddListener(PrevPage);
        if (nextPageButton != null) nextPageButton.onClick.AddListener(NextPage);
        if (searchInput != null)
        {
            searchInput.onValueChanged.RemoveAllListeners();
            searchInput.onValueChanged.AddListener(OnSearchChanged);
        }

        if (factionFilterButtons != null)
        {
            for (int i = 0; i < factionFilterButtons.Length; i++)
            {
                int idx = i; // captura para el closure
                if (factionFilterButtons[i] != null)
                {
                    factionFilterButtons[i].onClick.RemoveAllListeners();
                    factionFilterButtons[i].onClick.AddListener(() => OnFilterClicked(idx));
                }
            }
        }
    }

    private void OnSearchChanged(string query)
    {
        currentPage = 0;
        RefreshCollection();
    }

    private void OnFilterClicked(int index)
    {
        // Toggle: si ya está seleccionado, vuelve a "todas"
        Faction[] order = { Faction.Red_Ash, Faction.White_Order, Faction.Blue_Ethereal, Faction.Green_Weavers };
        Faction clicked = order[Mathf.Clamp(index, 0, 3)];

        if (filterFaction == clicked) filterFaction = null;
        else filterFaction = clicked;

        currentPage = 0;
        RefreshCollection();
    }

    private void PrevPage()
    {
        if (currentPage > 0)
        {
            currentPage--;
            RefreshCollection();
        }
    }

    private void NextPage()
    {
        int totalPages = Mathf.Max(1, Mathf.CeilToInt((float)allCards.Count / cardsPerPage));
        if (currentPage < totalPages - 1)
        {
            currentPage++;
            RefreshCollection();
        }
    }

    private void UpdatePageText(int totalPages)
    {
        if (pageText != null)
            pageText.text = $"Página {currentPage + 1} / {totalPages}";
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

        string query = searchInput != null ? searchInput.text.Trim().ToLower() : "";

        List<CardData> filtered = new List<CardData>();
        foreach (var card in allCards)
        {
            if (card == null) continue;

            // Filtro de facción por botón (si está activo)
            if (filterFaction.HasValue && card.faction != filterFaction.Value && card.faction != Faction.None)
                continue;

            // Filtro de facción base (si no hay filtro de botón, muestra la facción actual + neutrales)
            if (!filterFaction.HasValue && card.faction != currentFaction && card.faction != Faction.None)
                continue;

            // Filtro de buscador
            if (!string.IsNullOrEmpty(query) && !card.cardName.ToLower().Contains(query))
                continue;

            filtered.Add(card);
        }

        int totalPages = Mathf.Max(1, Mathf.CeilToInt((float)filtered.Count / cardsPerPage));
        currentPage = Mathf.Clamp(currentPage, 0, totalPages - 1);

        int start = currentPage * cardsPerPage;
        int end = Mathf.Min(start + cardsPerPage, filtered.Count);

        for (int i = start; i < end; i++)
        {
            var card = filtered[i];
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

        UpdatePageText(totalPages);
    }

    [Header("Prefabs")]
    public GameObject deckRowPrefab;

    private void RefreshDeckList()
    {
        if (deckList == null) return;

        foreach (Transform child in deckList) Destroy(child.gameObject);

        // Contar copias por carta para mostrar xN
        Dictionary<CardData, int> counts = new Dictionary<CardData, int>();
        foreach (var card in currentDeck)
        {
            if (card == null) continue;
            if (!counts.ContainsKey(card)) counts[card] = 0;
            counts[card]++;
        }

        foreach (var kvp in counts)
        {
            var card = kvp.Key;
            int copies = kvp.Value;

            if (deckRowPrefab != null)
            {
                var rowGO = Instantiate(deckRowPrefab, deckList);
                var row = rowGO.GetComponent<DeckRowUI>();
                if (row != null)
                {
                    row.Setup(card, copies, (data) => TryRemoveCard(data));
                }
            }
            else
            {
                // fallback: usar cardButtonPrefab si no hay deckRowPrefab
                var btnGO = Instantiate(cardButtonPrefab, deckList);
                var view = btnGO.GetComponent<CardView>();
                if (view != null)
                {
                    view.Setup(new CardInstance(card));
                    view.OnCardClicked += (data) => TryRemoveCard(data);
                }
            }
        }

        UpdateDeckCountText();
        UpdateManaBar();
        RefreshManaCurve();
    }

    private void UpdateDeckCountText()
    {
        if (deckCountText != null)
            deckCountText.text = $"{currentDeck.Count}/{DeckManager.DECK_SIZE}";
    }

    private void UpdateManaBar()
    {
        if (manaBarFill != null)
            manaBarFill.fillAmount = (float)currentDeck.Count / DeckManager.DECK_SIZE;
    }

    private void RefreshManaCurve()
    {
        if (manaCurveBars == null || manaCurveBars.Length < 6) return;

        int[] counts = new int[6];
        foreach (var card in currentDeck)
        {
            if (card == null) continue;
            int cost = Mathf.Clamp(card.manaCost, 1, 6);
            counts[cost - 1]++;
        }

        int maxCount = 1;
        for (int i = 0; i < 6; i++)
            maxCount = Mathf.Max(maxCount, counts[i]);

        for (int i = 0; i < 6; i++)
        {
            float ratio = (float)counts[i] / maxCount;
            float height = Mathf.Max(4f, ratio * manaCurveMaxHeight);

            if (manaCurveBars[i] != null)
            {
                var rt = manaCurveBars[i].rectTransform;
                rt.sizeDelta = new Vector2(rt.sizeDelta.x, height);
            }

            if (manaCurveCounts != null && i < manaCurveCounts.Length && manaCurveCounts[i] != null)
                manaCurveCounts[i].text = counts[i].ToString();
        }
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
        if (!DeckManager.ValidateDeck(currentDeck, currentFaction, out string error))
        {
            Debug.LogError($"[DeckBuilderUI] No se puede jugar: {error}");
            return;
        }

        DeckStorage.SaveDeck(currentFaction, currentDeck);

        gameObject.SetActive(false);

        if (mulliganPanel != null) mulliganPanel.SetActive(true);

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
            var factionUI = FindAnyObjectByType<FactionSelectionUI>();
            if (factionUI != null && factionUI.factionSelectionPanel != null)
                factionUI.factionSelectionPanel.SetActive(true);
        }
    }
}