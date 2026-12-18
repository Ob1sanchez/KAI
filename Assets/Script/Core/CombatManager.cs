using UnityEngine;

public class CombatManager : MonoBehaviour
{
    public static CombatManager Instance { get; private set; }

    private UnitView selectedAttacker = null;
    private UnitView selectedDefender = null;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    public void SelectUnit(UnitView unit, bool isPlayerUnit)
    {
        if (unit == null || GameManager.Instance.IsGameOver) return;

        if (isPlayerUnit)
        {
            if (unit.IsTapped) return; 

            if (selectedAttacker != null) selectedAttacker.SetSelected(false);
            selectedAttacker = unit;
            unit.SetSelected(true);
            Debug.Log($"[Combate] Atacante seleccionado: {unit.name}");
        }
        else
        {
            // --- GUARDIA: Si el rival tiene una unidad con Guardia, solo esa puede ser atacada ---
            var rivalPlayer = GameManager.Instance.Player2;
            if (rivalPlayer.HasGuardUnitOnBoard() && !unit.IsGuardUnit())
            {
                Debug.Log("[Combate] ¡Debes atacar a la unidad con Guardia primero!");
                return;
            }

            selectedDefender = unit;
            Debug.Log($"[Combate] Defensor seleccionado: {unit.name}");
            if (selectedAttacker != null) ResolveAttack();
        }
    }

    public void SelectCoreTarget()
    {
        if (selectedAttacker == null) return;

        // --- GUARDIA: No puedes atacar al Núcleo si el rival tiene Guardia ---
        if (GameManager.Instance.Player2.HasGuardUnitOnBoard())
        {
            Debug.Log("[Combate] ¡El Núcleo está protegido por una unidad con Guardia!");
            return;
        }

        selectedAttacker.SetSelected(false);
        selectedAttacker.Tap();
        if (GameManager.Instance != null) GameManager.Instance.AddCoreEnergy(1);
        selectedAttacker = null;
        selectedDefender = null;
    }

    private void ResolveAttack()
    {
        UnitView attacker = selectedAttacker;
        UnitView defender = selectedDefender;
        selectedAttacker = null;
        selectedDefender = null;

        if (attacker == null || defender == null) return;

        int attackerAtk = attacker.GetAttack();
        int defenderAtk = defender.GetAttack();

        attacker.SetSelected(false);
        defender.SetSelected(false);

        attacker.Tap();

        Debug.Log($"[Combate] ¡Choque! {attackerAtk} vs {defenderAtk}");

        if (defender != null) defender.TakeDamage(attackerAtk);
        if (attacker != null) attacker.TakeDamage(defenderAtk);
                if (ActionLog.Instance != null)
        {
            ActionLog.Instance.AddEntry($"¡Choque! {attacker.name} vs {defender.name} ({attackerAtk} / {defenderAtk}).");
        }
    }
}