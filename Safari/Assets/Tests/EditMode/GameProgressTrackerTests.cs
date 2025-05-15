
using NUnit.Framework;

public class GameProgressTrackerTests
{
    private class GameProgressTrackerStub
    {
        public enum Difficulty { Easy, Medium, Hard }
        public Difficulty currentDifficulty = Difficulty.Medium;

        public int minVisitors;
        public int minHerbivores;
        public int minCarnivores;
        public int minMoney;

        public void ApplyDifficultySettings()
        {
            switch (currentDifficulty)
            {
                case Difficulty.Easy:
                    minVisitors = 4;
                    minHerbivores = 1;
                    minCarnivores = 1;
                    minMoney = 10;
                    break;
                case Difficulty.Medium:
                    minVisitors = 15;
                    minHerbivores = 4;
                    minCarnivores = 3;
                    minMoney = 750;
                    break;
                case Difficulty.Hard:
                    minVisitors = 20;
                    minHerbivores = 6;
                    minCarnivores = 4;
                    minMoney = 1000;
                    break;
            }
        }
    }

    [Test]
    public void MediumDifficulty_SetsCorrectRequirements()
    {
        var tracker = new GameProgressTrackerStub();
        tracker.currentDifficulty = GameProgressTrackerStub.Difficulty.Medium;
        tracker.ApplyDifficultySettings();

        Assert.AreEqual(15, tracker.minVisitors);
        Assert.AreEqual(4, tracker.minHerbivores);
        Assert.AreEqual(3, tracker.minCarnivores);
        Assert.AreEqual(750, tracker.minMoney);
    }

    [Test]
    public void EasyDifficulty_SetsCorrectRequirements()
    {
        var tracker = new GameProgressTrackerStub();
        tracker.currentDifficulty = GameProgressTrackerStub.Difficulty.Easy;
        tracker.ApplyDifficultySettings();

        Assert.AreEqual(4, tracker.minVisitors);
        Assert.AreEqual(1, tracker.minHerbivores);
        Assert.AreEqual(1, tracker.minCarnivores);
        Assert.AreEqual(10, tracker.minMoney);
    }

    [Test]
    public void HardDifficulty_SetsCorrectRequirements()
    {
        var tracker = new GameProgressTrackerStub();
        tracker.currentDifficulty = GameProgressTrackerStub.Difficulty.Hard;
        tracker.ApplyDifficultySettings();

        Assert.AreEqual(20, tracker.minVisitors);
        Assert.AreEqual(6, tracker.minHerbivores);
        Assert.AreEqual(4, tracker.minCarnivores);
        Assert.AreEqual(1000, tracker.minMoney);
    }
}
