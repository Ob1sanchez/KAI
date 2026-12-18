using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [Header("Referencias")]
    public Image healthFill;   // El Image de la barra (Type: Filled, Horizontal)
    public Text healthText;    // El texto "30/30"

    public int maxHealth = 30;

    public void UpdateHealth(int current)
    {
        if (healthFill != null)
            healthFill.fillAmount = (float)current / maxHealth;

        if (healthText != null)
            healthText.text = $"{current}/{maxHealth}";
    }
}