using UnityEngine;

public class Collectible : MonoBehaviour
{
    public int pointValue = 1;

    private void OnTriggerEnter(Collider other)
    {
        // Check if the object that hit us is the Player
        if (other.CompareTag("Player"))
        {
            // 1. Tell the GameManager to update the score using the new function
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(pointValue);
            }
            
            // 2. Destroy the collectible object
            Destroy(gameObject);
        }
    }
}