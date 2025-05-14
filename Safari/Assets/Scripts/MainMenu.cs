using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    public TMPro.TMP_InputField nameInput;
    public void PlayGame()
    {
        GameManager.Instance.PlayerName = nameInput.text;
        // Load the next scene
        SceneManager.LoadScene("Assets/Scenes/GameScene.unity");
    }

    public void QuitGame()
    {
        // Quit the game
        Application.Quit();
    }
}
