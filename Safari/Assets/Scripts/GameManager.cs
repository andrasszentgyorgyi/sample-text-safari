using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public string PlayerName { get; set; }
    public GameProgressTracker.Difficulty Difficulty { get; set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Ne törlődjön jelenetváltáskor
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
