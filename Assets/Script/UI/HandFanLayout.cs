using UnityEngine;
using System.Collections.Generic;

public class HandFanLayout : MonoBehaviour
{
    [Header("Configuración del Abanico")]
    public float maxAngle = 15f;       // Ángulo máximo en los extremos
    public float maxYOffset = 40f;     // Cuánto suben las cartas del centro
    public float spacing = 140f;       // Separación entre cartas
    public float curveFactor = 0.2f;   // Qué tan pronunciado es el arco

    private List<RectTransform> cards = new List<RectTransform>();

    private void Update()
    {
        UpdateCardsList();
        ApplyFanLayout();
    }

    private void UpdateCardsList()
    {
        cards.Clear();
        foreach (Transform child in transform)
        {
            if (child.GetComponent<CardView>() != null)
            {
                cards.Add(child.GetComponent<RectTransform>());
            }
        }
    }

    private void ApplyFanLayout()
    {
        int count = cards.Count;
        if (count == 0) return;

        for (int i = 0; i < count; i++)
        {
            float t = count == 1 ? 0.5f : (float)i / (count - 1); // 0 a 1
            float angle = Mathf.Lerp(maxAngle, -maxAngle, t);
            float yOffset = Mathf.Sin(t * Mathf.PI) * maxYOffset;
            float xPos = (i - (count - 1) / 2f) * spacing;

            cards[i].anchoredPosition = new Vector2(xPos, yOffset);
            cards[i].localRotation = Quaternion.Euler(0, 0, angle);
        }
    }
}