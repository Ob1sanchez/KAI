using UnityEngine;
using UnityEngine.UI;

public class MulliganUI : MonoBehaviour
{
    public Button confirmButton;
    public Text messageText;
    public Text confirmButtonText; // <-- NUEVO: el texto del botón

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnMulliganPhaseStarted += Show;
            GameManager.Instance.OnMulliganCompleted += Hide;
            GameManager.Instance.OnMulliganSelectionChanged += UpdateConfirmButtonText;

            if (GameManager.Instance.IsMulliganPhase)
                Show();
            else
                Hide();
        }
        else
        {
            Hide();
        }

        if (confirmButton != null)
            confirmButton.onClick.AddListener(() => GameManager.Instance.ConfirmMulligan());
    }

    private void Show()
    {
        gameObject.SetActive(true);
        if (messageText != null)
            messageText.text = "Selecciona hasta 3 cartas para devolver (o pulsa Mantener mano)";
        UpdateConfirmButtonText();
        Debug.Log("[MulliganUI] Panel mostrado");
    }

    private void Hide()
    {
        gameObject.SetActive(false);
        Debug.Log("[MulliganUI] Panel ocultado");
    }

    private void UpdateConfirmButtonText()
    {
        if (confirmButtonText == null || GameManager.Instance == null) return;
        
        int selectedCount = GameManager.Instance.GetMulliganSelectedCount();
        if (selectedCount == 0)
            confirmButtonText.text = "MANTENER MANO";
        else
            confirmButtonText.text = $"CONFIRMAR ({selectedCount})";
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnMulliganPhaseStarted -= Show;
            GameManager.Instance.OnMulliganCompleted -= Hide;
            GameManager.Instance.OnMulliganSelectionChanged -= UpdateConfirmButtonText;
        }
    }
}