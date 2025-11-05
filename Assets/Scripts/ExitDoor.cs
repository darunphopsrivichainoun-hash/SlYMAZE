using UnityEngine;

public class ExitDoor : MonoBehaviour
{
    // This function is called when another object enters the collider that is marked as 'Is Trigger'
    private void OnTriggerEnter(Collider other)
    {
        // 1. Check if the object entering is the Player
        if (other.CompareTag("Player"))
        {
            // 2. Check if the goal (score) has been reached using the public function we added
            if (GameManager.Instance != null && GameManager.Instance.IsGoalReached())
            {
                // Goal reached AND Player is at the exit, so the player wins.
                GameManager.Instance.WinGame();
            }
            else
            {
                // Goal not reached yet. Display a message to the console.
                Debug.Log("The exit is locked! You must reach the score goal first.");
                // Optional: You could add code here to display a UI message to the player.
            }
        }
    }
}