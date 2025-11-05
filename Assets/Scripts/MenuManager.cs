using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    // VARIABLES
    // CRITICAL: Type the exact name of your main game level scene here (e.g., "Level1" or "MainScene")
    public string gameSceneName = "YOUR_MAIN_GAME_SCENE_NAME";

    // This function is assigned to the "Start Game" button's OnClick event.
    public void StartGame()
    {
        if (string.IsNullOrEmpty(gameSceneName))
        {
            Debug.LogError("Game Scene Name is not set in the Inspector! Cannot load level.");
            return;
        }
        
        // Load the main game scene
        SceneManager.LoadScene(gameSceneName);
    }

    // This function is assigned to the "Quit" button's OnClick event.
    public void QuitGame()
    {
        Debug.Log("Quitting Application...");
        
        // This stops the game in the Unity Editor
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        // This closes the application when built
        #else
            Application.Quit();
        #endif
    }
}