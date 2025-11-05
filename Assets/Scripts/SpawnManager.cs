using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    // VARIABLES TO ASSIGN IN THE INSPECTOR
    public GameObject slimePrefab;       
    public GameObject goblinPrefab; 
    
    public GameObject spawnPointsParent; 

    public float spawnInterval = 5f;     
    public int maxSlimes = 5;            

    // Spawning control switch
    private bool isSpawningActive = false; 

    // PRIVATE VARIABLES
    private Transform[] spawnPoints;
    private float spawnTimer;

    void Start()
    {
        if (spawnPointsParent != null)
        {
            spawnPoints = spawnPointsParent.GetComponentsInChildren<Transform>();
        }

        // 🟢 FIX FOR REPLAY: Check if the activation trigger exists in the scene.
        // If it was destroyed in the previous run (is null), we activate spawning immediately.
        GameObject activatorTrigger = GameObject.Find("SlimeActivatorTrigger");
        
        if (activatorTrigger == null)
        {
            ActivateSpawning();
        }
        
        spawnTimer = spawnInterval;
    }

    void Update()
    {
        if (!isSpawningActive) return;

        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0)
        {
            AttemptSpawnEnemy(); 
            spawnTimer = spawnInterval;
        }
    }
    
    // Called by the SpawnActivator trigger when the player enters
    public void ActivateSpawning()
    {
        if (isSpawningActive == false)
        {
            isSpawningActive = true;
            Debug.Log("Slime Spawning Activated!");
        }
    }


    void AttemptSpawnEnemy()
    {
        // Check if the current number of enemies is less than the max
        if (GameObject.FindGameObjectsWithTag("Enemy").Length < maxSlimes)
        {
            // Set the probability (30% chance to spawn the harder enemy)
            float spawnChance = Random.Range(0f, 1f);
            
            if (spawnChance < 0.3f) 
            {
                SpawnEnemy(goblinPrefab);
            }
            else
            {
                SpawnEnemy(slimePrefab);
            }
        }
    }

    void SpawnEnemy(GameObject enemyPrefab) 
    {
        if (spawnPoints != null && spawnPoints.Length > 1)
        {
            int randomSpawnIndex = Random.Range(1, spawnPoints.Length);
            Transform spawnLocation = spawnPoints[randomSpawnIndex];

            if (enemyPrefab != null)
            {
                GameObject newEnemy = Instantiate(enemyPrefab, spawnLocation.position, Quaternion.identity);
                newEnemy.tag = "Enemy"; 
            }
            else
            {
                Debug.LogError("Enemy Prefab is missing in the Inspector or argument is null!");
            }
        }
        else
        {
            Debug.LogError("No spawn points found or assigned! Check 'Spawn Points Parent'.");
        }
    }
}