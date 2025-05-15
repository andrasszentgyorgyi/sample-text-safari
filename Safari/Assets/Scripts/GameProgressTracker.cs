using UnityEngine;
using UnityEngine.SceneManagement;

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

    public int currentRating = 3;

    [Header("Játékvégi UI panelek")]
    public GameObject gameOverPanel;
    public GameObject gameWinPanel;

    private int consecutiveValidMonths = 0;

private void Awake()
{
    if (Instance == null) Instance = this;

    if (GameManager.Instance != null)
        currentDifficulty = GameManager.Instance.Difficulty;

    ApplyDifficultySettings();

    if (gameOverPanel != null)
        gameOverPanel.SetActive(false);
    if (gameWinPanel != null)
        gameWinPanel.SetActive(false);
}

    private void ApplyDifficultySettings()
    {
        switch (currentDifficulty)
        {
            case Difficulty.Easy:
                minVisitors = 4; //changing temporarily
                minHerbivores = 1; //ct
                minCarnivores = 1; //ct
                minMoney = 10;//changing temporarily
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

        if (currentMoney < 0 || currentAnimals == 0)
        {
            LoseGame("Csőd vagy összes állat kipusztult.");
            return;
        }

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

        currentMoney = 0;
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
        Time.timeScale = 0f;
        if (gameWinPanel != null)
            gameWinPanel.SetActive(true);
    }

    private void LoseGame(string reason)
    {
        Debug.Log($"❌ VERESÉG! Ok: {reason}");
        Time.timeScale = 0f;
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMenu()
    {   
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main Menu");
    }

    public void SetStats(int visitors, int herbivores, int carnivores, int money)
    {
        currentVisitors = visitors;
        currentHerbivores = herbivores;
        currentCarnivores = carnivores;
        currentMoney = money;
    }

    public void SetParkRating(int rating)
    {
        currentRating = rating;
        Debug.Log($"[GameProgressTracker] Park rating set to {rating}");

        if (ParkRatingUI.Instance == null)
        {
            Debug.LogWarning("[GameProgressTracker] ParkRatingUI.Instance is null!");
        }
        else
        {
            ParkRatingUI.Instance.UpdateRatingDisplay(rating);
        }
    }

}
