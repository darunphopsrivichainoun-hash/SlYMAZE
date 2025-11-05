using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; 

public class PlayerHealth : MonoBehaviour
{
    // VARIABLES
    public int maxHealth = 3;           
    public float invincibilityDuration = 2.0f; 

    // VISUAL FEEDBACK VARIABLES
    public Renderer playerRenderer; 
    private Color originalColor;
    
    // UI REFERENCES
    public GameObject gameOverPanel;
    public GameObject crosshair; 
    
    // NEW FIX: References to in-game UI to hide on death
    public TextMeshProUGUI healthText; 
    public TextMeshProUGUI scoreGoalText; 
    
    // AUDIO VARIABLE
    public AudioClip hitSoundClip;
    private AudioSource audioSource;
    
    // Private variables
    private int currentHealth;
    private float invincibilityTimer;
    
    void Start()
    {
        Time.timeScale = 1f; 
        currentHealth = maxHealth;
        invincibilityTimer = 0f;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        
        // Ensure UI is active at start
        if (crosshair != null) crosshair.SetActive(true);
        if (healthText != null) healthText.gameObject.SetActive(true);
        if (scoreGoalText != null) scoreGoalText.gameObject.SetActive(true);

        UpdateHealthText();
        
        audioSource = GetComponent<AudioSource>();
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        if (playerRenderer != null)
        {
            originalColor = playerRenderer.material.color;
        }
    }

    void Update()
    {
        if (invincibilityTimer > 0)
        {
            invincibilityTimer -= Time.deltaTime;
            HandleVisualFeedback();
        }
        else if (playerRenderer != null && playerRenderer.material.color != originalColor)
        {
            playerRenderer.material.color = originalColor;
        }
    }
    
    void HandleVisualFeedback()
    {
        if (playerRenderer == null) return;
        
        float flashTime = 0.1f;
        
        if (Mathf.Floor(invincibilityTimer / flashTime) % 2 == 0)
        {
            playerRenderer.material.color = originalColor;
        }
        else
        {
            playerRenderer.material.color = Color.red;
        }
    }

    void UpdateHealthText()
    {
        if (healthText != null)
        {
            healthText.text = $"Health: {currentHealth}";
        }
    }

    public void TakeDamage(int damageAmount)
    {
        if (invincibilityTimer <= 0)
        {
            currentHealth -= damageAmount;
            
            UpdateHealthText();

            if (audioSource != null && hitSoundClip != null)
            {
                audioSource.PlayOneShot(hitSoundClip);
            }
            
            invincibilityTimer = invincibilityDuration;

            Debug.Log("Player hit! Health remaining: " + currentHealth);

            if (currentHealth <= 0)
            {
                Die();
            }
        }
    }

    void Die()
    {
        Debug.Log("GAME OVER!");
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        
        // FIX: Hide all in-game UI
        if (crosshair != null) crosshair.SetActive(false);
        if (healthText != null) healthText.gameObject.SetActive(false);
        if (scoreGoalText != null) scoreGoalText.gameObject.SetActive(false);
        
        if (playerRenderer != null)
        {
            playerRenderer.material.color = originalColor;
        }
        
        Cursor.lockState = CursorLockMode.None; 
        Cursor.visible = true;                  

        Time.timeScale = 0f; 
    }
    
    public void RestartLevel()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
    }
}