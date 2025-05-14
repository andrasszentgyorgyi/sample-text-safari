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

        visitorsText.text = $"Látogatók: {tracker.currentVisitors} / {tracker.minVisitors}";
        herbivoresText.text = $"Növényevők: {tracker.currentHerbivores} / {tracker.minHerbivores}";
        carnivoresText.text = $"Ragadozók: {tracker.currentCarnivores} / {tracker.minCarnivores}";
        moneyText.text = $"Pénz: {tracker.currentMoney} / {tracker.minMoney}";
    }
}
