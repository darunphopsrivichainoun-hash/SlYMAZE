using UnityEngine;

public class MusicController : MonoBehaviour
{
    // Static reference to ensure only one instance of music exists
    private static MusicController instance = null;

    void Awake()
    {
        // 1. Check if an instance of the music controller already exists
        if (instance != null && instance != this)
        {
            // If another instance exists, destroy this new one
            Destroy(gameObject);
            return;
        }

        // 2. Set this instance as the singleton instance
        instance = this;
        
        // 3. CRITICAL: Prevent this GameObject from being destroyed when a new scene loads
        DontDestroyOnLoad(gameObject);
    }
}