using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using static CharacterData;

public class HeroAttack2 : NetworkBehaviour
{
    [SerializeField] float meleeAngle;
    [SerializeField] float meleeReach;
    private RecoilType recoil;

    [SerializeField] private List<AudioClip> HitSFX;
    [SerializeField] private List<AudioClip> MissSFX;
    [SerializeField] private List<AudioClip> HitGrunts;
    AudioSource attackSound;
    [SerializeField] AudioSource voiceline;

    Animator anim;
    HeroMove moveScript;
    HeroControllerManager controlScript;
    HeroCameraManager heroCamScript;
    HeroStats heroStats;
    Queue<string> attackQueue = new Queue<string>();

    float attackTimer = 0;
    float animationTime = 0;

    int maxCombo = 4;
    int queuedAttacks = 0;
    int hitComboNum;

    bool lastHitBasic = true;
    bool hitAnimationComplete = true;
    float lockEndTime;
    float lockCurrentTimer = 0f;

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            // Initialize client-side components
            attackSound = GetComponent<AudioSource>();
            if (attackSound == null)
            {
                Debug.LogWarning("AudioSource not found on HeroAttack2.");
            }
        }
    }

    void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        moveScript = GetComponent<HeroMove>();
        controlScript = GetComponent<HeroControllerManager>();
        heroCamScript = GetComponent<HeroCameraManager>();
        heroStats = GetComponent<HeroStats>();
    }

    void Update()
    {
        if (!IsOwner) return; // Only the owner handles input

        if (queuedAttacks < maxCombo)
        {
            if (Input.GetButtonDown("Fire1"))
            {
                attackQueue.Enqueue("attack1");
                lastHitBasic = true;
                queuedAttacks++;
                AttackServerRpc("attack1", true);
            }
            if (Input.GetButtonDown("Fire2"))
            {
                if (lastHitBasic)
                {
                    attackQueue.Enqueue("attack2");
                    lastHitBasic = false;
                    queuedAttacks++;
                    AttackServerRpc("attack2", false);
                }
            }
        }

        if (Input.GetButtonDown("Jump"))
        {
            attackQueue.Clear();
            if (moveScript != null)
            {
                //moveScript.Dodge();
            }
        }

        if (hitAnimationComplete && IsOwner)
        {
            if (attackQueue.Count > 0)
            {
                anim.SetBool("isAttacking", true);
                AttackAnimationServerRpc(attackQueue.Dequeue());
            }
            else
            {
                anim.SetBool("isAttacking", false);
                queuedAttacks = 0;
                attackQueue.Clear();
            }
        }
    }

    [ServerRpc(RequireOwnership = true)]
    private void AttackServerRpc(string attackType, bool isBasic)
    {
        lastHitBasic = isBasic; // Sync lastHitBasic on server
    }

    [ServerRpc(RequireOwnership = true)]
    private void AttackAnimationServerRpc(string animationTrigger)
    {
        hitAnimationComplete = false;
        if (moveScript != null)
        {
            //moveScript.RotateBeforeAttack();
            moveScript.setLockHeroMove(true);
            moveScript.MoveWithAttack();
        }
        anim.SetTrigger(animationTrigger);
        attackTimer = 0;
        StartCoroutine(AttackAnimationAndLengthServerRpc());
    }

    [ServerRpc(RequireOwnership = true)]
    private IEnumerator AttackAnimationAndLengthServerRpc()
    {
        yield return null;
        attackTimer = anim.GetCurrentAnimatorStateInfo(1).length - 0.24f;
    }

    [ServerRpc(RequireOwnership = true)]
    public void MeleeHitServerRpc()
    {
        Collider[] potentialTargets = Physics.OverlapSphere(transform.position, meleeReach);
        int numTargets = 0;
        float freezeTime = 0.05f;
        bool hitEnemy = false;
        Vector3 directionToEnemy = new Vector3();
        foreach (var collider in potentialTargets)
        {
            if (collider.CompareTag("enemy") || collider.CompareTag("Chest"))
            {
                numTargets++;
                Transform enemy = collider.transform;
                directionToEnemy = (enemy.position - transform.position).normalized;

                // Check if enemy is within the cone
                float angleToEnemy = Vector3.Angle(transform.forward, directionToEnemy);
                if (angleToEnemy <= meleeAngle / 2)
                {
                    hitEnemy = true;
                    var damageReturn = calculateDamage();
                    int damageGiven = damageReturn.Item1;
                    bool crit = damageReturn.Item2;
                    if (enemy.GetComponent<IDamageable>() != null)
                    {
                        enemy.GetComponent<IDamageable>().TakeDamage(damageGiven, crit, this.gameObject, recoil);
                    }
                    PlayHitSFXClientRpc(hitEnemy, freezeTime, numTargets);
                }
            }
        }
    }

    [ClientRpc]
    private void PlayHitSFXClientRpc(bool hit, float freezeTime, int numTargets)
    {
        if (IsOwner)
        {
            float shakeIntensity = numTargets * 0.25f;
            if (heroCamScript != null)
            {
                heroCamScript.ShakeOnHit(shakeIntensity, 0.3f);
            }
            PlayHitSFX(hit, freezeTime);
        }
    }

    void PlayHitSFX(bool hit, float freezeTime)
    {
        if (attackSound != null && voiceline != null)
        {
            if (hit)
            {
                voiceline.clip = HitGrunts[Random.Range(0, HitGrunts.Count)];
                StartCoroutine(FreezeOnHit(freezeTime));
                if (hitComboNum < 3)
                {
                    attackSound.clip = HitSFX[hitComboNum];
                    voiceline.clip = HitGrunts[hitComboNum];
                    attackSound.Play();
                    voiceline.Play();
                    hitComboNum++;
                }
                else
                {
                    attackSound.clip = HitSFX[hitComboNum];
                    voiceline.clip = HitGrunts[hitComboNum];
                    attackSound.Play();
                    voiceline.Play();
                    hitComboNum = 0;
                }
            }
            else
            {
                attackSound.clip = MissSFX[Random.Range(0, MissSFX.Count)];
                voiceline.clip = HitGrunts[hitComboNum];
                attackSound.Play();
                voiceline.Play();
                hitComboNum = 0;
            }
        }
    }

    private IEnumerator FreezeOnHit(float freezeTime)
    {
        if (anim != null)
        {
            anim.speed = 0;
            yield return new WaitForSeconds(freezeTime);
            anim.speed = 1;
        }
    }

    (int, bool) calculateDamage()
    {
        int damage = 0;
        bool isCrit = false;
        if (heroStats != null)
        {
            float baseDamage = heroStats.GetAttribute(CharacterData.AttributeType.PhysicalDamage) * 0.5f;
            float critChance = heroStats.GetAttribute(CharacterData.AttributeType.CritChance);
            float critMultiplier = heroStats.GetAttribute(CharacterData.AttributeType.CritMultiplier);
            var crit = CheckCrit(critChance, critMultiplier);
            baseDamage = (baseDamage + Random.Range(1, (int)baseDamage / 2)) * crit.Item1;
            isCrit = crit.Item2;
            damage = (int)baseDamage;
        }
        else
        {
            damage = 10;
        }
        return (damage, isCrit);
    }

    (float, bool) CheckCrit(float critChance, float critMultiplier)
    {
        int diceRoll = Random.Range(1, 100);
        float critCheck = 75 * (critChance / (critChance + 700));
        if (diceRoll < critCheck)
        {
            float modifier = 1 + (critMultiplier * 0.05f);
            return (modifier, true);
        }
        else
        {
            return (1f, false);
        }
    }

    [ServerRpc(RequireOwnership = true)]
    public void EndHitAnimationServerRpc()
    {
        hitAnimationComplete = true;
        if (moveScript != null)
        {
            moveScript.setLockHeroMove(false);
        }
    }
}