using UnityEngine;
using UnityEngine.UI;

public class TurnTimer : MonoBehaviour
{
    public Text timerText;
    public float maxTurnTime = 60f;
    private float currentTime;
    private bool isRunning = false;

    private void Start()
    {
        if (TurnManager.InstanceRef != null)
        {
            TurnManager.InstanceRef.OnPhaseChanged.AddListener(OnPhaseChanged);
        }
    }

    private void OnPhaseChanged(GamePhase phase)
    {
        if (phase == GamePhase.Action)
        {
            currentTime = maxTurnTime;
            isRunning = true;
        }
        else
        {
            isRunning = false;
        }
    }

    private void Update()
    {
        if (!isRunning) return;

        currentTime -= Time.deltaTime;
        if (currentTime <= 0)
        {
            currentTime = 0;
            isRunning = false;
            if (TurnManager.InstanceRef != null)
                TurnManager.InstanceRef.EndTurn();
        }

        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(currentTime / 60);
            int seconds = Mathf.FloorToInt(currentTime % 60);
            timerText.text = $"{minutes}:{seconds:00}";
        }
    }

    private void OnDestroy()
    {
        if (TurnManager.InstanceRef != null)
            TurnManager.InstanceRef.OnPhaseChanged.RemoveListener(OnPhaseChanged);
    }
}