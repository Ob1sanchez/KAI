public class CardInstance
{
    public CardData Data { get; private set; }
    public int CurrentHealth { get; private set; }
    public int CurrentAttack { get; private set; }
    public bool IsTapped { get; set; } // Girada (aturdida o ya atacó)
    
    public CardInstance(CardData data)
    {
        Data = data;
        CurrentHealth = data.health;
        CurrentAttack = data.attack;
        IsTapped = false;
    }

    public void TakeDamage(int amount)
    {
        CurrentHealth -= amount;
        if (CurrentHealth <= 0) CurrentHealth = 0; // Lógica de muerte se maneja en GameManager
    }
}