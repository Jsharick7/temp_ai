using DG.Tweening;
using System.Collections;
using UnityEngine;
using Unity.Netcode;
using UnityEngine.AI;
using Cinemachine;
using UnityEngine.EventSystems;

public class HeroMove : NetworkBehaviour
{
    // Original variables unchanged
    private bool lockHeroMove = false;
    private bool lockHeroTurn = false;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float heroRotationSpeed = 50f;
    [SerializeField] private float acceleration = 10f;
    [SerializeField] private float deceleration = 10f;
    [SerializeField] private float velocityPower = 1f;
    private Animator anim;
    private float timeSinceLastDash = 0;
    private float dashCooldown = 2f;
    private bool canDash = true;
    private VirtualCameraManager vcManager;
    private Transform VcFreeTransform;
    private bool canRotate = true;
    private float aggroTimer = 0f;
    private float aggroCheckIncrement = 1.5f;
    private CapsuleCollider hitbox;
    private bool dodging = false;
    private PoolManager debugPoolMan;
    private GameObject debugCollectible;
    private HeroAttack heroAttack;
    private Rigidbody rb;
    private Vector3 moveInput;

    // Networked state for synchronization
    private NetworkVariable<Vector3> networkPosition = new NetworkVariable<Vector3>(Vector3.zero, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public Vector3 NetworkPosition => networkPosition.Value;
    private NetworkVariable<Quaternion> networkRotation = new NetworkVariable<Quaternion>(Quaternion.identity, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    private NetworkVariable<bool> networkDodging = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    private NetworkVariable<float> networkTimeSinceLastDash = new NetworkVariable<float>(0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    private NetworkVariable<bool> networkCanDash = new NetworkVariable<bool>(true, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    private void Awake()
    {
        // Original Awake logic unchanged
        anim = GetComponentInChildren<Animator>();
        hitbox = GetComponent<CapsuleCollider>();
        rb = GetComponent<Rigidbody>();
        heroAttack = GetComponent<HeroAttack>();

        // Register hero on server only
        if (IsServer)
        {
            EnemyGroup.RegisterHeroInitialize(transform);
        }
    }

    public override void OnNetworkSpawn()
    {
        // Initialize client-specific components
        if (IsClient && IsOwner)
        {
            vcManager = Camera.main.transform.GetComponentInChildren<VirtualCameraManager>();
            VcFreeTransform = vcManager.GetVcFreeTransform();
        }

        // Initialize server-specific components and position
        if (IsServer)
        {
            debugPoolMan = FindObjectOfType<PoolManager>();
            if (debugPoolMan == null)
            {
                Debug.LogError("ObjectPool not found in the scene.");
            }

            GameObject spawnPoint = GameObject.FindWithTag("HeroSpawnPoint");
            if (spawnPoint != null)
            {
                networkPosition.Value = spawnPoint.transform.position;
                transform.position = networkPosition.Value;
            }
        }

        // Subscribe to NetworkVariable changes for client-side updates
        networkPosition.OnValueChanged += OnPositionChanged;
        networkRotation.OnValueChanged += OnRotationChanged;
        networkDodging.OnValueChanged += OnDodgingChanged;
    }

    private void FixedUpdate()
    {
        if (IsServer)
        {
            MoveWithPhysicsServer();
        }
    }

    private void Update()
    {
        if (IsClient && IsOwner)
        {
            // Client collects and sends input
            float inputX = Input.GetAxis("Horizontal");
            float inputZ = Input.GetAxis("Vertical");
            moveInput = new Vector3(inputX, 0f, inputZ).normalized;

            // Send input to server
            SendInputServerRpc(moveInput);

            // Handle dodge input
            if (Input.GetButton("Jump") && networkCanDash.Value && !lockHeroMove)
            {
                DodgeServerRpc(moveInput);
            }

            // Debugging input
            if (Input.GetKeyDown(KeyCode.U))
            {
                DebugActionServerRpc();
            }
        }

        if (IsServer)
        {
            // Original Update logic for server
            aggroTimer += Time.deltaTime;
            if (aggroTimer >= aggroCheckIncrement)
            {
                EnemyGroup.CycleAggroSphere();
                aggroTimer = 0;
            }

            if (networkTimeSinceLastDash.Value < dashCooldown && !networkCanDash.Value)
            {
                networkTimeSinceLastDash.Value += Time.deltaTime;
            }
            else
            {
                networkCanDash.Value = true;
            }
        }

        // Update visuals for all clients
        UpdateVisuals();
    }

    [ServerRpc]
    private void SendInputServerRpc(Vector3 input)
    {
        moveInput = input;
        Move();
    }

    [ServerRpc]
    private void DodgeServerRpc(Vector3 input)
    {
        if (networkCanDash.Value && !lockHeroMove)
        {
            Dodge(input);
        }
    }

    [ServerRpc]
    private void DebugActionServerRpc()
    {
        // Original debug logic unchanged
        DialogueSO data = DialogueManager.Instance.GetDialogue(new DialogueKey(WorldName.America, LevelName.DisneyWorld, DialogueTextID.Garrick1));
        if (data != null)
        {
            Debug.LogFormat("{0} says: {1}.", data.nameText, data.dialogueText);
        }
        else
        {
            Debug.Log("Dialogue not found.");
        }
    }

    private void Move()
    {
        if (!IsServer) return;

        float moveInputX = moveInput.x;
        float moveInputZ = moveInput.z;

        Vector3 cameraForward = VcFreeTransform ? VcFreeTransform.forward : transform.forward;
        Vector3 cameraRight = VcFreeTransform ? VcFreeTransform.right : transform.right;

        cameraForward.y = 0;
        cameraRight.y = 0;
        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 moveDirection = new Vector3();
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

        Vector3 proposedPosition = networkPosition.Value + moveDirection * moveSpeed * Time.deltaTime;

        if (!lockHeroMove)
        {
            if (NavMeshUtils.IsOnNavMesh(proposedPosition))
            {
                networkPosition.Value = proposedPosition;
            }
            else
            {
                Vector3 adjustedDirection = NavMeshUtils.GetSlidingDirection(networkPosition.Value, moveDirection);
                networkPosition.Value += adjustedDirection * moveSpeed * Time.deltaTime;
            }
        }

        // Update animation
        UpdateAnimationClientRpc(moveDirection.x, moveDirection.z);

        // Adjust rotation
        if (canRotate && !vcManager.GetIsLockOnMode() && (Mathf.Abs(moveInputX) > 0.05f || Mathf.Abs(moveInputZ) > 0.05f))
        {
            MeleeLerpToMoveInputDirection(moveDirection);
        }
    }

    private void MoveWithPhysicsServer()
    {
        if (!IsServer) return;

        float moveInputX = moveInput.x;
        float moveInputZ = moveInput.z;
        Vector3 cameraForward = VcFreeTransform ? VcFreeTransform.forward : transform.forward;
        Vector3 cameraRight = VcFreeTransform ? VcFreeTransform.right : transform.right;

        cameraForward.y = 0;
        cameraRight.y = 0;
        cameraForward.Normalize();
        cameraRight.Normalize();
        Vector3 moveDirection = (cameraForward * moveInputZ) + (cameraRight * moveInputX);
        moveDirection.Normalize();

        Vector3 targetSpeed = moveDirection * moveSpeed;
        Vector3 currentVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        Vector3 speedDiff = targetSpeed - currentVelocity;

        float accelRate = (targetSpeed.magnitude > 0.01f) ? acceleration : deceleration;
        Vector3 movement = speedDiff.normalized * Mathf.Pow(speedDiff.magnitude * accelRate, velocityPower);

        anim.SetFloat("velocityX", moveDirection.x);
        anim.SetFloat("velocityZ", moveDirection.z);

        if (!lockHeroMove && !vcManager.GetIsLockOnMode() && (Mathf.Abs(moveInputX) > 0.05f || Mathf.Abs(moveInputZ) > 0.05f))
        {
            MeleeLerpToMoveInputDirection(moveDirection);
        }

        if (!lockHeroMove)
        {
            Vector3 force = new Vector3(movement.x, 0f, movement.z);
            rb.AddForce(force, ForceMode.Force);
            networkPosition.Value = rb.position;
        }
    }

    public void Dodge(Vector3 input)
    {
        if (!IsServer) return;

        float moveInputX = input.x;
        float moveInputZ = input.z;
        if (moveInputX != 0f || moveInputZ != 0f)
        {
            DodgeMoveUNLock();
            networkCanDash.Value = false;
            networkDodging.Value = true;
            anim.SetTrigger("dodge");
            Vector3 moveDirection = (transform.forward * moveInputZ) + (transform.right * moveInputX);
            moveDirection.Normalize();
            rb.AddForce(moveDirection * 5, ForceMode.Impulse);
            networkTimeSinceLastDash.Value = 0;
            UpdateDodgeStateClientRpc();
        }
    }

    [ClientRpc]
    private void UpdateAnimationClientRpc(float velocityX, float velocityZ)
    {
        anim.SetFloat("velocityX", velocityX);
        anim.SetFloat("velocityZ", velocityZ);
    }

    [ClientRpc]
    private void UpdateDodgeStateClientRpc()
    {
        anim.SetTrigger("dodge");
    }

    private void MeleeLerpToMoveInputDirection(Vector3 dir)
    {
        if (!IsServer) return;

        Quaternion targetRotation = Quaternion.LookRotation(dir);
        networkRotation.Value = Quaternion.Slerp(networkRotation.Value, targetRotation, heroRotationSpeed * Time.deltaTime);
    }

    public void setCanRotate(bool val)
    {
        if (IsServer)
        {
            canRotate = val;
        }
    }

    public void setLockHeroMove(bool val)
    {
        if (IsServer)
        {
            if (val)
            {
                rb.linearVelocity = Vector3.zero;
            }
            lockHeroMove = val;
            lockHeroTurn = val;
        }
    }

    public void DodgeMoveLock()
    {
        if (IsServer)
        {
            lockHeroMove = true;
            lockHeroTurn = true;
        }
    }

    public void DodgeMoveUNLock()
    {
        if (IsServer)
        {
            lockHeroMove = false;
            lockHeroTurn = false;
        }
    }

    public void RotateBeforeAttack()
    {
        if (!IsServer) return;

        float moveInputX = moveInput.x;
        float moveInputZ = moveInput.z;
        Vector3 cameraForward = VcFreeTransform ? VcFreeTransform.forward : transform.forward;
        Vector3 cameraRight = VcFreeTransform ? VcFreeTransform.right : transform.right;

        cameraForward.y = 0;
        cameraRight.y = 0;
        cameraForward.Normalize();
        cameraRight.Normalize();
        Vector3 moveDirection = (cameraForward * moveInputZ) + (cameraRight * moveInputX);
        moveDirection.Normalize();
        MeleeLerpToMoveInputDirection(moveDirection);
    }

    public void MoveWithAttack()
    {
        if (!IsServer) return;

        float moveInputX = moveInput.x;
        float moveInputZ = moveInput.z;
        Vector3 cameraForward = VcFreeTransform ? VcFreeTransform.forward : transform.forward;
        Vector3 cameraRight = VcFreeTransform ? VcFreeTransform.right : transform.right;

        cameraForward.y = 0;
        cameraRight.y = 0;
        cameraForward.Normalize();
        cameraRight.Normalize();
        Vector3 moveDirection = (cameraForward * moveInputZ) + (cameraRight * moveInputX);
        moveDirection.Normalize();

        Vector3 targetSpeed = moveDirection * moveSpeed;
        Vector3 currentVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        Vector3 speedDiff = targetSpeed - currentVelocity;

        float accelRate = (targetSpeed.magnitude > 0.01f) ? acceleration : deceleration;
        Vector3 movement = speedDiff.normalized * Mathf.Pow(speedDiff.magnitude * accelRate, velocityPower);
        Vector3 force = new Vector3(movement.x, 0f, movement.z);

        if (Mathf.Abs(moveInputX) > 0.05f || Mathf.Abs(moveInputZ) > 0.05f)
        {
            MeleeLerpToMoveInputDirection(moveDirection);
        }

        rb.AddForce(force * 4, ForceMode.Force);
        networkPosition.Value = rb.position;
    }

    private void UpdateVisuals()
    {
        // Interpolate position and rotation for smooth visuals
        transform.position = Vector3.Lerp(transform.position, networkPosition.Value, Time.deltaTime * 10f);
        transform.rotation = Quaternion.Slerp(transform.rotation, networkRotation.Value, Time.deltaTime * 10f);
    }

    private void OnPositionChanged(Vector3 oldPos, Vector3 newPos)
    {
        // Update local position for interpolation
        transform.position = newPos;
    }

    private void OnRotationChanged(Quaternion oldRot, Quaternion newRot)
    {
        // Update local rotation for interpolation
        transform.rotation = newRot;
    }

    private void OnDodgingChanged(bool oldValue, bool newValue)
    {
        dodging = newValue;
    }

    public override void OnNetworkDespawn()
    {
        // Unsubscribe from NetworkVariable changes
        networkPosition.OnValueChanged -= OnPositionChanged;
        networkRotation.OnValueChanged -= OnRotationChanged;
        networkDodging.OnValueChanged -= OnDodgingChanged;
    }
}