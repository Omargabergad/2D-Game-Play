using UnityEngine;
using UnityEngine.SceneManagement; // This is required to switch scenes!


public class MenuController : MonoBehaviour
{
    // This function will be called by your "Start Game" button
    public string gameSceneName = "Level_1";
    public void StartGame()
    {
        // Make sure your game scene is actually named "Level_1"
        SceneManager.LoadScene("Level_1");
    }

    // This function will be called by your "Try Again" button on the Game Over screen
    public void RetryGame()
    {
        SceneManager.LoadScene("Level_1");
    }

    // This function will be called by a "Main Menu" button (if you want to add one)
    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void StartGameEasy()
    {
        PlayerPrefs.SetInt("SelectedDifficulty", 0); // Save 0 for Easy
        SceneManager.LoadScene(gameSceneName);
    }

    public void StartGameMedium()
    {
        PlayerPrefs.SetInt("SelectedDifficulty", 1); // Save 1 for Medium
        SceneManager.LoadScene(gameSceneName);
    }

    public void StartGameHard()
    {
        PlayerPrefs.SetInt("SelectedDifficulty", 2); // Save 2 for Hard
        SceneManager.LoadScene(gameSceneName);
    }

    // Optional: A function to quit the game completely
    public void QuitGame()
    {
        Debug.Log("Game is exiting...");
        Application.Quit();
    }
}