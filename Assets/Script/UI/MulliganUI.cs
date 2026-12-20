using UnityEngine;
using UnityEngine.UI;

public class MulliganUI : MonoBehaviour
{
    [Header("Referencias UI")]
    public Button confirmButton;
    public Text messageText;

    private void Awake()
    {
        TrySubscribe();
    }

    private void Start()
    {
        TrySubscribe();
        gameObject.SetActive(false);
    }

    private void TrySubscribe()
    {
        if (GameManager.Instance == null) return;

        // Suscripción a eventos del GameManager
        GameManager.Instance.OnMulliganPhaseStarted -= Show;
        GameManager.Instance.OnMulliganPhaseStarted += Show;
        GameManager.Instance.OnMulliganCompleted -= Hide;
        GameManager.Instance.OnMulliganCompleted += Hide;

        // Conexión del botón "MANTENER MANO"
        if (confirmButton != null)
        {   Debug.Log("[MulliganUI] Botón pulsado. GameManager.Instance = " + (GameManager.Instance != null));
            confirmButton.onClick.RemoveAllListeners();
            confirmButton.onClick.AddListener(() =>
            {
                Debug.Log("[MulliganUI] Botón MANTENER MANO pulsado");
                if (GameManager.Instance != null)
                    GameManager.Instance.ConfirmMulligan();
            });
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
        CanvasGroup cg = GetComponent<CanvasGroup>();
        if (cg != null)
        {
            cg.alpha = 1f;
            cg.interactable = true;
            cg.blocksRaycasts = true;
        }
        if (messageText != null) messageText.text = "Selecciona hasta 3 cartas para devolver";
    }
    private void Hide()
    {
        Debug.Log("[MulliganUI] Hide() llamado");
        if (UIManager.Instance != null)
            UIManager.Instance.ShowPanel("PanelPartida");
        else
            gameObject.SetActive(false);
    }
}