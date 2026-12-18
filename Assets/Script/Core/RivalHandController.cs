using UnityEngine;
using UnityEngine.UI;

public class RivalHandController : MonoBehaviour
{
    public GameObject cardBackPrefab; // Un panel con un "?" o color oscuro
    
    public void UpdateRivalHand(int cardCount)
    {
        // Limpiamos los slots visuales
        foreach (Transform child in transform) Destroy(child.gameObject);

        // Instanciamos las cartas boca abajo
        for (int i = 0; i < cardCount; i++)
        {
            Instantiate(cardBackPrefab, transform);
        }
    }
}