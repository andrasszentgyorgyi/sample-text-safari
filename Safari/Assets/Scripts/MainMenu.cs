using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenu : MonoBehaviour
{
    public TMP_InputField nameInput;
    public TMP_Dropdown difficultyDropdown;

    public void PlayGame()
    {
        GameManager.Instance.PlayerName = nameInput.text;

        GameManager.Instance.Difficulty = (GameProgressTracker.Difficulty)difficultyDropdown.value;

        SceneManager.LoadScene("Assets/Scenes/GameScene.unity");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
