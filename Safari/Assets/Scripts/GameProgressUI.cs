using UnityEngine;
using TMPro;

public class GameProgressUI : MonoBehaviour
{
    public TextMeshProUGUI visitorsText;
    public TextMeshProUGUI herbivoresText;
    public TextMeshProUGUI carnivoresText;
    public TextMeshProUGUI moneyText;

    void Update()
    {
        var tracker = GameProgressTracker.Instance;
        if (tracker == null) return;

        visitorsText.text = $"Visitors: {tracker.currentVisitors} / {tracker.minVisitors}";
        herbivoresText.text = $"Herbivores: {tracker.currentHerbivores} / {tracker.minHerbivores}";
        carnivoresText.text = $"Carnivores: {tracker.currentCarnivores} / {tracker.minCarnivores}";
        moneyText.text = $"Income: {tracker.currentMoney} / {tracker.minMoney}";
    }
}
