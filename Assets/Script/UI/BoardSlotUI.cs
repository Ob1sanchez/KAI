using UnityEngine;
using UnityEngine.EventSystems;

public class BoardSlotUI : MonoBehaviour, IDropHandler
{
    public int slotIndex; 
    public Transform unitContainer; 
    public bool isPlayerBoard = true; 

    public void OnDrop(PointerEventData eventData)
    {
        if (!isPlayerBoard) return; 
        if (unitContainer.childCount > 0) return; 

        GameObject droppedObj = eventData.pointerDrag;
        if (droppedObj == null) return;

        CardView cardView = droppedObj.GetComponent<CardView>();
        if (cardView != null)
        {
            bool isSpell = cardView.IsSpell();

            if (cardView.TryPlayToBoard())
            {
                if (!isSpell)
                {
                    BoardController boardController = FindAnyObjectByType<BoardController>();
                    if (boardController != null && boardController.unitPrefab != null)
                    {
                        GameObject newUnit = Instantiate(boardController.unitPrefab, unitContainer);
                        UnitView unitView = newUnit.GetComponent<UnitView>();
                        if (unitView != null)
                        {
                            var board = GameManager.Instance.Player1.Board;
                            if (board.Count > 0)
                            {
                                unitView.Setup(board[board.Count - 1], true);
                                unitView.OnSummon();
                            }
                        }
                    }
                }

                Destroy(droppedObj); 
                Debug.Log($"[Slot {slotIndex}] Carta jugada (Hechizo: {isSpell}).");
            }
            else
            {
                Debug.LogWarning($"[Slot {slotIndex}] GameManager rechazó la carta (maná/límite).");
            }
        }
    }
}