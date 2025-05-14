using TMPro;
using UnityEngine;

public class GameProgressCompactUI : MonoBehaviour
{
    public TextMeshProUGUI visitorsText;
    public TextMeshProUGUI herbivoresText;
    public TextMeshProUGUI carnivoresText;
    public TextMeshProUGUI moneyText;

    void Update()
    {
        var tracker = GameProgressTracker.Instance;
        if (tracker == null) return;
        Color darkerGreen = new Color(0.1f, 0.6f, 0.1f);

        // Látogatók
        visitorsText.text = $"{tracker.currentVisitors}";
        visitorsText.color = tracker.currentVisitors >= tracker.minVisitors ? darkerGreen : Color.red;

        // Növényevők
        herbivoresText.text = $"{tracker.currentHerbivores}";
        herbivoresText.color = tracker.currentHerbivores >= tracker.minHerbivores ? darkerGreen : Color.red;

        // Ragadozók
        carnivoresText.text = $"{tracker.currentCarnivores}";
        carnivoresText.color = tracker.currentCarnivores >= tracker.minCarnivores ? darkerGreen : Color.red;

        // Pénz
        moneyText.text = $"{tracker.currentMoney}";
        moneyText.color = tracker.currentMoney >= tracker.minMoney ? darkerGreen : Color.red;
    }
}
