using UnityEngine;
using TMPro;

public class GameSceneUI : MonoBehaviour
{
    public TMP_Text playerNameText;

    void Start()
    {
        if (GameManager.Instance != null)
        {
            playerNameText.text = "Játékos: " + GameManager.Instance.PlayerName;
        }
    }
}
