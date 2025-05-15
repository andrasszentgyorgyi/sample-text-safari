using UnityEngine;
using TMPro;

public class VisitorCounter : MonoBehaviour
{
    public static VisitorCounter instance;

    public TextMeshProUGUI counterText;

    private int count = 0;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    public void AddVisitor()
    {
        count++;
        UpdateDisplay();
    }

    public void RemoveVisitor()
    {
        count--;
        if (count < 0) count = 0;
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        if (counterText != null)
            counterText.text = $"Visitor Count: {count}";
    }
}
