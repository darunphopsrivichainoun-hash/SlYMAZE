using UnityEngine;

public class SpawnActivator : MonoBehaviour
{
    private bool hasBeenActivated = false;

    // This function is called when another object enters the collider that is marked as 'Is Trigger'
    private void OnTriggerEnter(Collider other)
    {
        // 1. Check if the object entering is the Player and if we haven't activated yet
        if (other.CompareTag("Player") && !hasBeenActivated)
        {
            // 2. Find the SpawnManager in the scene
            SpawnManager spawnManager = FindObjectOfType<SpawnManager>();

            if (spawnManager != null)
            {
                // 3. Tell the SpawnManager to start spawning enemies
                spawnManager.ActivateSpawning();
                hasBeenActivated = true;
                
                // OPTIONAL: Destroy this trigger once it has served its purpose
                Destroy(gameObject);
            }
        }
    }
}