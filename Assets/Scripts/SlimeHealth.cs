using UnityEngine;

public class SlimeHealth : MonoBehaviour
{
    public int scoreValue = 10;
    public int currentHealth = 1; // Slimes die in one hit

    // PUBLIC: Called by the PlayerAttack script
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Slime destroyed! Points earned: " + scoreValue);
        
        // Give the player the score value
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(scoreValue);
        }
        
        // Destroy the slime instance
        Destroy(gameObject);
    }
}