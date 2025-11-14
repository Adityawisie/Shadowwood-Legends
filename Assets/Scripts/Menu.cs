using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Load the gameplay scene
    public void StartGame()
    {
        // Change "GameScene" to your gameplay scene name
        SceneManager.LoadScene("Game");
    }

    // Quit the game
    public void ExitGame()
    {
        Debug.Log("Game Quit!"); // Works in editor
        Application.Quit();      // Works in build
    }
}
