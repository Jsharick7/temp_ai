using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor.IMGUI.Controls;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

public class HeroAttack : MonoBehaviour
{
    //Needed to make sure attack queue empty before re-enabling movement when stacking melee hits
    private Coroutine lockCoroutine = null;
    Animator animator;
    int baseDamage;
    float baseAttackSpeed;
    float attackSpeedMod = 1;
    float timeSinceLastMeleeAttack;
    float timeSinceLastRangedAttack;
    float lockEndTime;
    float lockCurrentTimer = 0f;
    float meleeAttackSpeed;
    float rangedAttackSpeed;
    bool canMeleeAttack;
    bool canRangedAttack;
    bool isCurrentlyExecutingSpecial = false; //disable ALL movement conditions cleanly without touching other implementations during specials.
    int hitComboNum = 0;
    private RecoilType recoil;
    [SerializeField] float meleeAngle;
    [SerializeField] float meleeReach;
    bool awaitingSpecialClickInput = false;

    public float attackCooldown = 1.0f;
    private float attackTimeout = .3f;
    private float attackTimeoutTimer = 0;
    public int damageAmount = 1;           // Damage dealt by the melee attack
    public LayerMask enemyLayerMask;        // Layer mask to filter enemies
    private Vector3 attackPoint;           // Position from where the melee attack originates
    private PoolManager objectPool;
    private VirtualCameraManager vcManager;
    [SerializeField] private ParticleSystem meleeHitParticles;
    private HeroMove heroMove;
    [SerializeField] private Transform reticle;
    public LayerMask groundLayer;

    //May want to move specials logic to another class, we'll see how hairy it gets...
    [SerializeField] private List<AbilityData> abilityDataList;
    private ExecutionBehavior[] activeSpecials = new ExecutionBehavior[4];
    private int currentlyExecutingSpecialIndex;

    [SerializeField] private List<AudioClip> HitSFX;
    [SerializeField] private List<AudioClip> MissSFX;
    [SerializeField] private List<AudioClip> HitGrunts;
    AudioSource attackSound;
    [SerializeField] AudioSource voiceline;
    private Utilities debugUtils;

    AbilityUIManager abilityUI;
    [SerializeField] ParticleSystem ultimateParticles;

    void Start()
    {
        meleeAttackSpeed = .3f;
        rangedAttackSpeed = .8f;
        animator = GetComponent<Animator>();
        objectPool = GameObject.FindGameObjectWithTag("PoolManager").GetComponent<PoolManager>();
        vcManager = Camera.main.transform.GetComponentInChildren<VirtualCameraManager>();
        meleeHitParticles = GetComponentInChildren<ParticleSystem>();
        attackSound = GetComponent<AudioSource>();
        heroMove = GetComponent<HeroMove>();
        reticle.gameObject.SetActive(false);
        debugUtils = GameObject.FindObjectOfType<Utilities>();
        groundLayer = LayerMask.GetMask("GroundLayer");
    }

