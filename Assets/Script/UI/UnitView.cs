using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UnitView : MonoBehaviour, IPointerClickHandler
{
    [Header("Textos y Fondo")]
    public Text attackText;
    public Text healthText;
    public Image backgroundImage;
    public Text keywordText;

    // --- NUEVO: Arte de Unidad y Tinte por Facción ---
    [Header("Arte de Unidad")]
    [SerializeField] private Image frameImage;
    [SerializeField] private Color colorRojo = new Color(0.6f, 0f, 0f);
    [SerializeField] private Color colorAzul = new Color(0f, 0.2f, 0.6f);
    [SerializeField] private Color colorBlanco = new Color(0.9f, 0.9f, 0.9f);
    [SerializeField] private Color colorVerde = new Color(0f, 0.4f, 0.2f);
    // ------------------------------------------------

    private CardInstance cardInstance;
    private bool isPlayerUnit;
    private bool isTapped = false;
    private DeathAnimation deathAnimation;

    public bool IsTapped => isTapped;

    public void Setup(CardInstance instance, bool isPlayer)
    {
        cardInstance = instance;
        isPlayerUnit = isPlayer;
        deathAnimation = GetComponent<DeathAnimation>();
        
        if (backgroundImage != null)
{
    Color c = backgroundImage.color;
    c.a = 1f;
    backgroundImage.color = c;
}
        
        UpdateUI();
        ApplyFactionColor(instance.Data.faction);
    }

    private void UpdateUI()
    {
        if (attackText != null) attackText.text = cardInstance.CurrentAttack.ToString();
        if (healthText != null) healthText.text = cardInstance.CurrentHealth.ToString();

        if (keywordText != null)
        {
            if (cardInstance.Data.hasGuard) keywordText.text = "GUARDIA";
            else if (cardInstance.Data.hasBlast) keywordText.text = "RÁFAGA";
            else keywordText.text = "";
        }
    }

    private void ApplyFactionColor(Faction faction)
    {
        Color c = Color.white;
        switch (faction)
        {
            case Faction.Red_Ash:       c = colorRojo; break;
            case Faction.Blue_Ethereal: c = colorAzul; break;
            case Faction.White_Order:   c = colorBlanco; break;
            case Faction.Green_Weavers: c = colorVerde; break;
            default:                    c = Color.gray; break;
        }
        if (frameImage != null) frameImage.color = c;
    }

    public int GetAttack() => cardInstance.CurrentAttack;
    public bool IsGuardUnit() => cardInstance != null && cardInstance.Data.hasGuard;

    public void Tap()
    {
        if (isTapped) return;
        isTapped = true;
        cardInstance.IsTapped = true;
        transform.Rotate(0, 0, -90f);
        UpdateVisualState();
    }

    public void TakeDamage(int damage)
    {
        cardInstance.TakeDamage(damage);
        UpdateUI();

        if (deathAnimation != null) deathAnimation.PlayHitShake();

        if (cardInstance.CurrentHealth <= 0)
        {
            Debug.Log($"[Combate] {cardInstance.Data.cardName} ha muerto.");
            
            // Registrar en el historial
            if (ActionLog.Instance != null)
            {
                ActionLog.Instance.AddEntry($"{cardInstance.Data.cardName} ha muerto (+1 Núcleo).");
            }

            if (GameManager.Instance != null)
                GameManager.Instance.AddCoreEnergy(1);

            if (deathAnimation != null)
            {
                deathAnimation.PlayDeath();
                enabled = false;
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }

    public void SetSelected(bool selected)
    {
        if (backgroundImage != null)
            backgroundImage.color = selected 
                ? Color.yellow 
               : (isPlayerUnit ? Color.white : new Color(1f, 0.6f, 0.6f, 1f)); // Blanco o rojo opaco
    }

    private void UpdateVisualState()
        {
            if (backgroundImage != null && isTapped)
                backgroundImage.color = new Color(0.2f, 0.2f, 0.2f);
        }

    public void OnSummon()
    {
        if (cardInstance != null && cardInstance.Data.hasBlast)
        {
            isTapped = false;
            cardInstance.IsTapped = false;
            Debug.Log($"[Ráfaga] {cardInstance.Data.cardName} puede atacar este turno.");
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (GameManager.Instance == null || GameManager.Instance.IsGameOver) return;
        if (TurnManager.InstanceRef == null) return;
        if (TurnManager.InstanceRef.ActivePlayerID != 1 || TurnManager.InstanceRef.CurrentPhase != GamePhase.Action) return;
        if (cardInstance == null || cardInstance.CurrentHealth <= 0) return;

        CombatManager.Instance.SelectUnit(this, isPlayerUnit);
    }
}