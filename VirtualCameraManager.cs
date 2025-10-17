using Cinemachine;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using Unity.Netcode;

public class VirtualCameraManager : MonoBehaviour
{
    private Transform camPivot; // Camera must be a child of this object. This object must have CamPivot script on it.
    private HeroMove hm; // Reference to HeroMove for NetworkPosition

    public UnityEvent<float> emitMouseX;
    private float cameraRotationSpeed = 150.0f;
    private bool isLockOnMode = false;
    private Transform hero;
    private Transform heroTransform;
    [SerializeField] float coneAngle = 45f;
    [SerializeField] float maxLockDistance = 55f;
    public string enemyTag = "enemy";
    private CinemachineVirtualCamera VCFree;
    private CinemachineVirtualCamera VCLockOn;
    private CinemachineVirtualCamera VCStrafe;
    private CinemachineVirtualCamera VCAnimations;
    private CinemachineTargetGroup camTargetGroup;
    private Transform currentTarget;
    private UIManager UiManager;
    private float rotateDelayWaitTime = 0.5f;

    private void SetHeroTarget(Transform hero)
    {
        heroTransform = hero;
        hm = hero.GetComponent<HeroMove>(); // Cache HeroMove for NetworkPosition
        InitializeCameraSystem(hero);
        VirtualCameraPrioritizer.SetCameraTargets(hero);
    }

    private void InitializeCameraSystem(Transform h)
    {
        var player = GameObject.FindWithTag("Player");
        hero = h;
        // centeringObject is commented out in original, so left as is
    }

    private void Awake()
    {
        camPivot = transform.parent;

        VirtualCameraPrioritizer.InitializeCamsArr();

        camTargetGroup = GameObject.FindWithTag("CamPivot").GetComponent<CinemachineTargetGroup>();
        VCFree = GameObject.FindGameObjectWithTag("VCFree").GetComponent<CinemachineVirtualCamera>();
        VCLockOn = GameObject.FindGameObjectWithTag("VCLockOn").GetComponent<CinemachineVirtualCamera>();
        VCFree = GameObject.FindGameObjectWithTag("VCFree").GetComponent<CinemachineVirtualCamera>(); // Note: This line appears twice, likely a typo; keeping as is for now
        VCStrafe = GameObject.FindGameObjectWithTag("VCStrafe").GetComponent<CinemachineVirtualCamera>();
        // VCAnimations = GameObject.FindGameObjectWithTag("VCAnimatedCamera").GetComponent<CinemachineVirtualCamera>();
        UiManager = GameObject.FindObjectOfType<UIManager>();
    }