    void Update()
    {
        //if (isCurrentlyExecutingSpecial) { return; }
        attackTimeoutTimer += Time.deltaTime;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, groundLayer))
        {
            reticle.position = hit.point;
        }

        if (Input.GetButtonDown("Fire1"))
        {
            attackTimeoutTimer = 0;
            animator.SetBool("attack1", true);
            if (canMeleeAttack && !awaitingSpecialClickInput)
            {
                MeleeAttack();
            }
            else if (awaitingSpecialClickInput)
            {
                if (activeSpecials[currentlyExecutingSpecialIndex] is IClickWorldSpace clickWorldSpace)
                {
                    isCurrentlyExecutingSpecial = true;
                    clickWorldSpace.ClickedExecution(reticle.position);
                }
            }
            //RangedAttack();
        }
        //if (lockCurrentTimer < 0.12f)
        //{
        //    lockCurrentTimer += Time.deltaTime;
        //    heroMove.setLockHeroMove(false); //buffer before lock actually applies
        //}
        //else if (lockCurrentTimer < lockEndTime)
        //{
        //    lockCurrentTimer += Time.deltaTime;
        //    heroMove.setLockHeroMove(true);
        //}
        //else if (lockCurrentTimer >= lockEndTime)
        //{
        //    heroMove.setLockHeroMove(false);
        //}

        if (timeSinceLastMeleeAttack < meleeAttackSpeed)
        {
            timeSinceLastMeleeAttack += Time.deltaTime;
        }
        else
        {
            canMeleeAttack = true;
            if(attackTimeoutTimer > attackTimeout)
            {
                animator.SetBool("attack1", false);
                heroMove.setLockHeroMove(false);
            }
        }

        if (timeSinceLastRangedAttack < rangedAttackSpeed)
        {
            timeSinceLastRangedAttack += Time.deltaTime;
        }
        else
        {
            canRangedAttack = true;
        }
        if (Input.GetButtonDown("Fire2") && canRangedAttack)
        {
            //MeleeAttack();
            RangedAttack();
        }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            currentlyExecutingSpecialIndex = 0;
            //delay abilityUITrigger until click callback
            if (activeSpecials[currentlyExecutingSpecialIndex] is not IClickWorldSpace clickWorldSpace)
            {
                abilityUI.TriggerAbilityButton(currentlyExecutingSpecialIndex);
            }

            SpecialAttack(currentlyExecutingSpecialIndex);
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            abilityUI.TriggerAbilityButton(1);

            //SpecialAttack(1);
        }
   
        if (Input.GetKeyDown(KeyCode.R))
        {
            abilityUI.TriggerAbilityButton(2);
            animator.SetTrigger("Ultimate");
            StartCoroutine("UltimateCam");
            VirtualCameraPrioritizer.SetPriority(vcManager.GetVCAnimationCam().GetComponent<CinemachineVirtualCamera>());

        }
        if (Input.GetKeyDown(KeyCode.F))
        {
            abilityUI.TriggerAbilityButton(3);

            //SpecialAttack(3);
        }
        if (Input.GetKeyDown(KeyCode.L))
        {
            //debugUtils.SpawnDrops(gameObject);
            AssignSpecial();

        }
        if (Input.GetKeyDown(KeyCode.M))
        {
            debugUtils.DisplayRandomItemBanner();
        }
   

    }

    private void AssignSpecial()
    {
        //this line will change based on UI implementation for setting. Temp here.
        AbilityData abilityToSet = abilityDataList[0];
        if (AllSpecialAbilities.allBehaviors.TryGetValue(abilityToSet.abilityName, out var innerDict)) {
            
              if (innerDict.TryGetValue(abilityToSet.level, out var executionBehavior)) {
                        activeSpecials[0] = executionBehavior;
                executionBehavior.Initialize(abilityToSet);
                  
              }
        }
        //Debug.Log("active specials[0]: " + activeSpecials[0]);
    }

    private void MeleeAttack()
    {
        //Debug.Log("Attacking");
        canMeleeAttack = false;
        recoil = RecoilType.Short;
        animator.SetInteger("hitNum", hitComboNum); // Set the random hit number
        animator.SetBool("attack1", true);             // Trigger the attack animation

        timeSinceLastMeleeAttack = 0;
        StartCoroutine(ApplyMovementLock(1));
    }

    private IEnumerator ApplyMovementLock(int layerIndex)
    {
        yield return new WaitForEndOfFrame();
        float stateLength = animator.GetCurrentAnimatorStateInfo(layerIndex).length;
        if (float.IsInfinity(stateLength) || float.IsNaN(stateLength))
        {
            Debug.LogWarning("Invalid state length detected: " + stateLength + ". Using fallback value.");
            lockEndTime = 0.05f; // Fallback duration
        }
        else
        {
            lockEndTime = stateLength - 0.05f;
        }
        lockCurrentTimer = 0;
        heroMove.setLockHeroMove(true);
    }

    private void RangedAttack()
    {
        animator.SetInteger("hitNum", hitComboNum);
        switch (hitComboNum)
        { 
            case 0:
                hitComboNum = 1; break;
            case 1:
                hitComboNum = 2; break;  
            case > 1: 
                hitComboNum = 0; break;
        }
            

        animator.SetTrigger("attack2");
        canRangedAttack = false;
        timeSinceLastRangedAttack = 0; ;

    }
    public void RangedAttackTrigger()
    {
        objectPool.GetProjectile1(damageAmount, 25, transform, vcManager.GetCurrentLockOnTarget());
    }
    public void RangedMultiAttackTrigger()
    {
        float arc = 45;
        float startAngle = -arc/2;
        float angleStep = arc / 4;
        float angle;
        Transform passTransform = transform;
        passTransform.position = transform.position; passTransform.rotation = transform.rotation;

        for (int i = 0; i < 5; i++)
        {
            angle = startAngle + (i * angleStep);
            angle += transform.localRotation.eulerAngles.y;
            Quaternion rotation = Quaternion.Euler(0, angle, 0);
            passTransform.rotation = rotation;
            objectPool.GetProjectile1(damageAmount, 25, passTransform, vcManager.GetCurrentLockOnTarget());
        }
    }

    private void SpecialAttack(int index)
    {
        SetupClickEventListeners();
        SetupListenerToReEnableInputAfterExecution();
        activeSpecials[index].Execute(this.gameObject);
    }
    void SetupClickEventListeners()
    {
        if (activeSpecials[currentlyExecutingSpecialIndex] is IClickWorldSpace clickWorldSpace)
        {
            clickWorldSpace.AwaitUserCircle += ChangeUserInputToClickForAbilityArea;
            clickWorldSpace.LocationWasClicked += ChangeUserInputToDefault;

        }
    }
    void TearDownClickEventListeners()
    {
        if (activeSpecials[currentlyExecutingSpecialIndex] is IClickWorldSpace clickWorldSpace)
        {
            clickWorldSpace.AwaitUserCircle -= ChangeUserInputToClickForAbilityArea;
            clickWorldSpace.LocationWasClicked -= ChangeUserInputToDefault;
        }
    }

    void SetupListenerToReEnableInputAfterExecution()
    {
        activeSpecials[currentlyExecutingSpecialIndex].ExecutionWasCompleted += setCurrentlyExecutingSpecialFalse;
    }

    void setCurrentlyExecutingSpecialFalse(ExecutionBehavior eb)
    {
        isCurrentlyExecutingSpecial = false;
        activeSpecials[currentlyExecutingSpecialIndex].ExecutionWasCompleted -= setCurrentlyExecutingSpecialFalse;
    }

    void ChangeUserInputToClickForAbilityArea(ExecutionBehavior behavior)
    {
        awaitingSpecialClickInput = true;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        reticle.gameObject.SetActive(true);
        heroMove.setCanRotate(false);
    }
   
    void ChangeUserInputToDefault(ExecutionBehavior behavior)
    {
        awaitingSpecialClickInput = false;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        TearDownClickEventListeners();
        reticle.gameObject.SetActive(false);
        heroMove.setCanRotate(true);
    }

    public void MeleeHit()
    {
        Collider[] potentialTargets = Physics.OverlapSphere(transform.position, meleeReach);
        bool hitEnemy = false;
        int numTargets = 0;
        float freezeTime = 0.05f;
        //debugUtils.DrawDebugParticle(transform.position, meleeAngle, transform.forward, meleeReach);
        bool movedOnHit = false;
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
                    int randomDamage = damageAmount * UnityEngine.Random.Range(1, 100); //Changing for the damage popup number
                    enemy.GetComponent<IDamageable>()?.TakeDamage(randomDamage, false, this.gameObject, recoil);
                    hitEnemy = true;
                    if (!movedOnHit)
                    {
                        //gameObject.GetComponent<HeroMove>().setCanRotate(false);
                        //transform.rotation.SetLookRotation(directionToEnemy);
                        transform.position += directionToEnemy;
                        movedOnHit = true;
                    }
                    //HitParticles(enemy);
                }
            }
        }

        if(hitEnemy)
        {
            voiceline.clip = HitGrunts[Random.Range(0, HitGrunts.Count)];
            StartCoroutine(FreezeOnHit(freezeTime));
            if(hitComboNum < 3)
            {
                attackSound.clip = HitSFX[hitComboNum];
                voiceline.clip = HitGrunts[hitComboNum];
                attackSound.Play();
                voiceline.Play();
                hitComboNum++;
               // Debug.Log("hitcombonum:" + hitComboNum);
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
            if (!movedOnHit)
            {
                //transform.rotation.SetLookRotation(directionToEnemy);
                transform.position += transform.forward;
                movedOnHit = true;
            }
        }
    }

    public void PlayMeleeHitParticles()
    {
        if(meleeHitParticles)
        {
            meleeHitParticles.Play();
        }
        else
        {
            Debug.Log("No Particles Found");
        }
    }
    private IEnumerator FreezeOnHit(float freezeTime)
    {
        animator.speed = 0;
        yield return new WaitForSeconds(freezeTime);
        animator.speed = 1;
    }



    //DEBUGGING MELEE ATTACK ZONE
    void OnDrawGizmos()
    {
        if (transform == null) return;

        // Draw the sphere representing the detection radius
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, meleeReach);

        // Draw the cone representing the detection angle
        Gizmos.color = Color.red;
        DrawCone(transform.position, transform.forward, meleeAngle, meleeReach);
    }

    // Method to draw a cone with Gizmos
    void DrawCone(Vector3 origin, Vector3 direction, float angle, float distance)
    {
        // Number of lines to draw in the cone
        int segments = 30;
        float step = angle / segments;

        for (int i = 0; i <= segments; i++)
        {
            float currentAngle = -angle / 2 + step * i;
            Vector3 coneDirection = Quaternion.AngleAxis(currentAngle, Vector3.up) * direction;
            Gizmos.DrawLine(origin, origin + coneDirection * distance);
        }
    }

    public void InitAttackUI(AbilityUIManager abilityUIManager)
    {
        abilityUI = abilityUIManager;
        //for (int i = 0; i < abilityDataList.Count; i ++)
        //{
        //    abilityUI.SetAbilityButtonStats(i, abilityDataList[i].cooldown, abilityDataList[i].icon);
        //}
    }

    public void UltimateAttack()
    {
        if(ultimateParticles)
        {
            ultimateParticles.Play();
        }
    }
    IEnumerator UltimateCam()
    {
        CinemachineVirtualCamera specialCam = vcManager.GetVCAnimationCam().GetComponent<CinemachineVirtualCamera>();
        CinemachineTrackedDolly dollyComponent = specialCam.GetCinemachineComponent<CinemachineTrackedDolly>();
        float elapsedTime = 0f;
        float pathLength = dollyComponent.m_Path.PathLength;
        float duration = 2f;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            // Calculate the new position along the path
            float t = Mathf.Clamp01(elapsedTime / duration);
            dollyComponent.m_PathPosition = t;

            // Wait until the next frame
            yield return null;
        }

        // Ensure the final position is reached
        dollyComponent.m_PathPosition = pathLength;
        VirtualCameraPrioritizer.SetPriority(vcManager.GetVcFreeTransform().GetComponent<CinemachineVirtualCamera>());

    }
}

public enum RecoilType
{
    None,
    Short,
    Long,
    Launch
}
