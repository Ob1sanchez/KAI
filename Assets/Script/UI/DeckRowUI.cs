using UnityEngine;
using UnityEngine.UI;

public class DeckRowUI : MonoBehaviour
{
    public Text costText;
    public Text nameText;
    public Text copiesText;
    public Image artImage;
    public Button removeButton;

    private CardData data;
    private System.Action<CardData> onClick;

    public void Setup(CardData card, int copies, System.Action<CardData> onClickCallback)
    {
        data = card;
        onClick = onClickCallback;

        if (costText != null) costText.text = card.manaCost.ToString();
        if (nameText != null) nameText.text = card.cardName;
        if (copiesText != null) copiesText.text = $"x{copies}";

        if (removeButton != null)
        {
            removeButton.onClick.RemoveAllListeners();
            removeButton.onClick.AddListener(() => onClick?.Invoke(data));
        }
    }
}