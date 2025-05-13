using UnityEngine;

public class GameProgressTracker : MonoBehaviour
{
    public static GameProgressTracker Instance;

    public enum Difficulty { Easy, Medium, Hard }
    public Difficulty currentDifficulty = Difficulty.Medium;

    [Header("Minimum követelmények (automatikusan állítva)")]
    public int minVisitors;
    public int minHerbivores;
    public int minCarnivores;
    public int minMoney;

    [Header("Aktuális értékek")]
    public int currentVisitors;
    public int currentHerbivores;
    public int currentCarnivores;
    public int currentMoney;
    public int currentAnimals;

    private int consecutiveValidMonths = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        ApplyDifficultySettings();
    }

    private void ApplyDifficultySettings()
    {
        switch (currentDifficulty)
        {
            case Difficulty.Easy:
                minVisitors = 10;
                minHerbivores = 3;
                minCarnivores = 2;
                minMoney = 500;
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

    public void EvaluateMonth()
    {
        Debug.Log($"📊 Hónap végi értékek: {currentVisitors} látogató, {currentHerbivores} növényevő, {currentCarnivores} húsevő, {currentMoney} pénz");

        // Azonnali bukás: csőd vagy állatkipusztulás
        if (currentMoney < 0 || currentAnimals == 0)
        {
            LoseGame("Csőd vagy összes állat kipusztult.");
            return;
        }

        // Feltételek ellenőrzése
        bool allGood =
            currentVisitors >= minVisitors &&
            currentHerbivores >= minHerbivores &&
            currentCarnivores >= minCarnivores &&
            currentMoney >= minMoney;

        if (!allGood)
        {
            LoseGame("A havi követelmények nem teljesültek.");
            return;
        }

        consecutiveValidMonths++;
        Debug.Log($"✅ Hónap teljesítve! ({consecutiveValidMonths}/{GetTargetMonths()})");

        if (consecutiveValidMonths >= GetTargetMonths())
        {
            WinGame();
        }

        // Havonta újra számoljuk a látogatókat
        currentVisitors = 0;
    }

    private int GetTargetMonths()
    {
        switch (currentDifficulty)
        {
            case Difficulty.Easy: return 3;
            case Difficulty.Medium: return 6;
            case Difficulty.Hard: return 12;
            default: return 6;
        }
    }

    private void WinGame()
    {
        Debug.Log("🎉 GYŐZELEM! Teljesítetted a feltételeket egymást követő hónapokon át.");
        // TODO: UI panel vagy jelenetváltás
    }

    private void LoseGame(string reason)
    {
        Debug.Log($"❌ VERESÉG! Ok: {reason}");
        // TODO: UI panel vagy jelenetváltás
    }

    public void SetStats(int visitors, int herbivores, int carnivores, int money)
    {
        currentVisitors = visitors;
        currentHerbivores = herbivores;
        currentCarnivores = carnivores;
        currentMoney = money;
    }
}