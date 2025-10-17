using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SpawnPointHealth : MonoBehaviour, IDamageable
{
    [SerializeField]
    int enemyMaxHealth;
    int enemyCurrentHealth;
    bool isDead;
    EnemyDropItems dropScript;
    PoolManager objectPool;
    [SerializeField]
    // Start is called before the first frame update
    void Start()
    {
        objectPool = GameObject.FindGameObjectWithTag("PoolManager").GetComponent<PoolManager>();

        enemyCurrentHealth = enemyMaxHealth;
        if (GetComponent<EnemyDropItems>() != null)
        {
            dropScript = GetComponent<EnemyDropItems>();
        }
    }

    public void TakeDamage (int damage, bool isCrit, GameObject attackingPlayer, RecoilType recoil)
    {
        enemyCurrentHealth -= damage;
        objectPool.GetParticleFromPool(ParticleType.EnemyStrike1, transform.position);
        if (enemyCurrentHealth <= 0 && !isDead)
        {
            isDead = true;
            dropScript.dropItems(attackingPlayer);
            Destroy(gameObject);
        }
    }


}
