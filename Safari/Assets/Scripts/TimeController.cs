using UnityEngine;
using UnityEngine.UI;

public class TimeController : MonoBehaviour
{
    public enum TimeSpeed { Normal = 1, Fast = 2, VeryFast = 4 }

    public TimeSpeed currentSpeed = TimeSpeed.Normal;
    public float gameHours = 8f; // kezdő idő (reggel 8)
    public int day = 1;
    public int week = 1;

    public Text timeDisplayText; // opcionális, UI elemekhez

    private float realSecondsPerGameHour = 2f; // alap tempó: 1 játékóra = 2 másodperc
    private float timeAccumulator = 0f;

    void Update()
    {
        float delta = Time.deltaTime * (int)currentSpeed;
        timeAccumulator += delta;

        while (timeAccumulator >= realSecondsPerGameHour)
        {
            gameHours++;
            timeAccumulator -= realSecondsPerGameHour;

            if (gameHours >= 24f)
            {
                gameHours = 0f;
                day++;

                if (day % 7 == 1) // új hét minden 7 nap után
                {
                    week++;
                }
            }
        }

        if (timeDisplayText != null)
        {
            timeDisplayText.text = $"Week {week}, Day {day}, {Mathf.FloorToInt(gameHours):00}:00";
        }
    }

    public void SetSpeed(int speedLevel)
    {
        currentSpeed = (TimeSpeed)Mathf.Clamp(speedLevel, 1, 4);
    }
}
