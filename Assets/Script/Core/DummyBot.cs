using UnityEngine;

public class DummyBot : MonoBehaviour
{
    public GameObject rivalUnitPrefab;
    public Transform[] rivalSlots; 

    private void Start()
    {
        // Aumentamos el tiempo a 2 segundos para asegurar que GameManager inició
        Invoke(nameof(SpawnDummy), 2.0f); 
    }

    [ContextMenu("Forzar Spawn de Unidad Rival")]
    public void SpawnDummy()
    {
        if (rivalSlots == null || rivalSlots.Length == 0 || rivalUnitPrefab == null) 
        {
            Debug.LogError("[Bot] Faltan referencias.");
            return;
        }

        Transform targetSlot = null;

        // Buscamos el primer hueco vacío
        foreach (Transform slot in rivalSlots)
        {
            if (slot != null && slot.childCount == 0)
            {
                targetSlot = slot;
                break; // Ya lo encontramos, dejamos de buscar
            }
        }

        if (targetSlot != null)
        {
            GameObject newUnit = Instantiate(rivalUnitPrefab, targetSlot);

            CardData dummyData = ScriptableObject.CreateInstance<CardData>();
            dummyData.cardName = "Gólem Rival";
            dummyData.attack = 2;
            dummyData.health = 4;
            dummyData.cardType = CardType.Unit;
            
            CardInstance rivalCard = new CardInstance(dummyData);
            
            UnitView view = newUnit.GetComponent<UnitView>();
            if (view != null)
            {
                view.Setup(rivalCard, false);
            }
            Debug.Log("[Bot] Gólem Rival invocado con éxito en un hueco vacío.");
        }
        else
        {
            Debug.LogWarning("[Bot] No se encontró ningún hueco libre en el tablero rival.");
        }
    }
}