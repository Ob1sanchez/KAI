using UnityEngine;
using UnityEngine.UI;

public class CoreRadialUI : MonoBehaviour
{
    [Header("Referencias del Anillo")]
    [SerializeField] private Image fillImage;
    [SerializeField] private Image backgroundRing; // opcional: anillo de fondo
    [SerializeField] private Text coreText;

    [Header("Colores (por facción o peligro)")]
    public Color colorAnillo = new Color(0.3f, 0.7f, 1f); // Color base por facción
    public Color colorPeligro = new Color(1f, 0.2f, 0.2f);

    [Header("Configuración")]
    public int maxEnergy = 20;

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnCoreEnergyChanged += UpdateRadial;
            UpdateRadial(GameManager.Instance.CoreEnergy);
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnCoreEnergyChanged -= UpdateRadial;
    }

    private void UpdateRadial(int energy)
    {
        float fill = (float)energy / maxEnergy;

        if (fillImage != null)
        {
            fillImage.fillAmount = fill;
            // Tinte por facción + viraje a peligro cuando está alto
            Color c = Color.Lerp(colorAnillo, colorPeligro, Mathf.InverseLerp(0.6f, 1f, fill));
            fillImage.color = c;
        }

        if (coreText != null)
        {
            coreText.text = $"{energy}/{maxEnergy}";
        }
    }
}