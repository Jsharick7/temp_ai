using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnGenerator : MonoBehaviour
{
    private PoolManager objectPool;
    private float spawnTimer;
    private float timeToSpawn = 4f;
    private List<GameObject> spawnedEnemies;
    public int enemySpawnMax = 10;
    private Vector3 generatorLocation;

    void Start()
    {
        spawnedEnemies = new List<GameObject>();
        objectPool = GameObject.FindGameObjectWithTag("PoolManager").GetComponent<PoolManager>();
        generatorLocation = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (spawnTimer >= 0)
        {
            spawnTimer -= Time.deltaTime;
        }
        else { spawnTimer = timeToSpawn; SpawnEnemy(); }
    }

    private void SpawnEnemy()
    {
        if(spawnedEnemies.Count < enemySpawnMax)
        {
            GameObject enemyToSpawn = objectPool.GetBaseEnemy1(GenerateRandomPosition(), gameObject);
            spawnedEnemies.Add(enemyToSpawn);
        }
    }

    Vector3 GenerateRandomPosition()
    {
        // Get a random offset within the range (in X and Z for 2D, X, Y, Z for 3D)
        float randomX = Random.Range(-10, 10);
        float randomZ = Random.Range(-10, 10);  


        // Calculate the new position as offset (y should be 0, not transform.y, otherwise we just add the 2 values)
        Vector3 randomPosition = new Vector3(randomX, 0, randomZ);

        // Add the offset to the object's current position
        //Debug.Log("Enemy Spawned at " + generatorLocation + randomPosition);
        return generatorLocation + randomPosition;
    }

    public void RemoveEnemyFromPool(GameObject enemy)
    {
        Debug.Log("Returning from whence you came");
        if (spawnedEnemies.Contains(enemy))
        {
            spawnedEnemies.Remove(enemy);
        }
        else
        {
            Debug.LogError("WTF that enemy didn't have a spawn point?");
        }

    }
}
