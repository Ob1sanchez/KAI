using UnityEngine;
using UnityEngine.EventSystems;

public class CoreTargetUI : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        if (GameManager.Instance.IsGameOver) return;
        if (TurnManager.InstanceRef.ActivePlayerID != 1 || TurnManager.InstanceRef.CurrentPhase != GamePhase.Action) return;

        // Le avisamos al CombatManager que hemos hecho clic en el Núcleo
        CombatManager.Instance.SelectCoreTarget();
    }
}