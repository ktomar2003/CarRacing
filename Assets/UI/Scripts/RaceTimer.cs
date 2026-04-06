using TMPro;
using UnityEngine;

public class RaceTimer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;

    private float raceTime = 0f;
    private bool timerRunning = false;

    public void StartTimer()
    {
        raceTime = 0f;
        timerRunning = true;
    }

    public void StopTimer()
    {
        timerRunning = false;
    }

    void Update()
    {
        if (timerRunning)
        {
            raceTime += Time.deltaTime;
            UpdateTimerUI();
        }
    }

    private void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(raceTime / 60f);
        int seconds = Mathf.FloorToInt(raceTime % 60f);
        int milliseconds = Mathf.FloorToInt((raceTime * 1000) % 1000);

        timerText.text = $"Time: {minutes:00}:{seconds:00}:{milliseconds:000}";
    }
}
