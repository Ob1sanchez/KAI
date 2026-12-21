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
    public Text[] rarityValueTexts;
    public Text totalText;

    [Header("Botones")]
    public Button addToDeckButton;
    public Button createDeckButton;
    public Button backButton;

    [Header("Configuración")]
    public int cardsPerPage = 15;

    private CardLibrary library;
    private List<CardData> allCards;
    private int currentPage = 0;

    private void Start()
    {
        if (prevPageButton != null) prevPageButton.onClick.AddListener(PrevPage);
        if (nextPageButton != null) nextPageButton.onClick.AddListener(NextPage);
        if (searchInput != null) searchInput.onValueChanged.AddListener(_ => { currentPage = 0; Refresh(); });
        if (backButton != null) backButton.onClick.AddListener(OnBack);
        if (createDeckButton != null) createDeckButton.onClick.AddListener(OnCreateDeck);

        library = ScriptableObject.CreateInstance<CardLibrary>();
        allCards = new List<CardData>();
        foreach (Faction f in System.Enum.GetValues(typeof(Faction)))
            allCards.AddRange(library.CreateCardsForFaction(f));

        Refresh();
    }

    private void Refresh()
    {
        if (collectionGrid == null) return;

        foreach (Transform c in collectionGrid) Destroy(c.gameObject);

        string query = searchInput != null ? searchInput.text.ToLower() : "";
        List<CardData> filtered = allCards.FindAll(c => string.IsNullOrEmpty(query) || c.cardName.ToLower().Contains(query));

        int totalPages = Mathf.Max(1, Mathf.CeilToInt((float)filtered.Count / cardsPerPage));
        currentPage = Mathf.Clamp(currentPage, 0, totalPages - 1);
        int start = currentPage * cardsPerPage;
        int end = Mathf.Min(start + cardsPerPage, filtered.Count);

        for (int i = start; i < end; i++)
        {
            var card = filtered[i];
            var go = Instantiate(cardButtonPrefab, collectionGrid);
            var view = go.GetComponent<CardView>();
            if (view != null) view.Setup(new CardInstance(card));
        }

        if (pageText != null) pageText.text = $"Página {currentPage + 1} / {totalPages}";
        UpdateStats(filtered);
    }

    private void UpdateStats(List<CardData> cards)
    {
        int[] counts = new int[6];
        foreach (var c in cards)
        {
            int cost = Mathf.Clamp(c.manaCost, 1, 6);
            counts[cost - 1]++;
        }

        int max = 1;
        foreach (var n in counts) max = Mathf.Max(max, n);
        for (int i = 0; i < 6 && i < manaCurveBars.Length; i++)
        {
            if (manaCurveBars[i] == null) continue;
            var rt = manaCurveBars[i].rectTransform;
            rt.sizeDelta = new Vector2(rt.sizeDelta.x, Mathf.Max(4f, (float)counts[i] / max * 60f));
        }

        if (totalText != null) totalText.text = $"Total: {cards.Count} / {allCards.Count}";
    }

    private void PrevPage() { if (currentPage > 0) { currentPage--; Refresh(); } }
    private void NextPage() { currentPage++; Refresh(); }

    private void OnBack() { UIManager.Instance?.ShowPanel("PanelMenuPrincipal"); }
    private void OnCreateDeck() { UIManager.Instance?.ShowPanel("DeckBuilderPanel"); }
}
