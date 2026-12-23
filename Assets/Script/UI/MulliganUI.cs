using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class MulliganUI : MonoBehaviour
{
    [Header("Referencias UI")]
    public Button confirmButton;
    public Text messageText;
    public Text timerText;
    public Transform cardsContainer;
    public GameObject mulliganCardPrefab;

    [Header("Temporizador (opcional)")]
    public float mulliganTime = 25f;
    private float currentTime;
    private bool timerRunning = false;

    private readonly List<MulliganCardUI> spawnedCards = new List<MulliganCardUI>();

    private void Awake()
    {
        TrySubscribe();
    }

    private void Start()
    {
        TrySubscribe();
        gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!timerRunning) return;
        currentTime -= Time.deltaTime;
        if (currentTime <= 0f)
        {
            currentTime = 0f;
            timerRunning = false;
            ConfirmMulligan();
        }
        UpdateTimerText();
    }

    private void TrySubscribe()
    {
        if (GameManager.Instance == null) return;

        GameManager.Instance.OnMulliganPhaseStarted -= Show;
        GameManager.Instance.OnMulliganPhaseStarted += Show;
        GameManager.Instance.OnMulliganCompleted -= Hide;
        GameManager.Instance.OnMulliganCompleted += Hide;

        if (confirmButton != null)
        {
            confirmButton.onClick.RemoveAllListeners();
            confirmButton.onClick.AddListener(ConfirmMulligan);
        }
        else
        {
            Debug.LogWarning("[MulliganUI] confirmButton es null. Asígnalo en el Inspector.");
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnMulliganPhaseStarted -= Show;
            GameManager.Instance.OnMulliganCompleted -= Hide;
        }
    }

    private void Show()
    {
        gameObject.SetActive(true);
        transform.SetAsLastSibling();

        CanvasGroup cg = GetComponent<CanvasGroup>();
        if (cg != null)
        {
            cg.alpha = 1f;
            cg.interactable = true;
            cg.blocksRaycasts = true;
        }

        if (messageText != null)
            messageText.text = "Las cartas seleccionadas volverán al mazo";

        SpawnMulliganCards();

        currentTime = mulliganTime;
        timerRunning = true;
        UpdateTimerText();
    }

    private void Hide()
    {
        Debug.Log("[MulliganUI] Hide() llamado");
        timerRunning = false;
        ClearSpawnedCards();
        gameObject.SetActive(false);

        if (UIManager.Instance != null)
            UIManager.Instance.ShowPanel("PanelPartida");
    }

    private void ConfirmMulligan()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.ConfirmMulligan();
    }

    private void SpawnMulliganCards()
{
    ClearSpawnedCards();
    if (cardsContainer == null || mulliganCardPrefab == null) return;
    if (GameManager.Instance == null || GameManager.Instance.Player1 == null) return;

    foreach (var cardInstance in GameManager.Instance.Player1.Hand)
    {
        GameObject spawned = Instantiate(mulliganCardPrefab, cardsContainer);
        MulliganCardUI ui = spawned.GetComponent<MulliganCardUI>();
        if (ui != null)
        {
            ui.Setup(cardInstance);
            spawnedCards.Add(ui);
        }

        // Forzar el ArtImage de la carta del mulligan
        Transform artT = spawned.transform.Find("CardRoot/ArtImage");
        if (artT == null) artT = spawned.transform.Find("ArtImage");
        if (artT != null)
        {
            Image artImg = artT.GetComponent<Image>();
            if (artImg != null)
            {
                artImg.type = Image.Type.Simple;
                artImg.preserveAspect = false;

                var rt = artImg.rectTransform;
                rt.anchorMin = new Vector2(0.06f, 0.40f);
                rt.anchorMax = new Vector2(0.94f, 0.86f);
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = Vector2.zero;
            }
        }
    }
}

    private void ClearSpawnedCards()
    {
        foreach (var card in spawnedCards)
        {
            if (card != null) Destroy(card.gameObject);
        }
        spawnedCards.Clear();
    }

    private void UpdateTimerText()
    {
        if (timerText == null) return;
        int seconds = Mathf.CeilToInt(currentTime);
        timerText.text = $"Tiempo restante: 0:{seconds:00}";
    }
}