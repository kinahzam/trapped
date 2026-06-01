using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public float timeLeft = 180f; // ✅ 3 minutes
    public TMP_Text timerText;

    [Header("Timer Settings")]
    public float warningTime = 10f;

    private bool isRunning = true;
    private bool playerDead = false;

    void Start()
    {
        UpdateTimerUI(timeLeft);
    }

    void Update()
    {
        if (!isRunning || playerDead) return;

        if (timeLeft > 0)
        {
            timeLeft -= Time.deltaTime;
            UpdateTimerUI(timeLeft);

            if (timeLeft <= warningTime)
                timerText.color = Color.red;
        }
        else
        {
            timeLeft = 0;
            isRunning = false;
            UpdateTimerUI(timeLeft);
            TimerEnd();
        }
    }

    void UpdateTimerUI(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        timerText.text = minutes.ToString("00") + ":" + seconds.ToString("00");
    }

    void TimerEnd()
    {
        Debug.Log("TIME UP - PLAYER FAILED");
        Time.timeScale = 0f;
    }

    public void StopTimerOnPlayerDeath()
    {
        playerDead = true;
        isRunning = false;
        Debug.Log("Player Dead - Timer Stopped");
    }
}
