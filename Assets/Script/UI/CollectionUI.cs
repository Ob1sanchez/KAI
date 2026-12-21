using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class CollectionUI : MonoBehaviour
{
    [Header("Referencias UI")]
    public Transform collectionGrid;
    public InputField searchInput;
    public Text pageText;
    public Button prevPageButton;
    public Button nextPageButton;
    public GameObject cardButtonPrefab;

    [Header("Estadísticas")]
    public Image[] manaCurveBars;
    public Text totalText;

    [Header("Botones")]
    public Button addToDeckButton;
    public Button createDeckButton;
    public Button backButton;

    [Header("Filtros")]
    public Button[] filterPills; // 8 pills: TODO, UNIDADES, HECHIZOS, RELIQUIAS, COMÚN, RARO, ÉPICO, LEGENDARIO
    public Button[] factionFilterButtons; // 4 iconos de facción

    [Header("Configuración")]
    public int cardsPerPage = 15;

    private CardLibrary library;
    private List<CardData> allCards = new List<CardData>();
    private List<CardData> filteredCards = new List<CardData>();

    private int currentPage = 0;
    private int activeFilterPill = 0; // 0 = TODO
    private int activeFactionFilter = -1; // -1 = todas

    private void Start()
    {
        if (prevPageButton != null) prevPageButton.onClick.AddListener(PrevPage);
        if (nextPageButton != null) nextPageButton.onClick.AddListener(NextPage);
        if (searchInput != null) searchInput.onValueChanged.AddListener(_ => { currentPage = 0; Refresh(); });
        if (backButton != null) backButton.onClick.AddListener(OnBack);
        if (createDeckButton != null) createDeckButton.onClick.AddListener(OnCreateDeck);
        if (addToDeckButton != null) addToDeckButton.onClick.AddListener(OnAddToDeck);

        if (filterPills != null)
        {
            for (int i = 0; i < filterPills.Length; i++)
            {
                int idx = i;
                if (filterPills[i] != null)
                {
                    filterPills[i].onClick.RemoveAllListeners();
                    filterPills[i].onClick.AddListener(() => OnFilterPillClicked(idx));
                }
            }
        }

        if (factionFilterButtons != null)
        {
            for (int i = 0; i < factionFilterButtons.Length; i++)
            {
                int idx = i;
                if (factionFilterButtons[i] != null)
                {
                    factionFilterButtons[i].onClick.RemoveAllListeners();
                    factionFilterButtons[i].onClick.AddListener(() => OnFactionFilterClicked(idx));
                }
            }
        }

        library = ScriptableObject.CreateInstance<CardLibrary>();
        allCards.Clear();
        foreach (Faction f in System.Enum.GetValues(typeof(Faction)))
        {
            if (f == Faction.None) continue;
            allCards.AddRange(library.CreateCardsForFaction(f));
        }

        Refresh();
    }

    private void OnFilterPillClicked(int index)
    {
        activeFilterPill = index;
        currentPage = 0;
        Refresh();
    }

    private void OnFactionFilterClicked(int index)
    {
        activeFactionFilter = (activeFactionFilter == index) ? -1 : index;
        currentPage = 0;
        Refresh();
    }

    private void Refresh()
    {
        if (collectionGrid == null) return;

        foreach (Transform c in collectionGrid) Destroy(c.gameObject);

        string query = searchInput != null ? searchInput.text.Trim().ToLower() : "";

        filteredCards.Clear();
        foreach (var card in allCards)
        {
            if (card == null) continue;

            // Filtro de facción
            if (activeFactionFilter >= 0)
            {
                Faction[] order = { Faction.Red_Ash, Faction.White_Order, Faction.Blue_Ethereal, Faction.Green_Weavers };
                if (card.faction != order[Mathf.Clamp(activeFactionFilter, 0, 3)]) continue;
            }

            // Filtro de tipo / rareza (pills)
            if (activeFilterPill == 1 && card.cardType != CardType.Unit) continue;
            if (activeFilterPill == 2 && card.cardType != CardType.Spell) continue;
            if (activeFilterPill == 3 && card.cardType != CardType.Artifact) continue;
            // (Los pills 4-7 son rareza; si CardData no tiene rarity, se ignoran por ahora)

            // Buscador
            if (!string.IsNullOrEmpty(query) && !card.cardName.ToLower().Contains(query)) continue;

            filteredCards.Add(card);
        }

        int totalPages = Mathf.Max(1, Mathf.CeilToInt((float)filteredCards.Count / cardsPerPage));
        currentPage = Mathf.Clamp(currentPage, 0, totalPages - 1);
        int start = currentPage * cardsPerPage;
        int end = Mathf.Min(start + cardsPerPage, filteredCards.Count);

        for (int i = start; i < end; i++)
        {
            var card = filteredCards[i];
            var go = Instantiate(cardButtonPrefab, collectionGrid);
            var view = go.GetComponent<CardView>();
            if (view != null)
            {
                view.Setup(new CardInstance(card));
                view.OnCardClicked += (data) => OnCardClicked(data);
            }
        }

        if (pageText != null) pageText.text = $"Página {currentPage + 1} / {totalPages}";
        UpdateStats(filteredCards);
    }

    private void UpdateStats(List<CardData> cards)
    {
        int[] counts = new int[6];
        foreach (var c in cards)
        {
            if (c == null) continue;
            int cost = Mathf.Clamp(c.manaCost, 1, 6);
            counts[cost - 1]++;
        }

        int max = 1;
        foreach (var n in counts) max = Mathf.Max(max, n);

        for (int i = 0; i < 6 && manaCurveBars != null && i < manaCurveBars.Length; i++)
        {
            if (manaCurveBars[i] == null) continue;
            var rt = manaCurveBars[i].rectTransform;
            rt.sizeDelta = new Vector2(rt.sizeDelta.x, Mathf.Max(4f, (float)counts[i] / max * 60f));
        }

        if (totalText != null)
            totalText.text = $"Total: {filteredCards.Count} / {allCards.Count}";
    }

    private void OnCardClicked(CardData card)
    {
        Debug.Log($"[CollectionUI] Carta seleccionada: {card.cardName}");
        // Aquí puedes abrir un detalle de carta o añadir al mazo actual
    }

    private void PrevPage()
    {
        if (currentPage > 0) { currentPage--; Refresh(); }
    }

    private void NextPage()
    {
        int totalPages = Mathf.Max(1, Mathf.CeilToInt((float)filteredCards.Count / cardsPerPage));
        if (currentPage < totalPages - 1) { currentPage++; Refresh(); }
    }

    private void OnBack()
    {
        UIManager.Instance?.ShowPanel("PanelMenuPrincipal");
    }

    private void OnCreateDeck()
    {
        UIManager.Instance?.ShowPanel("DeckBuilderPanel");
    }

    private void OnAddToDeck()
    {
        // Añadir la carta seleccionada al mazo en construcción (si tienes una selección)
        Debug.Log("[CollectionUI] AÑADIR AL MAZO pulsado");
    }
}