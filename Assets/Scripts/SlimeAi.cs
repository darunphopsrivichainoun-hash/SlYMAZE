using UnityEngine;
using UnityEngine.AI;

public class SlimeAI : MonoBehaviour
{
    private NavMeshAgent agent;
    private Transform playerTarget; // Changed to private: Slime finds the player automatically
    
    // The public chaseRange variable is now removed entirely.
    public int damageAmount = 1; 

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        // AUTOMATICALLY FIND PLAYER:
        // We find the player using the "Player" tag at the start of the scene.
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTarget = player.transform;
        } 
        else
        {
            Debug.LogError("Slime cannot find Player! Make sure Player has the tag 'Player'.");
        }
    }

    void Update()
    {
        // RELENTLESS CHASE LOGIC:
        // If the player exists, set the destination to the player's position every frame.
        // This makes the chase range infinite, solving your request for 6969696969669 range.
        if (playerTarget != null)
        {
            agent.SetDestination(playerTarget.position);
        }
    }

    // This function runs when the Slime's trigger collider hits another collider
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object we hit has the "Player" tag
        if (other.CompareTag("Player"))
        {
            // Get the PlayerHealth component from the object that was hit
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

            // If the script exists, deal damage
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damageAmount);
            }
        }
    }
}