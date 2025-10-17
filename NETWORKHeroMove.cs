using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using System.Globalization;
using Unity.Netcode;

public class NETWORKHeroMove : NetworkBehaviour
{
    public static event System.Action<Transform> OnHeroSpawned;

    //Lock movement from other scripts (IE Abilities, HeroAttack)
    bool lockHeroMove = false;
    bool lockHeroTurn = false;  
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float heroRotationSpeed = 50f;

    public float acceleration = 10f;
    public float deceleration = 10f;
    public float velocityPower = 1f;
    Animator anim;
    float timeSinceLastDash = 0;
    float dashCooldown = 2f;
    bool canDash = true;
    private VirtualCameraManager vcManager;
    private Transform VcFreeTransform;
    private bool canRotate = true;

    float aggroTimer = 0f;
    float aggroCheckIncrement = 1.5f;
    CapsuleCollider hitbox;
    public bool dodging = false;

    PoolManager debugPoolMan;
    GameObject debugCollectible;
    HeroAttack heroAttack;

    private Rigidbody rb;
    private Vector3 moveInput;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        EnemyGroup.RegisterHeroInitialize(transform);
        hitbox = GetComponent<CapsuleCollider>();
        rb = GetComponent<Rigidbody>();
    }

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            vcManager = Camera.main.transform.GetComponentInChildren<VirtualCameraManager>();
            VcFreeTransform = vcManager.GetVcFreeTransform();
            heroAttack = GetComponent<HeroAttack>();
            EnemyGroup.RegisterHeroInitialize(transform);
            debugPoolMan = FindObjectOfType<PoolManager>();
            VirtualCameraPrioritizer.SetPriority(vcManager.GetVcFreeTransform().GetComponent<CinemachineVirtualCamera>());

            if (debugPoolMan == null)
            {
                Debug.LogError("ObjectPool not found in the scene.");
            }
            OnHeroSpawned?.Invoke(transform); // Notify camera
        }
    }

    private void FixedUpdate()
    {
        MoveWithPhysics();
    }
    void Update()
    {

        float inputX = Input.GetAxis("Horizontal");  // Use non-Raw for debugging
        float inputZ = Input.GetAxis("Vertical");
        moveInput = new Vector3(inputX, 0f, inputZ).normalized;
        //Debug.Log("Move Input: " + moveInput);

        aggroTimer += Time.deltaTime;
        if (aggroTimer >= aggroCheckIncrement)
        {
            EnemyGroup.CycleAggroSphere();
            aggroTimer = 0;
        }

        if(timeSinceLastDash < dashCooldown && !canDash)
        {
            timeSinceLastDash += Time.deltaTime;
        }
        else
        {
            canDash = true;
        }

        if (Input.GetButton("Jump"))
        {
            if (canDash)
            {
                Dash();
            }
        }


        //if (timeSinceLastDash > 0) { timeSinceLastDash -= Time.deltaTime; } else { canDash = true; }

        //if (Input.GetKeyDown(KeyCode.LeftShift))
        //{
        //    vcManager.ToggleLockOn();      //OLD CAMERA LOGIC
        //}

        //Leave for Debugging 
        if (Input.GetKeyDown(KeyCode.U))
        {
            //var newPos = transform.position;
            //newPos.z += 5;
            //debugCollectible = debugPoolMan.GetCollectible(newPos);
            //debugCollectible.GetComponent<Collectible>().SetValues(0, 1, 0, 0, null);

            //Probably set the world and level automatically based on where you are later, but this is for debugging.
            DialogueSO data = DialogueManager.Instance.GetDialogue(new DialogueKey (WorldName.America, LevelName.DisneyWorld, DialogueTextID.Garrick1));
            if (data != null)
            {
                Debug.LogFormat("{0} says: {1}.", data.nameText, data.dialogueText);
            }
            else
            {
                Debug.Log("Dialogue not found.");
            }
        }


    }


