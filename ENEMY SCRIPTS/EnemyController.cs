using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;

public class EnemyController : NetworkBehaviour
{
    private float detectionAngle = 120f;
    public GameObject spawnPool;
    public EnemyDataSO enemyData;
    private IMoveBehavior moveBehavior;
    private IAttackBehavior attackBehavior;
    [SerializeField] float LongRecoilForceMultiplier;
    [SerializeField] float LaunchRecoilForceMultiplier;
    private NavMeshAgent agent;
    private Animator anim;
    private float nextStateCheck = 0f;
    private float stateCheckInterval = 0.5f;
    private Rigidbody rb;
    public enum EnemyState { Idle, Chase, Attack, WaitToAttack, BeingHit }
    private NetworkVariable<EnemyState> currentState = new NetworkVariable<EnemyState>(EnemyState.Idle);
    private bool isDead = false;
    private Transform targetedHero;
    private float recoilTimeCounter = 0f;
    private bool isAttacking = false;
    private Dictionary<string, bool> animBoolParameters = new Dictionary<string, bool>();
    private float stunTime;
    private float meleeRange = 3;
    private float meleeAngle = 90;
    [SerializeField] private int enemyWeight = 1;
    private Utilities debugUtils;
    float stateTimer = 0f;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            InitializeValues(spawnPool);
        }
    }

    public void InitializeValues(GameObject pool)
    {
        if (pool != null)
        {
            this.spawnPool = pool;
        }

        AnimatorUtils.debugCount++;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(transform.position, out hit, 500f, NavMesh.AllAreas))
        {
            transform.position = hit.position;
            if (GetComponent<NavMeshAgent>() == null)
            {
                gameObject.AddComponent<NavMeshAgent>();
            }
        }
        else
        {
            Debug.LogError("Failed to initialize NavMesh, not close enough!!");
        }

        agent = GetComponent<NavMeshAgent>();
        agent.enabled = true;
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        if (GetComponent<EnemyHealth>() != null)
        {
            GetComponent<EnemyHealth>().EnemyInit(spawnPool);
        }

        debugUtils = FindObjectOfType<Utilities>();
        targetedHero = null;
        isDead = false;
        ChangeState(EnemyState.Idle);
    }

    private void Update()
    {
        //if (!IsServer) return;
        stateTimer += Time.deltaTime;
        if (stateTimer >= stateCheckInterval)
        {
            if(!isDead)
            {
                UpdateState();
                stateTimer = 0;
            }
        }

        if (stunTime >= -1)
        {
            stunTime -= Time.deltaTime;
        }

        if (currentState.Value != EnemyState.BeingHit)
        {
            PerformAction();
        }
    }

    void UpdateState()
    {
        if (targetedHero == null)
            targetedHero = FindNearestPlayerTarget();

        switch (currentState.Value)
        {
            case EnemyState.BeingHit:
                break;
            case EnemyState.Idle:
                if (HasATarget())
                {
                    ChangeState(EnemyState.Chase);
                }
                break;
            case EnemyState.Chase:
                if (!HasATarget() || !HasHeroInSightRange())
                {
                    ChangeState(EnemyState.Idle);
                }
                else if (HasATarget() && IsInRangeToBeAttacker(false))
                {
                    ChangeState(EnemyState.WaitToAttack);
                }
                break;
            case EnemyState.WaitToAttack:
                if (!HasATarget() || !HasHeroInSightRange())
                {
                    ChangeState(EnemyState.Idle);
                }
                else if (HasATarget() && !IsInRangeToBeAttacker(true))
                {
                    ChangeState(EnemyState.Chase);
                }
                break;
            case EnemyState.Attack:
                if (isAttacking)
                {
                    break;
                }
                if (!HasATarget() || !HasHeroInSightRange())
                {
                    ChangeState(EnemyState.Idle);
                }
                else if (!IsInRangeToBeAttacker(true))
                {
                    ChangeState(EnemyState.Chase);
                }
                else if (!IsInEnemyGroup())
                {
                    ChangeState(EnemyState.WaitToAttack);
                }
                break;
        }
    }

    void PerformAction()
    {
        switch (currentState.Value)
        {
            case EnemyState.Idle:
                moveBehavior.Move(enemyData, transform);
                break;
            case EnemyState.Chase:
            case EnemyState.WaitToAttack:
                moveBehavior.Move(enemyData, targetedHero);
                break;
            case EnemyState.Attack:
                if (!isAttacking)
                {
                    if (!TargetInAttackRangeAndAngle())
                    {
                        moveBehavior.Move(enemyData, targetedHero);
                    }
                    else
                    {
                        isAttacking = true;
                        foreach (AnimatorControllerParameter parameter in anim.parameters)
                        {
                            if (parameter.type == AnimatorControllerParameterType.Bool)
                            {
                                animBoolParameters[parameter.name] = anim.GetBool(parameter.name);
                            }
                        }
                        anim.SetBool("isRunning", false);
                        anim.SetBool("isRoaming", false);
                        if (agent.enabled)
                        {
                            agent.isStopped = true;
                        }
                        attackBehavior.Attack();
                    }
                }
                break;
            case EnemyState.BeingHit:
                break;
        }
    }

    public void OnAddedToEnemyGroup()
    {
        ChangeState(EnemyState.Attack);
    }

    private bool HasATarget()
    {
        return targetedHero != null;
    }

    private bool IsInRangeToBeAttacker(bool currentlyCircling = false)
    {
        int distanceMod = currentlyCircling ? 4 : 0;
        float distance = Vector3.Distance(transform.position, targetedHero.position);
        bool inRange = distance <= EnemyGroup.aggroRadius + distanceMod;
        return inRange;
    }

    private bool HasHeroInSightRange()
    {
        return Vector3.Distance(transform.position, targetedHero.position) <= enemyData.sightRange;
    }

    private bool TargetIsInMeleeRange()
    {
        return Vector3.Distance(transform.position, targetedHero.position) <= enemyData.meleeAttackRange;
    }

    private bool TargetInAttackRangeAndAngle()
    {
        Vector3 dirToTarget = (targetedHero.position - transform.position).normalized;
        float angleToHero = Vector3.Angle(transform.forward, dirToTarget);
        if (angleToHero <= enemyData.meleeAngle / 2)
        {
            return TargetIsInMeleeRange();
        }
        return false;
    }

    public void OnMeleeAnimationStrike() 
    {
        if (isDead) return;

        debugUtils?.DrawDebugParticle(transform.position, enemyData.meleeAngle, transform.forward, enemyData.meleeAttackRange);

        if (TargetVulnerable())
        {
            targetedHero.GetComponent<HeroHealth>()?.TakeDamage(enemyData.damage, false, gameObject, RecoilType.None);
        }

        isAttacking = false;
        if (agent.enabled)
        {
            agent.isStopped = false;
        }
        RestoreAnimatorBooleanState();
    }

    private bool TargetVulnerable()
    {
        if (HasATarget() && TargetInAttackRangeAndAngle())
        {
            return true;
        }
        return false;
    }

    public void OnHitByPlayer(bool stunned, bool death, Transform attackingPlayer, RecoilType recoil)
    {
        if (!IsServer) return;

        targetedHero = attackingPlayer;
        int flinch = UnityEngine.Random.Range(0, 4);
        float recoilTime = 0.05f;
        float force = enemyData.recoilForce;

        if (death) { recoil = RecoilType.Launch; }

        switch (recoil)
        {
            case RecoilType.Short:
                break;
            case RecoilType.Long:
                force *= LongRecoilForceMultiplier;
                recoilTime = 0.3f;
                break;
            case RecoilType.Launch:
                force = 8;
                recoilTime = 1f;
                break;
        }

        if (!death)
        {
            anim.SetInteger("hitNum", flinch);
            anim.SetTrigger("onHit");
            StartCoroutine(KnockBack(attackingPlayer, recoilTime));
            OnHitClientRpc(flinch);
        }
        else
        {
            isDead = true;
            SwitchMoveBehavior<DoNothing>();
            if (EnemyGroup.Enemies.Contains(gameObject))
            {
                EnemyGroup.Enemies.Remove(gameObject);
            }

            Vector3 forceDirection = (transform.position - attackingPlayer.position).normalized;
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;
            forceDirection.y += 1;
            rb.AddForce(forceDirection * force, ForceMode.Impulse);
            OnDeathClientRpc();
        }

        isAttacking = false;
    }

    [ClientRpc]
    private void OnHitClientRpc(int flinch)
    {
        if (!IsServer)
        {
            anim.SetInteger("hitNum", flinch);
            anim.SetTrigger("onHit");
        }
    }

    [ClientRpc]
    private void OnDeathClientRpc()
    {
        if (!IsServer)
        {
            anim.SetTrigger("onDeath"); // Assumes a death animation trigger
        }
    }

    Transform FindNearestPlayerTarget()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, enemyData.sightRange);
        Transform nearest = null;
        float minDistance = enemyData.sightRange;
        float closerWiderDistance = 5f;

        foreach (var col in colliders)
        {
            if (col.CompareTag("Player"))
            {
                Transform hero = col.transform;
                Vector3 dirToHero = (hero.position - transform.position).normalized;
                float angleToHero = Vector3.Angle(transform.forward, dirToHero);
                float distance = Vector3.Distance(transform.position, col.transform.position);

                if (distance < minDistance && angleToHero <= detectionAngle / 2)
                {
                    nearest = col.transform;
                    minDistance = distance;
                }
                if (nearest == null && distance < closerWiderDistance && angleToHero <= 270 / 2)
                {
                    nearest = col.transform;
                }
            }
        }

        return nearest;
    }

    private void ChangeState(EnemyState newState)
    {
        currentState.Value = newState;
        switch (currentState.Value)
        {
            case EnemyState.Idle:
                SwitchMoveBehavior<Roam>();
                break;
            case EnemyState.Chase:
            case EnemyState.Attack:
                SwitchAttackBehavior<NormalMelee>();
                SwitchMoveBehavior<WalkToTarget>();
                break;
            case EnemyState.WaitToAttack:
                SwitchMoveBehavior<CircleTarget>();
                break;
            case EnemyState.BeingHit:
                SwitchMoveBehavior<DoNothing>();
                break;
        }
    }

    public void SwitchMoveBehavior<T>() where T : Component, IMoveBehavior
    {
        if (moveBehavior != null)
        {
            Destroy((MonoBehaviour)moveBehavior);
        }
        moveBehavior = gameObject.AddComponent<T>();
        moveBehavior.Init(enemyData, anim);
    }

    public void SwitchAttackBehavior<T>() where T : Component, IAttackBehavior
    {
        if (attackBehavior != null)
        {
            Destroy((MonoBehaviour)attackBehavior);
        }
        attackBehavior = gameObject.AddComponent<T>();
        attackBehavior.Init(targetedHero, anim);
    }

    IEnumerator KnockBack(Transform hitBy, float recoilTime)
    {
        ChangeState(EnemyState.BeingHit);
        Vector3 hitDirection = (transform.position - hitBy.position).normalized;
        hitDirection.y = 0;
        float totalDistance = enemyData.recoilForce * recoilTime;
        Vector3 startPosition = transform.position;
        Vector3 targetEndPosition = startPosition + hitDirection * totalDistance;

        if (NavMesh.SamplePosition(targetEndPosition, out NavMeshHit hit, 1.0f, NavMesh.AllAreas))
        {
            targetEndPosition = hit.position;
        }

        float timer = 0f;
        while (timer <= recoilTime)
        {
            timer += Time.deltaTime;
            float progress = timer / recoilTime;
            Vector3 newPosition = Vector3.Lerp(startPosition, targetEndPosition, progress);
            agent.Move(newPosition - transform.position);
            yield return null;
        }

        agent.Move(targetEndPosition - transform.position);
        ChangeState(EnemyState.WaitToAttack);
    }

    private bool IsInEnemyGroup()
    {
        return EnemyGroup.Enemies.Contains(gameObject);
    }

    public EnemyState GetState()
    {
        return currentState.Value;
    }

    private void SetOneAnimBoolTrue(string boolName)
    {
        foreach (AnimatorControllerParameter parameter in anim.parameters)
        {
            anim.SetBool(parameter.name, false);
        }
        anim.SetBool(boolName, true);
    }

    public void RestoreAnimatorBooleanState()
    {
        foreach (var kvp in animBoolParameters)
        {
            anim.SetBool(kvp.Key, kvp.Value);
        }
    }

    public int GetEnemyWeight()
    {
        return enemyWeight;
    }

    public bool GetIsAttacking()
    {
        return isAttacking;
    }

    public void Die()
    {
        isDead = true;
        targetedHero = null;
        ChangeState(EnemyState.Idle);
    }
}