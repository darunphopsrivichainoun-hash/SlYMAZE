using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; 

public class GameManager : MonoBehaviour
{
    // VARIABLES
    public int pointsToWin = 5;       

    // UI REFERENCES
    public GameObject winPanel; 
    public GameObject crosshair; 
    public GameObject pauseMenuPanel; 
    
    public TextMeshProUGUI scoreGoalText; 
    public PlayerHealth playerHealthScript; 
    public TextMeshProUGUI finalScoreTextWin; 
    
    // 🟢 FIX: Changed type to Component so you can drag any script into the Inspector
    public Component cameraLookScript; 
    
    public static GameManager Instance;
    
    private int currentPoints = 0; 
    private bool goalReached = false; 
    private bool isPaused = false; 

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        UpdateScoreText();
        goalReached = false;
        isPaused = false;
        Time.timeScale = 1f; 
        
        // Ensure the camera look script is active at start
        if (cameraLookScript != null)
        {
            // Cast to MonoBehaviour to access .enabled
            (cameraLookScript as MonoBehaviour).enabled = true;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!winPanel.activeSelf) 
            {
                TogglePause();
            }
        }
    }

    void UpdateScoreText()
    {
        if (scoreGoalText != null)
        {
            scoreGoalText.text = $"Score: {currentPoints} / {pointsToWin}";
        }
    }

    public void AddScore(int amount)
    {
        if (goalReached) return;
        
        currentPoints += amount;
        UpdateScoreText();
        
        if (currentPoints >= pointsToWin)
        {
            goalReached = true;
        }
    }

    public int GetCurrentScore()
    {
        return currentPoints;
    }
    
    public void WinGame() 
    {
        Debug.Log("LEVEL COMPLETE! Final Score: " + currentPoints);
        
        if (finalScoreTextWin != null)
        {
            finalScoreTextWin.text = $"FINAL SCORE: {currentPoints}";
        }

        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }
        
        // Disable camera look script upon winning
        if (cameraLookScript != null)
        {
            (cameraLookScript as MonoBehaviour).enabled = false;
        }
        
        // Hide in-game UI elements
        if (crosshair != null) crosshair.SetActive(false);
        if (scoreGoalText != null) scoreGoalText.gameObject.SetActive(false);

        if (playerHealthScript != null && playerHealthScript.healthText != null)
        {
            playerHealthScript.healthText.gameObject.SetActive(false); 
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
    }

    // Allows the ExitDoor script to check the win condition.
    public bool IsGoalReached()
    {
        return goalReached;
    }
    
    // --- PAUSE MENU FUNCTIONS ---
    
    public void TogglePause()
    {
        if (isPaused)
        {
            ContinueGame();
        }
        else
        {
            PauseGame();
        }
    }

    private void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f; 
        pauseMenuPanel.SetActive(true);
        
        // 🟢 FIX: Disable the script that handles camera movement
        if (cameraLookScript != null)
        {
            (cameraLookScript as MonoBehaviour).enabled = false;
        }
        
        // Show cursor and hide crosshair
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (crosshair != null) crosshair.SetActive(false);
    }
    
    public void ContinueGame()
    {
        isPaused = false;
        Time.timeScale = 1f; 
        pauseMenuPanel.SetActive(false);
        
        // 🟢 FIX: Enable the script to restore camera movement
        if (cameraLookScript != null)
        {
            (cameraLookScript as MonoBehaviour).enabled = true;
        }
        
        // Hide cursor and show crosshair
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (crosshair != null) crosshair.SetActive(true);
    }

    public void ExitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu"); 
    }
    
    public void ReturnToMenu()
    {
        ExitToMenu(); 
    }
}