void Move()
    {
        float moveInputX = Input.GetAxis("Horizontal");
        float moveInputZ = Input.GetAxis("Vertical");

        // Get the forward and right directions relative to the camera
        Vector3 cameraForward = VcFreeTransform.forward;
        Vector3 cameraRight = VcFreeTransform.right;

        // Ignore the Y component of the camera's forward and right vectors to keep the movement on the XZ plane
        cameraForward.y = 0;
        cameraRight.y = 0;

        // Normalize the directions
        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 moveDirection = new Vector3();
        // Calculate move direction based on camera rotation
        if (!vcManager.GetIsLockOnMode())
        {
            moveDirection = (cameraForward * moveInputZ) + (cameraRight * moveInputX);
            moveDirection.Normalize();
        }
        else
        {
            transform.LookAt(vcManager.GetCurrentLockOnTarget());
            moveDirection = (transform.forward * moveInputZ) + (transform.right * moveInputX);
        }

        moveDirection.Normalize();

        Vector3 proposedPosition = transform.position + moveDirection * moveSpeed * Time.deltaTime;

        if (!lockHeroMove)
        {
            if (NavMeshUtils.IsOnNavMesh(proposedPosition))
            {
                transform.position = proposedPosition;
            }
            else
            {
                // Adjust movement direction along the edge
                Vector3 adjustedDirection = NavMeshUtils.GetSlidingDirection(transform.position, moveDirection);
                transform.position += adjustedDirection * moveSpeed * Time.deltaTime;
            }
        }

        // Update animation
        anim.SetFloat("velocityX", moveDirection.x);
        anim.SetFloat("velocityZ", moveDirection.z);


        //Adjust rotation if necessary
        if (canRotate && !vcManager.GetIsLockOnMode() &&
            (Mathf.Abs(moveInputX) > 0.05f || Mathf.Abs(moveInputZ) > 0.05f))
            {
                MeleeLerpToMoveInputDirection(moveDirection);
            }

    }
void MoveWithPhysics()
    {
        float moveInputX = Input.GetAxis("Horizontal");
        float moveInputZ = Input.GetAxis("Vertical");
        Vector3 cameraForward = VcFreeTransform.forward;
        Vector3 cameraRight = VcFreeTransform.right;

        // Ignore the Y component of the camera's forward and right vectors to keep the movement on the XZ plane
        cameraForward.y = 0;
        cameraRight.y = 0;

        // Normalize the directions
        cameraForward.Normalize();
        cameraRight.Normalize();
        Vector3 moveDirection = new Vector3();
        moveDirection = (cameraForward * moveInputZ) + (cameraRight * moveInputX);
        moveDirection.Normalize();
        Vector3 targetSpeed = moveDirection * moveSpeed;
        Vector3 currentVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        Vector3 speedDiff = targetSpeed - currentVelocity;

        float accelRate = (targetSpeed.magnitude > 0.01f) ? acceleration : deceleration;

        Vector3 movement = speedDiff.normalized * Mathf.Pow(speedDiff.magnitude * accelRate, velocityPower);

        anim.SetFloat("velocityX", moveDirection.x);
        anim.SetFloat("velocityZ", moveDirection.z);
        // Only apply on XZ plane
        Vector3 force = new Vector3(movement.x, 0f, movement.z);
        if (!lockHeroMove && !vcManager.GetIsLockOnMode() &&
        (Mathf.Abs(moveInputX) > 0.05f || Mathf.Abs(moveInputZ) > 0.05f))
        {
            MeleeLerpToMoveInputDirection(moveDirection);
        }
        if(!lockHeroMove)
        {
            rb.AddForce(force, ForceMode.Force);
        }
        //Debug.Log("Applied Force: " + force);
    }
    void Dash()
    {
        float moveInputX = Input.GetAxis("Horizontal");
        float moveInputZ = Input.GetAxis("Vertical");
        if(moveInputX != 0f || moveInputZ != 0f)
        {
            canDash = false;
            anim.SetTrigger("dodge");
            Vector3 moveDirection = (transform.forward * moveInputZ) + (transform.right * moveInputX);
            moveDirection.Normalize();
            //transform.DOLocalMove(transform.position + (moveDirection * 5), .5f);
            rb.AddForce(moveDirection*5, ForceMode.Impulse);
            timeSinceLastDash = 0;
        }
    }


    //Melee
    private void MeleeLerpToMoveInputDirection(Vector3 dir)
    {
        Quaternion targetRotation = Quaternion.LookRotation(dir);

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, heroRotationSpeed * Time.deltaTime);
    }

    public void setCanRotate(bool val)
    {
        canRotate = val;
    }

    public void setLockHeroMove(bool val)
    {
        lockHeroMove = val;
    }
  
    public void DodgeMoveLock()
    {
        lockHeroMove = true;
        lockHeroTurn = true;
    }
    public void DodgeMoveUNLock()
    {
        lockHeroMove = false;
        lockHeroTurn = false;

    }

}

