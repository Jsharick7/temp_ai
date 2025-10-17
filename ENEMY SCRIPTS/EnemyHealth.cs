using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using Unity;
using UnityEngine.AI;
using UnityEngine.UI;
using TMPro;
using UnityEngine.UIElements;
using UnityEngine.TextCore.Text;
using Unity.VisualScripting;


public class EnemyHealth : MonoBehaviour, IDamageable
{
    [SerializeField]
    int enemyMaxHealth;
    int enemyCurrentHealth;
    bool isDead;
    Animator animator;
    PoolManager objectPool;
    EnemyDropItems dropScript;
    GameObject spawnPool;
    EnemyDissolver dissolver;
    CapsuleCollider collider;
    public bool isSpawnPoint = false;
    private EnemyController enemyController;
    private ParticleSystem hitParticle;
    private float fadeDuration = 2.5f;
    private Renderer enemyRenderer;
    private Color originalColor;
    private NavMeshAgent agent;
    [SerializeField]
    UnityEngine.UI.Image healthBar;
    public float healthBarMaxSize;
    float healthBarCurrentSize;
    RectTransform healthBarTransform;
    Vector3 damageTextOriginalPosition;



    // Start is called before the first frame update
    public void EnemyInit(GameObject pool)
    {
        if(collider != null)
        {
            collider.enabled = true;
        }
        if(dissolver != null)
        {
            dissolver.ResetMaterials();
        }
        //enemyMaxHealth = 500; //hard code to test damage text variations and health bar scale
        enemyCurrentHealth = enemyMaxHealth;
        isDead = false;
        if(spawnPool != null)
        {
            spawnPool = pool;
        }

        hitParticle = GetComponentInChildren<ParticleSystem>();
        healthBarTransform = healthBar?.rectTransform;
        //healthBarMaxSize = 1.5f;
        if (healthBarTransform != null)
        {
            healthBarCurrentSize = healthBarTransform.sizeDelta.x;
        }
        UpdateHealthBar();
    }

    // Update is called once per frame
    void Start()
    {
        enemyController = GetComponent<EnemyController>();
        animator = GetComponent<Animator>();
        animator.SetBool("isDead", false);
        objectPool = GameObject.FindGameObjectWithTag("PoolManager").GetComponent<PoolManager>();
        if (GetComponent<EnemyDropItems>() != null)
        {
            dropScript = GetComponent<EnemyDropItems>();
        }
        collider = GetComponent<CapsuleCollider>();
        enemyRenderer = GetComponentInChildren<SkinnedMeshRenderer>();
        originalColor = enemyRenderer.material.color;
        damageTextOriginalPosition = new Vector3(0, 4, 0);
        dissolver = GetComponent<EnemyDissolver>();

    }

    public void TakeDamage(int damage, bool isCrit, GameObject attackingPlayer, RecoilType recoil)
    {
        agent = GetComponent<NavMeshAgent>();
        enemyCurrentHealth -= damage;
        UpdateHealthBar();
        StartCoroutine(FreezeOnHit());
        hitParticle.Play();
        DisplayDamageText(damage);

        if (enemyCurrentHealth <= 0 && !isDead)
        {
            if (agent != null) { agent.enabled = false; }

            isDead = true;
            if (spawnPool != null) { spawnPool.GetComponent<EnemySpawnGenerator>().RemoveEnemyFromPool(gameObject); }
            dropScript.dropItems(attackingPlayer);
            //Actions.TriggerEnemyDeath(this.transform);
            enemyController.OnHitByPlayer(checkStun(), isDead, attackingPlayer.transform, recoil);
            if (healthBar != null)
            {
                healthBar.fillAmount = 0;
            }
            int xpReward = XPSystem.GetEnemyXPReward(1);

            if(attackingPlayer.GetComponent<HeroStats>() != null)
            {
                attackingPlayer.GetComponent<HeroStats>().GetXP(xpReward);
            }
            StartCoroutine(Die()); 
        }
        else if (enemyCurrentHealth > 0)
        {
            isDead = false;
            enemyController.OnHitByPlayer(checkStun(), isDead, attackingPlayer.transform, recoil);

        }

    }
    void UpdateHealthBar()
    {
        try
        {
            float currentpercent = (float)enemyCurrentHealth / (float)enemyMaxHealth;
            //Debug.Log("Current Percentage " + currentpercent);
            if (currentpercent >= 1)
            {
                //Debug.Log("MaxHealth");
                healthBarTransform.sizeDelta = new Vector2(0, healthBarTransform.sizeDelta.y);
            }
            else
            {
                healthBarCurrentSize = currentpercent * healthBarMaxSize;
                healthBarTransform.sizeDelta = new Vector2(healthBarCurrentSize, healthBarTransform.sizeDelta.y);
                //Debug.Log("At " + currentpercent*100 + "% Health, Current health is" + enemyCurrentHealth);
            }
            //damageTextOriginalPosition = damageText.rectTransform.anchoredPosition;
        }
        catch(Exception ex)
        {
            Debug.LogError("Error in UpdateHealthBar:" + ex);
        }

    }

    void DisplayDamageText(int damage)
    {
            Vector3 damageTextOffset = new Vector3(UnityEngine.Random.Range(0f, 0.25f), UnityEngine.Random.Range(0f, 0.25f), UnityEngine.Random.Range(0f, 0.25f));
            DamagePopupGenerator.current?.CreatePopUp(transform.position + damageTextOffset, damage.ToString(), Color.yellow);
    }
    IEnumerator Die()
    {
        EnemyGroup.Enemies.Remove(this.gameObject);
        enemyController.Die();
        collider.enabled = false;
        animator.SetTrigger("isDead");
        AnimatorStateInfo currentState = animator.GetCurrentAnimatorStateInfo(0);
        float animationTime = currentState.length;
        if (dissolver != null)
        {
            dissolver.TriggerDissolve();
        }
        yield return new WaitForSeconds(animationTime + 1);

        Vector3 localOffset = new Vector3(0, 0, -2);
        Vector3 worldPositionTarget = transform.TransformPoint(localOffset);
        ParticleSystem ps = objectPool.GetParticleFromPool(ParticleType.Death, worldPositionTarget);

        // Return the particle system to the pool after it finishes
        //float elapsed = 0f;

        //while (elapsed < fadeDuration)
        //{
        //    elapsed += Time.deltaTime;
        //    float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);

        //    Color newColor = originalColor;
        //    newColor.a = alpha;
        //    enemyRenderer.material.color = newColor;

        //    yield return null;
        //}
       //
       //agent?.Warp(transform.position);

        enemyRenderer.material.color = originalColor;//set alpha back when going into pool
        objectPool.ReturnEnemyL1(this.gameObject);

        
        isDead = false;
    }

    public bool GetIsDead()
    {
        return isDead;
    }
    bool checkStun()
    {
        int stunchance = UnityEngine.Random.Range(0, 10);
        //Debug.Log("StunChance = " + stunchance + "so stunned = " + (stunchance >= 1));
        return (stunchance >= 7);
    }
    private IEnumerator FreezeOnHit() 
        {
            animator.speed = 0;
            yield return new WaitForSeconds(0.05f);
            animator.speed = 1;
        }
}
