using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    // VARIABLES
    public Camera playerCamera;        
    public float attackRange = 2f;    
    public int attackDamage = 1;      
    public KeyCode attackKey = KeyCode.Mouse0;

    // WEAPON ANIMATION REFERENCES
    public Animator weaponAnimator;
    public string attackTriggerName = "Attack"; 
    public float damageDelayTime = 0.2f; 

    // NEW: SWORD TRAIL VFX REFERENCE
    public GameObject swordTrail; // Drag the SwordTrail GameObject here in the Inspector
    
    void Start()
    {
        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
            if (playerCamera == null)
            {
                Debug.LogError("Player Camera not assigned or found!");
            }
        }
        
        // Ensure the trail is disabled at the start of the game
        if (swordTrail != null)
        {
            swordTrail.SetActive(false);
        }
    }

    void Update()
    {
        // Check for the attack input
        if (Input.GetKeyDown(attackKey))
        {
            // 1. Trigger the animation immediately
            TriggerWeaponAttack();
            
            // 2. Start the function that waits for the delay before dealing damage
            Invoke("AttemptDamageRaycast", damageDelayTime);
        }
    }

    void TriggerWeaponAttack()
    {
        if (weaponAnimator != null)
        {
            // Tell the animator to transition to the attack animation
            weaponAnimator.SetTrigger(attackTriggerName);
            Debug.Log("Weapon animation triggered.");
        }
    }

    // Function called after the animation delay
    void AttemptDamageRaycast()
    {
        if (playerCamera == null) return;
        
        RaycastHit hit;
        
        // Fire a raycast from the center of the camera view
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, attackRange))
        {
            Debug.DrawRay(playerCamera.transform.position, playerCamera.transform.forward * attackRange, Color.green, 1f);
            
            SlimeHealth targetSlime = hit.collider.GetComponent<SlimeHealth>();
            
            if (targetSlime != null)
            {
                Debug.Log("Raycast hit damage dealt!");
                targetSlime.TakeDamage(attackDamage);
            }
        }
    }
    
    // PUBLIC FUNCTIONS FOR ANIMATION EVENTS
    // These must be linked via the Animation Window timeline
    
    /// <summary>
    /// Enables the sword trail effect. Called at the start of the swing animation.
    /// </summary>
    public void EnableTrail()
    {
        if (swordTrail != null)
        {
            swordTrail.SetActive(true);
        }
    }

    /// <summary>
    /// Disables the sword trail effect and clears the renderer. Called at the end of the swing animation.
    /// </summary>
    public void DisableTrail()
    {
        if (swordTrail != null)
        {
            TrailRenderer tr = swordTrail.GetComponent<TrailRenderer>();
            
            // Clear the existing trail instantly so it doesn't linger visually
            if (tr != null)
            {
                tr.Clear(); 
            }
            swordTrail.SetActive(false);
        }
    }
}