using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Projectile1 : MonoBehaviour
{
    PoolManager pool;
    Rigidbody rb;
    Transform firePoint;
    [SerializeField] private ParticleSystem projectileStrikeParticles;
    float projectileSpeed = 20f;
    int damage;
    float lifespan = 5;
    void Start()
    {

    }
    private void Awake()
    {
        if (pool == null)
        {
            pool = GameObject.FindGameObjectWithTag("PoolManager").GetComponent<PoolManager>();
        }
        if (firePoint == null)
        {
            firePoint = transform;
        }
        Rigidbody rb = gameObject.GetComponent<Rigidbody>();
    }
    private void OnEnable()
    {
        
        if(rb == null)
        rb = GetComponent<Rigidbody>();
        
    }
    void Update()
    {
        if(lifespan > 0) 
        { 
            lifespan-= Time.deltaTime; 
        }
        else 
        { 
            pool.ReturnProjectile1(gameObject); 
        }
        
    }
    public void projectileStats(int dmg, float speed, Transform start, Transform target = null)
    {
        lifespan = 5;
        damage = dmg;
        firePoint = start;
        firePoint.LookAt(target != null ? target.position : start.position);
        projectileSpeed = speed;
        rb.linearVelocity = firePoint.forward * projectileSpeed;

    }

    private void OnTriggerEnter(Collider other)  //ADJUST LATER TO LET PROJECTILES CRIT
    {
        if(other.tag == "enemy")
        {
            if(other.GetComponent<IDamageable>() != null)
            {
                other.GetComponent<IDamageable>().TakeDamage(damage, false, firePoint.gameObject, RecoilType.Long);
                pool.ReturnProjectile1(gameObject);
            }
        }

        
    }

}
