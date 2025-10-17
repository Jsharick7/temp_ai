using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum ParticleType
{
    Death,
    EnemyStrike1
}
public class PoolManager : MonoBehaviour
{
    private Dictionary<ParticleType, Queue<ParticleSystem>> particlePools = new Dictionary<ParticleType, Queue<ParticleSystem>>();

    public GameObject CollectibleItem; // Prefab to pool
    public GameObject BaseEnemyLevel1;
    public GameObject heroProjectile1;
    public ParticleSystem deathPS;
    public ParticleSystem enemyStrikePS1;

    int deathPSSize = 15;
    int poolSize = 5; // Number of objects in the pool

    private Queue<GameObject> collectiblePool = new Queue<GameObject>();
    private Queue<GameObject> EnemyL1Pool = new Queue<GameObject>();
    private Queue<GameObject> projectilePool = new Queue<GameObject>();


    void Start()
    {
        InitializeParticlePool(ParticleType.Death, deathPS, poolSize);
        InitializeParticlePool(ParticleType.EnemyStrike1, enemyStrikePS1, poolSize);

        for (int i = 0; i < poolSize; i++)
        {
            SpawnItemInPool(Instantiate(CollectibleItem), collectiblePool);
            SpawnItemInPool(Instantiate(BaseEnemyLevel1), EnemyL1Pool);
            SpawnItemInPool(Instantiate(heroProjectile1), projectilePool);
        }
    }

    /// <summary>
    /// Initializes a particle pool with the specified particle prefab and size.
    /// </summary>
    private void InitializeParticlePool(ParticleType type, ParticleSystem particlePrefab, int poolSize)
    {
        if (!particlePools.ContainsKey(type))
        {
            Queue<ParticleSystem> pool = new Queue<ParticleSystem>();
            for (int i = 0; i < poolSize; i++)
            {
                ParticleSystem instance = Instantiate(particlePrefab);
                instance.gameObject.SetActive(false);
                pool.Enqueue(instance);
            }
            particlePools[type] = pool;
        }
    }

    /// <summary>
    /// Gets a particle from the pool and activates it.
    /// </summary>
    public ParticleSystem GetParticleFromPool(ParticleType particleType, Vector3 position)
    {
        if (particlePools.TryGetValue(particleType, out Queue<ParticleSystem> pool) && pool.Count > 0)
        {
            ParticleSystem particle = pool.Dequeue();
            pool.Enqueue(particle); // Re-enqueue for reuse
            particle.transform.position = position;
            particle.gameObject.SetActive(true);
            particle.Play();
            return particle;
        }

        Debug.LogError($"No particle found in pool for {particleType}!");
        return null;
    }

    private void SpawnItemInPool<T>(T obj, Queue<T> pool)
    {
        if (obj is GameObject gameObject)
        {
            gameObject.SetActive(false);
        }
        else if (obj is ParticleSystem particleSystem)
        {
            particleSystem.gameObject.SetActive(false);
        }
        pool.Enqueue(obj);
    }

    // Get objects
    public GameObject GetCollectible(Vector3 position)
    {
        //Start coins a little off the ground
        position.y += 1;
        GameObject collectible;
        if (collectiblePool.Count > 0)
        {
            collectible = collectiblePool.Dequeue();
            collectible.SetActive(true);
        }
        else
        {
            collectible = Instantiate(CollectibleItem);
        }
        collectible.GetComponent<Rigidbody>().position = position;
        return collectible;
    }

    public GameObject GetBaseEnemy1(Vector3 position, GameObject spawnPoint)
    {
        GameObject enemy;

        if (EnemyL1Pool.Count > 0)
        {
            enemy = EnemyL1Pool.Dequeue();
            enemy.transform.position = position;
            enemy.transform.rotation = Quaternion.identity * Quaternion.AngleAxis(Random.Range(0f, 360f), Vector3.up);
            enemy.SetActive(true);
            //Debug.Log("spawning from pool");
        }
        else
        {
            enemy = Instantiate(BaseEnemyLevel1, position, Quaternion.identity);
            //Debug.Log("empty pool new instantiation");

        }
        enemy.GetComponent<EnemyController>().InitializeValues(spawnPoint);
        return enemy;
    }

    public GameObject GetProjectile1(int dmg, float speed, Transform pos, Transform target = null)
    {
        GameObject projectile;

        if (projectilePool.Count > 0)
        {
            projectile = projectilePool.Dequeue();
        }
        else
        {
            projectile = Instantiate(heroProjectile1);
        }

        projectile.transform.position = pos.position + new Vector3(0, 1, 0);
        projectile.SetActive(true);
        projectile.GetComponent<Projectile1>().projectileStats(dmg, speed, pos, target);
        return projectile;
    }

    // Return objects--TODO: THIS CAN ALL BE ONE GENERIC, Cause you're gonna have a lot more
    public void ReturnCollectible(GameObject obj)
    {
        obj.SetActive(false);
        collectiblePool.Enqueue(obj);
    }

    public void ReturnEnemyL1(GameObject enemy)
    {
        enemy.SetActive(false);
        EnemyL1Pool.Enqueue(enemy);
    }

    public void ReturnProjectile1(GameObject projectile)
    {
        projectile.SetActive(false);
        projectilePool.Enqueue(projectile);
    }

    IEnumerator ReturnParticles(GameObject obj, Queue pool)
    {
        yield return new WaitForSeconds(2); 


    }

}
