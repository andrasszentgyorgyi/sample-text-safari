using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TimeController : MonoBehaviour
{
    public static TimeController Instance { get; private set; }

    public enum TimeSpeed { Normal = 1, Fast = 2, VeryFast = 4 }

    public TimeSpeed currentSpeed = TimeSpeed.Normal;
    public float gameHours = 8f; // kezdő idő
    public int day = 1;
    public int week = 1;

    public TextMeshProUGUI timeDisplayText;

    private float realSecondsPerGameHour = 2f;
    private float timeAccumulator = 0f;

    public bool isRunning = false;
    public bool isPaused = false;

    public delegate void HourPassed();
    public static event HourPassed OnHourPassed;
    public delegate void MonthPassed();
    public static event HourPassed OnMonthPassed;

    void Awake()
    {
        // Singleton inicializálás
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    void Update()
    {
        if (!isRunning || isPaused) return;

        float delta = Time.deltaTime * (int)currentSpeed;
        timeAccumulator += delta;

        while (timeAccumulator >= realSecondsPerGameHour)
        {
            gameHours++;
            timeAccumulator -= realSecondsPerGameHour;

            OnHourPassed?.Invoke();

            if (gameHours >= 24f)
            {
                gameHours = 0f;
                day++;

                // Hét váltás minden 7. napon (pl. 8, 15, 22...)
                if ((day - 1) % 7 == 0 && day != 1)
                {
                    week++;
                }

                // Hónap váltás minden 28. napon
                if (day % 28 == 0)
                {
                    OnMonthPassed?.Invoke();
                    GameProgressTracker.Instance.EvaluateMonth();
                }
            }
        }

        if (timeDisplayText != null)
        {
            int month = ((day - 1) / 28) + 1;
            int weekInMonth = ((day - 1) % 28) / 7 + 1;
            int dayInWeek = ((day - 1) % 7) + 1;

            timeDisplayText.text = $"Month: {month}, Week: {weekInMonth}, Day: {dayInWeek}, Hour: {Mathf.FloorToInt(gameHours):00}:00";
        }
    }

    public void StartClock()
    {
        gameHours = 0f;
        day = 1;
        week = 1;

        isRunning = true;
        isPaused = false;
    }

    public void SetSpeed(int speedLevel)
    {
        if (isPaused)
        {
            isPaused = false;
        }
        currentSpeed = (TimeSpeed)Mathf.Clamp(speedLevel, 1, 4);
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
    }
}
