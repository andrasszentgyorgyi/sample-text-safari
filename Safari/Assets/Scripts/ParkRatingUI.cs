using UnityEngine;
using TMPro;

public class ParkRatingUI : MonoBehaviour
{
    public static ParkRatingUI Instance;

    [SerializeField] private TextMeshProUGUI ratingText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        Instance = this;
        Debug.Log("[ParkRatingUI] Singleton instance set.");
    }

    private void Start()
    {
        Debug.Log("[ParkRatingUI] Start - Initial rating: " + GameProgressTracker.Instance.currentRating);
        UpdateRatingDisplay(GameProgressTracker.Instance.currentRating);
    }

    public void UpdateRatingDisplay(int rating)
    {
        rating = Mathf.Clamp(rating, 1, 5);
        ratingText.text = $"Park Rating: {rating}/5";
        Debug.Log("[ParkRatingUI] Updated UI rating text to: " + ratingText.text);
    }
}