    private void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        // Find the owning player's hero (client-side)
        if (NetworkManager.Singleton.IsClient)
        {
            foreach (var playerObject in NetworkManager.Singleton.SpawnManager.SpawnedObjectsList)
            {
                if (playerObject.IsOwner && playerObject.GetComponent<HeroMove>() != null)
                {
                    SetHeroTarget(playerObject.transform);
                    break;
                }
            }
        }
    }

    private void OnEnable()
    {
        Actions.EnemyDeath += OnEnemyDeath;
        //HeroMove.OnHeroSpawned += SetHeroTarget;
    }

    private void OnDisable()
    {
        Actions.EnemyDeath -= OnEnemyDeath;
        //HeroMove.OnHeroSpawned -= SetHeroTarget;
    }

    void Update()
    {
        // No changes to Update; lock-on toggle is handled by input elsewhere (e.g., HeroMove)
    }

    public void ToggleLockOn()
    {
        isLockOnMode = !isLockOnMode;

        if (isLockOnMode)
        {
            LockOnTarget();
            camTargetGroup.AddMember(currentTarget, 2, 2);
            if (currentTarget != null)
            {
                VirtualCameraPrioritizer.SetPriority(VCLockOn);
                UiManager.SetCrosshairActive(true);
            }
            else
            {
                UiManager.SetCrosshairActive(false);
                isLockOnMode = false;
                StartCoroutine(CenterFreeCamera());
            }
        }
        else
        {
            StartCoroutine(DelayHeroRotation());
            camTargetGroup.RemoveMember(currentTarget);
            currentTarget = null;
            VirtualCameraPrioritizer.SetPriority(VCFree);
            UiManager.SetCrosshairActive(false);
        }
    }

    private IEnumerator CenterFreeCamera()
    {
        var orbitalTransposer = VCFree.GetCinemachineComponent<CinemachineOrbitalTransposer>();
        orbitalTransposer.m_RecenterToTargetHeading.m_RecenteringTime = 0.2f;
        orbitalTransposer.m_RecenterToTargetHeading.m_WaitTime = 0f;

        // Don't let mouse input screw it up
        string originalAxisX = orbitalTransposer.m_XAxis.m_InputAxisName;
        orbitalTransposer.m_XAxis.m_InputAxisName = "";

        yield return new WaitForSeconds(0.3f);
        orbitalTransposer.m_RecenterToTargetHeading.m_RecenteringTime = 3.19f;
        orbitalTransposer.m_RecenterToTargetHeading.m_WaitTime = 3.1f;
        orbitalTransposer.m_XAxis.m_InputAxisName = originalAxisX;
    }

    private IEnumerator DelayHeroRotation()
    {
        if (hm != null)
        {
            hm.setCanRotate(false);
            yield return new WaitForSeconds(rotateDelayWaitTime);
            hm.setCanRotate(true);
        }
    }

    void LockOnTarget()
    {
        if (hm != null)
        {
            Vector3 heroPosition = hm.NetworkPosition; // Use networked position
            Collider[] potentialTargets = Physics.OverlapSphere(heroPosition, maxLockDistance);
            Transform bestTarget = null;
            float closestDistance = Mathf.Infinity;

            foreach (var collider in potentialTargets)
            {
                if (collider.CompareTag("enemy"))
                {
                    Transform enemy = collider.transform;
                    Vector3 directionToEnemy = (enemy.position - heroPosition).normalized;

                    // Check if enemy is within the cone
                    float angleToEnemy = Vector3.Angle(heroTransform.forward, directionToEnemy);
                    if (angleToEnemy <= coneAngle / 2)
                    {
                        float distanceToEnemy = Vector3.Distance(heroPosition, enemy.position);

                        if (distanceToEnemy < closestDistance)
                        {
                            closestDistance = distanceToEnemy;
                            bestTarget = enemy;
                        }
                    }
                }
            }

            // Update the current target
            if (bestTarget != null)
            {
                currentTarget = bestTarget;
                Debug.Log($"Locked onto: {currentTarget.name}");
            }
            else
            {
                Debug.Log("No valid targets found.");
                camTargetGroup.RemoveMember(currentTarget);
                currentTarget = null;
            }
        }
    }

    private void OnEnemyDeath(Transform t)
    {
        if (isLockOnMode && t == currentTarget)
        {
            ToggleLockOn();
        }
    }

    public Transform GetVcFreeTransform()
    {
        return VCFree.transform;
    }

    public Transform GetVcStrafeTransform()
    {
        return VCStrafe.transform;
    }

    public Transform GetVCAnimationCam()
    {
        return VCAnimations.transform;
    }

    public Transform GetCurrentLockOnTarget()
    {
        return currentTarget;
    }

    public bool GetIsLockOnMode()
    {
        return isLockOnMode;
    }

    // Preserve commented-out debugging Gizmos
    //void OnDrawGizmos()
    //{
    //    if (hero == null) return;
    //    Gizmos.color = Color.blue;
    //    Gizmos.DrawWireSphere(hero.position, maxLockDistance);
    //    Gizmos.color = Color.red;
    //    DrawCone(hero.position, hero.forward, coneAngle, maxLockDistance);
    //}

    //void DrawCone(Vector3 origin, Vector3 direction, float angle, float distance)
    //{
    //    int segments = 30;
    //    float step = angle / segments;
    //    for (int i = 0; i <= segments; i++)
    //    {
    //        float currentAngle = -angle / 2 + step * i;
    //        Vector3 coneDirection = Quaternion.AngleAxis(currentAngle, Vector3.up) * direction;
    //        Gizmos.DrawLine(origin, origin + coneDirection * distance);
    //    }
    //}
}