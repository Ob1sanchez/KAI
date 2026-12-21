using UnityEngine;
using UnityEngine.UI;

public class TurnTimerUI : MonoBehaviour
{
    [Header("Referencias")]
    public Text timerText;

    [Header("Configuración")]
    public float turnDuration = 60f; // segundos por turno
    public bool countdown = true;

    private float currentTime;

    private void Start()
    {
        currentTime = turnDuration;
        UpdateText();
    }

    private void Update()
    {
        if (timerText == null) return;

        if (countdown)
        {
            currentTime -= Time.deltaTime;
            if (currentTime < 0f) currentTime = 0f;
        }
        else
        {
            currentTime += Time.deltaTime;
        }

        UpdateText();
    }

    public void ResetTimer()
    {
        currentTime = countdown ? turnDuration : 0f;
        UpdateText();
    }

    private void UpdateText()
    {
        int seconds = Mathf.CeilToInt(currentTime);
        int minutes = seconds / 60;
        int secs = seconds % 60;
        timerText.text = $"{minutes}:{secs:00}";
    }
}