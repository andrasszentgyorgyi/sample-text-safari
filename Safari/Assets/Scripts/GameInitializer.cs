using UnityEngine;

public class GameInitializer : MonoBehaviour
{
    void Start()
    {
        if (TimeController.Instance != null)
        {
            TimeController.Instance.StartClock();
        }
    }
}