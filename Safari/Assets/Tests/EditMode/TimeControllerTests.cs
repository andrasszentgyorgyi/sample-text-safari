
using NUnit.Framework;

public class TimeControllerTests
{
    private class TimeControllerLogicStub
    {
        public enum TimeSpeed { Normal = 1, Fast = 2, VeryFast = 4 }

        public TimeSpeed currentSpeed = TimeSpeed.Normal;
        public float gameHours = 0f;
        public int day = 1;
        public int week = 1;

        private float realSecondsPerGameHour = 2f;
        private float timeAccumulator = 0f;

        public void Tick(float deltaTime)
        {
            float delta = deltaTime * (int)currentSpeed;
            timeAccumulator += delta;

            while (timeAccumulator >= realSecondsPerGameHour)
            {
                gameHours++;
                timeAccumulator -= realSecondsPerGameHour;

                if (gameHours >= 24f)
                {
                    gameHours = 0f;
                    day++;

                    if ((day - 1) % 7 == 0 && day != 1)
                    {
                        week++;
                    }
                }
            }
        }
    }

    [Test]
    public void Tick_AdvancesHoursCorrectly()
    {
        var tc = new TimeControllerLogicStub();
        tc.Tick(2f); // 1 óra
        tc.Tick(2f); // 2 óra
        Assert.AreEqual(2f, tc.gameHours);
    }

    [Test]
    public void DayIncrementsAfter24Hours()
    {
        var tc = new TimeControllerLogicStub();
        for (int i = 0; i < 24; i++)
        {
            tc.Tick(2f);
        }
        Assert.AreEqual(0f, tc.gameHours);
        Assert.AreEqual(2, tc.day);
    }

    [Test]
    public void WeekIncrementsEvery7Days()
    {
        var tc = new TimeControllerLogicStub();
        for (int d = 0; d < 14 * 24; d++) // 14 nap = 336 óra
        {
            tc.Tick(2f); // minden óra
        }
        Assert.AreEqual(15, tc.day);
        Assert.AreEqual(3, tc.week);
    }
}
